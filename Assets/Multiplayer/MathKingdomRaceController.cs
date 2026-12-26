using UnityEngine;
using static MultiplayerRaceRules;
#if MATHKINGDOM_FUSION
using Fusion;
using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
#endif

// Attaches to the existing GameBootstrap at runtime. No original scene,
// serialized level definitions, authentication implementation or controls are replaced.
[DefaultExecutionOrder(200)]
public sealed class MathKingdomRaceController : MonoBehaviour
{
    public static MathKingdomRaceController Instance { get; private set; }

    private GameBootstrap world;
    private Session session;
    private KingdomHUD originalHud;
    private LiveConfig live;
    private bool active;
    private GUIStyle title, body, compact, centered;
    private const float UiWidth = 960f;
    private const float UiHeight = 540f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install()
    {
        GameBootstrap bootstrap = FindFirstObjectByType<GameBootstrap>();
        if (bootstrap != null && bootstrap.GetComponent<MathKingdomRaceController>() == null)
            bootstrap.gameObject.AddComponent<MathKingdomRaceController>();
    }

    private void Start()
    {
        Instance = this;
        world = GetComponent<GameBootstrap>();
        session = GetComponent<Session>();
        originalHud = GetComponent<KingdomHUD>();
        live = GetComponent<LiveConfig>();
        Application.runInBackground = true;
    }

    private void EnterRace()
    {
        world.Menu();
        originalHud.enabled = false;
        active = true;
    }

    private void ReturnToSolo()
    {
        Controls.Touch = Vector2.zero;
        Controls.Jump = false;
        session.enabled = true;
        world.Menu();
        active = false;
        originalHud.enabled = true;
    }

    private void OnGUI()
    {
        if (session == null || originalHud == null) return;
        Matrix4x4 previous = GUI.matrix;
        float scale = Mathf.Min(Screen.width / UiWidth, Screen.height / UiHeight);
        if (scale <= 0f) return;
        GUI.matrix = Matrix4x4.TRS(
            new Vector3((Screen.width - UiWidth * scale) / 2f,
                (Screen.height - UiHeight * scale) / 2f, 0),
            Quaternion.identity, Vector3.one * scale);
        title = new GUIStyle(GUI.skin.label)
        {
            fontSize = 26, fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter, wordWrap = true
        };
        body = new GUIStyle(GUI.skin.label) { fontSize = 17, wordWrap = true };
        compact = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true };
        centered = new GUIStyle(body) { alignment = TextAnchor.MiddleCenter };
        try
        {
            if (!active)
            {
                if (session.State == Session.Phase.Menu &&
                    GUI.Button(new Rect(750, 15, 198, 42), "MULTIPLAYER RACE"))
                    EnterRace();
                return;
            }
#if MATHKINGDOM_FUSION
            DrawRace();
#else
            GUI.Box(new Rect(210, 100, 540, 320), "");
            GUI.Label(new Rect(230, 112, 500, 52), "MULTIPLAYER SETUP", title);
            GUI.Label(new Rect(245, 180, 470, 130),
                "Import Photon Fusion 2, enter your Photon App ID, then use " +
                "Assignment > Enable Photon Multiplayer. The single-player game is still available.", body);
            if (GUI.Button(new Rect(330, 350, 300, 42), "Back to single player"))
                ReturnToSolo();
#endif
        }
        finally { GUI.matrix = previous; }
    }

#if MATHKINGDOM_FUSION
    private NetworkRunner runner;
    private MathKingdomRacePeer mine, opponent, master;
    private Transform courier;
    private GameObject ghost;
    private Sprite ghostSprite;
    private Texture2D ghostTexture;
    private bool connecting, leaving, joined, started, scheduledSeen, cancelled;
    private Verdict cachedVerdict;
    private string cachedResultText = "";
    private string room = "", nickname = "Courier", status = "Enter a shared room code.";
    private float gateX = 1f;
    private float previousSpeed;
    private bool speedCaptured;
    private const string SessionPrefix = "MK-RACE-";
    private const int MaxRoomLength = 20;
    private const int MaxNameLength = 20;

    private static bool Valid(MathKingdomRacePeer peer) =>
        peer != null && peer.Object != null && peer.Object.IsValid;

    private int RoomPopulation()
    {
        int count = 0;
        if (runner != null && runner.IsRunning)
            foreach (var ignored in runner.ActivePlayers) count++;
        return count;
    }

    private void RefreshPeers()
    {
        opponent = null;
        if (runner == null || !runner.IsRunning) { master = null; return; }
        foreach (PlayerRef player in runner.ActivePlayers)
        {
            if (player == runner.LocalPlayer) continue;
            if (runner.TryGetPlayerObject(player, out NetworkObject obj) && obj != null)
            {
                MathKingdomRacePeer candidate = obj.GetComponent<MathKingdomRacePeer>();
                if (Valid(candidate) && candidate.Ready != 0) { opponent = candidate; break; }
            }
        }
        master = runner.IsSharedModeMasterClient ? mine : opponent;
    }

    private async void Connect()
    {
        if (connecting || leaving || cancelled || runner != null) return;
        string code = room.Trim().ToUpperInvariant();
        string name = nickname.Trim();
        if (!Regex.IsMatch(code, "^[A-Z0-9_-]{3,20}$") ||
            !Regex.IsMatch(name, "^[A-Za-z0-9 _-]{1,20}$"))
        {
            status = "Use a 3-20 character room code and a short player name (letters, digits, _ or -).";
            return;
        }
        GameObject prefabAsset = Resources.Load<GameObject>(PrefabResource);
        NetworkObject prefab = prefabAsset != null ? prefabAsset.GetComponent<NetworkObject>() : null;
        if (prefab == null)
        {
            status = "Race prefab missing. Run Assignment > Prepare Race Prefab in Unity.";
            return;
        }
        room = code;
        nickname = name;
        connecting = true;
        status = "Connecting to Photon Cloud...";
        NetworkRunner newRunner = null;
        try
        {
            var root = new GameObject("Math Kingdom Photon Runner");
            newRunner = root.AddComponent<NetworkRunner>();
            runner = newRunner;
            var sceneManager = root.AddComponent<NetworkSceneManagerDefault>();
            // Only dynamically spawned network state objects are required. The
            // existing local platformer map is created separately on each client.
            StartGameResult result = await newRunner.StartGame(new StartGameArgs
            {
                GameMode = GameMode.Shared,
                SessionName = SessionPrefix + code,
                PlayerCount = PlayerLimit,
                IsOpen = true,
                IsVisible = false,
                EnableClientSessionCreation = true,
                SceneManager = sceneManager
            });
            if (this == null) return;
            if (!result.Ok)
            {
                status = "Could not join: " + result.ShutdownReason;
                await DisposeRunner(newRunner);
                runner = null;
                return;
            }
            NetworkObject playerObject = newRunner.Spawn(prefab, Vector3.zero, Quaternion.identity,
                onBeforeSpawned: (r, obj) =>
                {
                    var data = obj.GetComponent<MathKingdomRacePeer>();
                    data.Nickname = name;
                    data.Ready = 1;
                    data.Position = new Vector2(0, -0.9f);
                    data.Phase = (int)PlayerState.Waiting;
                });
            if (playerObject == null) throw new InvalidOperationException("Race player spawn failed.");
            mine = playerObject.GetComponent<MathKingdomRacePeer>();
            newRunner.SetPlayerObject(newRunner.LocalPlayer, playerObject);
            joined = true;
            status = "Room " + room + " joined. Waiting for a second player...";
        }
        catch (Exception error)
        {
            if (this != null)
            {
                status = "Connection/setup failed: " + error.Message;
                Debug.LogWarning("Math Kingdom multiplayer: " + error);
            }
            await DisposeRunner(newRunner);
            if (this != null) { runner = null; mine = null; }
        }
        finally { if (this != null) connecting = false; }
    }

    private static async Task DisposeRunner(NetworkRunner oldRunner)
    {
        if (oldRunner == null) return;
        GameObject root = oldRunner.gameObject;
        try { await oldRunner.Shutdown(); }
        catch (Exception error) { Debug.LogWarning("Photon shutdown: " + error.Message); }
        if (root != null) Destroy(root);
    }

    private async void Leave()
    {
        if (connecting || leaving) return;
        leaving = true;
        Controls.Touch = Vector2.zero;
        Controls.Jump = false;
        if (session.State == Session.Phase.Playing) session.Fail("Race left.");
        var oldRunner = runner;
        runner = null;
        mine = opponent = master = null;
        await DisposeRunner(oldRunner);
        if (this == null) return;
        DestroyGhost();
        if (speedCaptured) live.Adjust(previousSpeed - live.Speed);
        speedCaptured = false;
        joined = started = scheduledSeen = cancelled = false;
        cachedVerdict = Verdict.Pending;
        cachedResultText = "";
        courier = null;
        leaving = false;
        status = "Enter a shared room code.";
        ReturnToSolo();
    }

    private void BeginLocalRace()
    {
        if (started || cancelled) return;
        started = true;
        previousSpeed = live.Speed;
        speedCaptured = true;
        live.Adjust(Speed - live.Speed);
        session.enabled = false; // Fusion's shared deadline drives the existing timer.
        world.Open(LevelIndex);
        // Find the actual original avatar and gate, not a separate fake race.
        PlatformPlayer mover = FindFirstObjectByType<PlatformPlayer>();
        if (mover != null) courier = mover.transform;
        foreach (Pickup2D item in FindObjectsByType<Pickup2D>(FindObjectsSortMode.None))
            if (item.Type == Pickup2D.Kind.Gate) { gateX = Mathf.Max(1f, item.transform.position.x); break; }
        if (courier == null)
        {
            Cancel("Could not find the original race avatar.");
            return;
        }
        Controls.Touch = Vector2.zero;
        Controls.Jump = false;
    }

    private void Cancel(string message)
    {
        if (cancelled) return;
        cancelled = true;
        status = message;
        Controls.Touch = Vector2.zero;
        Controls.Jump = false;
        if (session.State == Session.Phase.Playing) session.Fail("Race cancelled.");
        DestroyGhost();
    }

    // Invoked on this client's Fusion tick by its state-authoritative peer.
    public void NetworkStep(MathKingdomRacePeer peer)
    {
        if (!active || leaving || cancelled || connecting || peer != mine ||
            runner == null || !runner.IsRunning) return;
        RefreshPeers();
        if (runner.IsSharedModeMasterClient && peer.Scheduled == 0 && !scheduledSeen &&
            Valid(opponent) && RoomPopulation() == PlayerLimit)
        {
            // The two registered peers have identical local maps and controls.
            // Close the room so a newcomer cannot replace one of the racers.
            runner.SessionInfo.IsOpen = false;
            peer.Countdown = TickTimer.CreateFromSeconds(runner, CountdownSeconds);
            peer.Deadline = TickTimer.CreateFromSeconds(runner, CountdownSeconds + Duration);
            peer.Scheduled = 1;
        }
        if (!Valid(master) || master.Scheduled == 0) return;
        CacheVerdict();
        scheduledSeen = true;
        if (RoomPopulation() < PlayerLimit)
        {
            if (cachedVerdict == Verdict.Pending)
                Cancel("The other player disconnected. Race cancelled.");
            return;
        }
        if (!master.Countdown.Expired(runner)) return;

        BeginLocalRace();
        if (cancelled) return;
        if (cachedVerdict != Verdict.Pending)
        {
            if (session.State == Session.Phase.Playing) session.Fail("Race ended.");
            Controls.Touch = Vector2.zero;
            Controls.Jump = false;
            return;
        }

        // Keep the competitive race at the same speed even if a previous
        // single-player live-ops request completes while the race is running.
        live.Adjust(Speed - live.Speed);
        if (session.State == Session.Phase.Playing)
        {
            float remaining = master.Deadline.RemainingTime(runner) ?? 0f;
            session.Tick(Mathf.Max(0f, session.Remaining - remaining));
            if (master.Deadline.Expired(runner) && session.State == Session.Phase.Playing)
                session.Fail("Race time expired.");
        }
        if (courier != null) peer.Position = courier.position;
        peer.Sum = session.Sum;
        if (session.State == Session.Phase.Won && session.Sum == Target)
        {
            if ((PlayerState)peer.Phase != PlayerState.Finished)
            {
                peer.Phase = (int)PlayerState.Finished;
                peer.FinishTick = runner.Tick.Raw;
            }
        }
        else if (session.State == Session.Phase.Lost ||
                 session.State == Session.Phase.Won)
            peer.Phase = (int)PlayerState.Failed;
        else peer.Phase = (int)PlayerState.Racing;

        if (!runner.IsSharedModeMasterClient || !Valid(opponent)) return;
        PlayerState ownState = (PlayerState)peer.Phase;
        PlayerState otherState = (PlayerState)opponent.Phase;
        if (peer.GraceStarted == 0 &&
            (ownState == PlayerState.Finished || otherState == PlayerState.Finished))
        {
            peer.FinishGrace = TickTimer.CreateFromSeconds(runner, FinishGraceSeconds);
            peer.GraceStarted = 1;
        }
        bool graceElapsed = peer.GraceStarted != 0 && peer.FinishGrace.Expired(runner);
        Verdict verdict = Decide(ownState, peer.FinishTick,
            otherState, opponent.FinishTick, graceElapsed);
        if (verdict != Verdict.Pending)
        {
            peer.Result = (int)verdict;
            CacheVerdict();
        }
    }

    private void Update()
    {
        if (!active || connecting || leaving || cancelled || !joined) return;
        if (cachedVerdict != Verdict.Pending) return;
        if (runner == null || !runner.IsRunning)
        {
            Cancel("Connection to Photon was lost. Return to the menu and join again.");
            return;
        }
        RefreshPeers();
        CacheVerdict();
        if (Valid(master) && master.Scheduled != 0) scheduledSeen = true;
        if (scheduledSeen && RoomPopulation() < PlayerLimit && cachedVerdict == Verdict.Pending)
            Cancel("The other player disconnected. Race cancelled.");
    }

    private void LateUpdate()
    {
        if (!active || cancelled || leaving || !started || !Valid(opponent))
        {
            DestroyGhost();
            return;
        }
        if ((PlayerState)opponent.Phase == PlayerState.Waiting ||
            (PlayerState)opponent.Phase == PlayerState.Failed)
        {
            DestroyGhost();
            return;
        }
        if (ghost == null)
        {
            ghostTexture = new Texture2D(1, 1);
            ghostTexture.SetPixel(0, 0, Color.white);
            ghostTexture.Apply();
            ghostSprite = Sprite.Create(ghostTexture, new Rect(0, 0, 1, 1),
                new Vector2(0.5f, 0.5f), 1f);
            ghost = new GameObject("Remote courier (visual only)");
            ghost.transform.localScale = new Vector3(0.7f, 0.9f, 1f);
            var renderer = ghost.AddComponent<SpriteRenderer>();
            renderer.sprite = ghostSprite;
            renderer.color = new Color(1f, 0.55f, 0.18f, 0.8f);
            renderer.sortingOrder = 2;
            ghost.transform.position = new Vector3(opponent.Position.x, opponent.Position.y, -0.1f);
        }
        Vector3 destination = new Vector3(opponent.Position.x, opponent.Position.y, -0.1f);
        ghost.transform.position = Vector3.Lerp(ghost.transform.position, destination,
            1f - Mathf.Exp(-15f * Time.deltaTime));
    }

    private void DestroyGhost()
    {
        if (ghost != null) Destroy(ghost);
        if (ghostSprite != null) Destroy(ghostSprite);
        if (ghostTexture != null) Destroy(ghostTexture);
        ghost = null;
        ghostSprite = null;
        ghostTexture = null;
    }

    private string OpponentName => Valid(opponent) ? opponent.Nickname.ToString() : "Rival";
    private Verdict CurrentVerdict => cachedVerdict;

    private void CacheVerdict()
    {
        if (cachedVerdict != Verdict.Pending || !Valid(master)) return;
        Verdict value = (Verdict)master.Result;
        if (value == Verdict.Pending) return;
        cachedResultText = ResultText(value);
        cachedVerdict = value;
        // Make the result stable even if the other client disconnects.
        if (session.State == Session.Phase.Playing) session.Fail("Race ended.");
        Controls.Touch = Vector2.zero;
        Controls.Jump = false;
    }
    private string ResultText(Verdict verdict)
    {
        if (verdict == Verdict.Tie) return "TIE! Same finish tick.";
        if (verdict == Verdict.NoWinner) return "No winner — both attempts failed.";
        bool localWon = (verdict == Verdict.MasterWon && runner.IsSharedModeMasterClient) ||
            (verdict == Verdict.RivalWon && !runner.IsSharedModeMasterClient);
        return localWon ? "YOU WON THE RACE!" : OpponentName + " WON THE RACE!";
    }

    private void DrawRace()
    {
        if (leaving)
        {
            GUI.Box(new Rect(230, 220, 500, 80), "");
            GUI.Label(new Rect(245, 230, 470, 60), "Leaving room...", centered);
            return;
        }
        if (!started || cancelled)
        {
            GUI.Box(new Rect(185, 55, 590, 430), "");
            GUI.Label(new Rect(200, 70, 560, 46), "MATH KINGDOM — RACE", title);
            GUI.Label(new Rect(220, 122, 520, 56),
                "Two players. Same Meadow level. Reach the green gate with exactly 10 first.", centered);
            if (cancelled)
            {
                GUI.Label(new Rect(230, 205, 500, 150), status, centered);
            }
            else if (runner == null && !connecting)
            {
                GUI.Label(new Rect(245, 195, 470, 24), "Player name", body);
                nickname = GUI.TextField(new Rect(245, 223, 470, 34), nickname, MaxNameLength);
                GUI.Label(new Rect(245, 265, 470, 24), "Private room code (share with your friend)", body);
                room = GUI.TextField(new Rect(245, 293, 470, 34), room, MaxRoomLength);
                if (GUI.Button(new Rect(245, 342, 470, 42), "CREATE / JOIN ROOM")) Connect();
                GUI.Label(new Rect(215, 390, 530, 60), status, centered);
            }
            else
            {
                GUI.Label(new Rect(215, 205, 530, 35),
                    connecting ? "Connecting..." : "Room: " + room + " | " + RoomPopulation() + "/2", centered);
                GUI.Label(new Rect(215, 249, 530, 40),
                    Valid(opponent) ? "Opponent: " + OpponentName : "Share the room code with your friend.", centered);
                string info = status;
                if (!connecting && Valid(master) && master.Scheduled != 0)
                    info = "Starting in " + Mathf.CeilToInt(master.Countdown.RemainingTime(runner) ?? 0f) + "...";
                else if (!connecting) info = "Waiting for both players to connect.";
                GUI.Label(new Rect(215, 305, 530, 75), info, title);
            }
            GUI.enabled = !connecting;
            if (GUI.Button(new Rect(350, 444, 260, 30), "Back / Leave room")) Leave();
            GUI.enabled = true;
            return;
        }

        Verdict verdict = CurrentVerdict;
        GUI.Box(new Rect(12, 12, 936, 112), "");
        GUI.Label(new Rect(23, 17, 450, 25), "NUMBER GATE RACE   |   " + room, body);
        GUI.Label(new Rect(488, 17, 285, 25),
            "Time: " + Mathf.CeilToInt(session.Remaining) + "s  |  Target: " + Target, body);
        if (GUI.Button(new Rect(804, 17, 130, 28), "Leave room")) { Leave(); return; }

        DrawPlayerBar(24, 50, "YOU", session.Sum, courier != null ? courier.position.x : 0f, Color.cyan);
        DrawPlayerBar(24, 84, OpponentName, Valid(opponent) ? opponent.Sum : 0,
            Valid(opponent) ? opponent.Position.x : 0f, new Color(1f, 0.55f, 0.18f));

        if (verdict != Verdict.Pending)
        {
            GUI.Box(new Rect(220, 180, 520, 180), "");
            GUI.Label(new Rect(235, 192, 490, 78), cachedResultText, title);
            GUI.Label(new Rect(240, 265, 480, 38),
                "Join a new room code to race again.", centered);
            if (GUI.Button(new Rect(330, 310, 300, 36), "Back to menu")) Leave();
        }
        else if (session.State != Session.Phase.Playing)
        {
            GUI.Box(new Rect(240, 202, 480, 114), "");
            GUI.Label(new Rect(252, 212, 456, 46),
                session.State == Session.Phase.Won ? "Gate reached!" : session.Message, title);
            GUI.Label(new Rect(252, 260, 456, 42), "Waiting for official race result...", centered);
        }
        else
        {
            GUI.Box(new Rect(285, 467, 390, 58), "");
            GUI.Label(new Rect(300, 474, 360, 44),
                "A/D or arrows • Space to jump • Orange = rival", centered);
            bool left = GUI.RepeatButton(new Rect(15, 460, 100, 65), "LEFT");
            bool right = GUI.RepeatButton(new Rect(120, 460, 100, 65), "RIGHT");
            if (Event.current.type == EventType.Repaint || Event.current.type == EventType.MouseUp)
                Controls.Touch = new Vector2((right ? 1f : 0f) - (left ? 1f : 0f), 0f);
            if (GUI.Button(new Rect(830, 460, 115, 65), "JUMP")) Controls.Jump = true;
        }
    }

    private void DrawPlayerBar(float x, float y, string label, int sum, float position, Color color)
    {
        GUI.Label(new Rect(x, y, 230, 28), label + "  |  " + sum + "/" + Target, compact);
        float fraction = Mathf.Clamp01(position / gateX);
        GUI.Box(new Rect(x + 235, y + 4, 490, 20), "");
        Color previous = GUI.color;
        GUI.color = color;
        if (fraction > 0f)
            GUI.DrawTexture(new Rect(x + 239, y + 8, 482 * fraction, 12), Texture2D.whiteTexture);
        GUI.color = previous;
        GUI.Label(new Rect(x + 740, y, 140, 28), Mathf.RoundToInt(fraction * 100f) + "% route", compact);
    }

#endif

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
#if MATHKINGDOM_FUSION
        DestroyGhost();
        if (runner != null)
        {
            var oldRunner = runner;
            runner = null;
            _ = DisposeRunner(oldRunner);
        }
#endif
    }
}
