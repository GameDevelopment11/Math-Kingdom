using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.CloudSave;
using Unity.Services.CloudSave.Models;
using Unity.Services.Core;
using UnityEngine;

public sealed class CloudAccount : MonoBehaviour
{
    [Serializable]
    public sealed class Attempt
    {
        public string id, alias, level, outcome, reason, startedUtc, finishedUtc;
        public int target, finalSum, numberPickups;
        public float timeLimit, elapsedSeconds, remainingSeconds, startingSpeed, endingSpeed;
    }

    private readonly Queue<Attempt> unsaved = new Queue<Attempt>();
    private Session session;
    private LiveConfig live;
    private Attempt current, latest;
    private string username = "", password = "", alias = "";
    private string loginStatus = "Create an account or sign in.";
    private string saveStatus = "No attempt saved yet.";
    private bool signingIn, saving, disposed;
    public bool SignedIn => !string.IsNullOrEmpty(alias) &&
        UnityServices.State == ServicesInitializationState.Initialized &&
        AuthenticationService.Instance.IsSignedIn;

    public void Configure(Session game, LiveConfig config)
    {
        session = game;
        live = config;
        session.Changed += OnSessionChanged;
    }

    private void OnDestroy()
    {
        disposed = true;
        if (session != null) session.Changed -= OnSessionChanged;
    }

    private async void Authenticate(bool register)
    {
        if (signingIn || saving) return;
        string name = username.Trim();
        string secret = password;
        if (unsaved.Count > 0 && !string.Equals(name, alias, StringComparison.OrdinalIgnoreCase))
        {
            loginStatus = "Sign in to the same account to save pending attempts.";
            return;
        }
        if (!Regex.IsMatch(name, @"^[A-Za-z0-9._@-]{3,20}$"))
        {
            loginStatus = "Username: 3-20 letters, digits, . _ @ or -";
            return;
        }
        if (secret.Length < 8 || secret.Length > 30 ||
            !Regex.IsMatch(secret, "[a-z]") || !Regex.IsMatch(secret, "[A-Z]") ||
            !Regex.IsMatch(secret, "[0-9]") || !Regex.IsMatch(secret, "[^A-Za-z0-9]"))
        {
            loginStatus = "Password: 8-30 characters, upper/lowercase, digit and symbol.";
            return;
        }
        signingIn = true;
        loginStatus = "Connecting to Unity...";
        password = "";
        try
        {
            if (UnityServices.State != ServicesInitializationState.Initialized)
                await UnityServices.InitializeAsync();
            if (AuthenticationService.Instance.IsSignedIn)
                AuthenticationService.Instance.SignOut(true);
            if (register)
                await AuthenticationService.Instance.SignUpWithUsernamePasswordAsync(name, secret);
            else
                await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(name, secret);
            if (disposed) return;
            alias = name;
            latest = null;
            saveStatus = "No saved attempt loaded.";
            loginStatus = "Signed in.";
            try
            {
                var data = await CloudSaveService.Instance.Data.Player.LoadAsync(
                    new HashSet<string> { "latest_attempt" });
                if (disposed) return;
                if (data.TryGetValue("latest_attempt", out var item))
                {
                    latest = JsonUtility.FromJson<Attempt>(item.Value.GetAs<string>());
                    saveStatus = "Previous attempt loaded.";
                }
                else saveStatus = "Ready to save your first attempt.";
            }
            catch (Exception e)
            {
                saveStatus = "Could not load previous attempt; new attempts can still be saved.";
                Debug.LogWarning("Cloud load failed: " + e.GetType().Name);
            }
        }
        catch (Exception e)
        {
            if (unsaved.Count == 0) alias = "";
            loginStatus = register
                ? "Registration failed. Check cloud setup or try a different username."
                : "Sign-in failed. Check credentials and cloud setup.";
            if (e is RequestFailedException request) loginStatus += " Code: " + request.ErrorCode;
            Debug.LogWarning("Authentication failed: " + e.GetType().Name);
        }
        finally { signingIn = false; }
        if (SignedIn) Flush();
    }

    public void BeginAttempt(string level, float seconds)
    {
        if (!SignedIn) return;
        current = new Attempt
        {
            id = Guid.NewGuid().ToString("N"), alias = alias, level = level,
            startedUtc = DateTime.UtcNow.ToString("o"), target = session.Target,
            timeLimit = seconds, startingSpeed = live.Speed
        };
    }

    private void OnSessionChanged(Session game)
    {
        if (current == null) return;
        if (game.State == Session.Phase.Playing && game.Sum != current.finalSum)
        {
            current.finalSum = game.Sum;
            current.numberPickups++;
        }
        if (game.State == Session.Phase.Won || game.State == Session.Phase.Lost)
            FinishAttempt(game.State.ToString(), game.Message);
    }

    public void AbandonIfPlaying(string reason)
    {
        if (current != null && session.State == Session.Phase.Playing)
            FinishAttempt("Abandoned", reason);
    }

    private void FinishAttempt(string outcome, string reason)
    {
        if (current == null) return;
        current.outcome = outcome;
        current.reason = reason;
        current.finalSum = session.Sum;
        current.remainingSeconds = session.Remaining;
        current.elapsedSeconds = Mathf.Max(0, current.timeLimit - session.Remaining);
        current.endingSpeed = live.Speed;
        current.finishedUtc = DateTime.UtcNow.ToString("o");
        unsaved.Enqueue(current);
        current = null;
        Flush();
    }

    private async void Flush()
    {
        if (saving || unsaved.Count == 0 || !SignedIn) return;
        saving = true;
        try
        {
            while (unsaved.Count > 0 && !disposed)
            {
                Attempt attempt = unsaved.Peek();
                saveStatus = "Saving attempt to Unity Cloud...";
                string json = JsonUtility.ToJson(attempt);
                await CloudSaveService.Instance.Data.Player.SaveAsync(
                    new Dictionary<string, object>
                    {
                        { "attempt_" + attempt.id, json },
                        { "latest_attempt", json },
                        { "tester_alias", alias }
                    });
                if (disposed) return;
                unsaved.Dequeue();
                latest = attempt;
                saveStatus = "Saved to Unity Cloud.";
            }
        }
        catch (Exception e)
        {
            saveStatus = "Save failed. Return to menu and press Retry cloud save.";
            Debug.LogWarning("Cloud save failed: " + e.GetType().Name);
        }
        finally { saving = false; }
    }

    public void DrawLogin(GUIStyle heading, GUIStyle body)
    {
        GUI.Box(new Rect(220, 63, 520, 414), "");
        GUI.Label(new Rect(240, 83, 480, 54), "MATH KINGDOM", heading);
        GUI.Label(new Rect(260, 145, 440, 30), "Player account", body);
        GUI.Label(new Rect(260, 183, 440, 28), "Username", body);
        GUI.enabled = !signingIn;
        username = GUI.TextField(new Rect(260, 212, 440, 35), username, 20);
        GUI.Label(new Rect(260, 250, 440, 28), "Password", body);
        password = GUI.PasswordField(new Rect(260, 279, 440, 35), password, '*', 30);
        if (GUI.Button(new Rect(260, 330, 215, 40), "Sign in")) Authenticate(false);
        if (GUI.Button(new Rect(485, 330, 215, 40), "Create account")) Authenticate(true);
        GUI.enabled = true;
        GUI.Label(new Rect(260, 380, 440, 64), loginStatus, body);
        GUI.Label(new Rect(260, 444, 440, 27), "Use a test alias and a unique password.", body);
    }

    public bool MenuReady => SignedIn && !signingIn;
    public void DrawMenuAccount(GUIStyle body)
    {
        GUI.Box(new Rect(12, 10, 198, 235), "");
        GUI.Label(new Rect(22, 15, 178, 40), "Signed in: " + alias, body);
        GUI.Label(new Rect(22, 55, 178, 62), saveStatus, body);
        if (latest != null)
            GUI.Label(new Rect(22, 120, 178, 65), "Last: " + latest.level + "\n" +
                latest.outcome + " | Sum " + latest.finalSum, body);
        GUI.enabled = !saving && unsaved.Count > 0;
        if (GUI.Button(new Rect(22, 185, 178, 25), "Retry cloud save")) Flush();
        GUI.enabled = !saving && unsaved.Count == 0 && !signingIn;
        if (GUI.Button(new Rect(22, 214, 178, 25), "Sign out"))
        {
            AuthenticationService.Instance.SignOut(true);
            alias = "";
            password = "";
            username = "";
            latest = null;
            loginStatus = "Signed out. Sign in again to load your progress.";
        }
        GUI.enabled = true;
    }

    public void DrawStatus(GUIStyle body)
    {
        if (!SignedIn) return;
        GUI.Box(new Rect(12, 109, 460, 33), "");
        GUI.Label(new Rect(20, 112, 445, 29), saveStatus, body);
    }
}
