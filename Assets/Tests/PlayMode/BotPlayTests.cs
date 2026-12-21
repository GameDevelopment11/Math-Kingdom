using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Drives the same keyboard interface as a human; never teleports or awards points.
public class BotPlayTests {
 [UnityTest] public IEnumerator SimpleBot() { yield return Run(false); }
 [UnityTest] public IEnumerator AdvancedBot() { yield return Run(true); }
 IEnumerator Run(bool advanced) {
  var keyboard=InputSystem.AddDevice<Keyboard>();
  var root=new GameObject("Bot trial world");
  var world=root.AddComponent<GameBootstrap>();
  yield return null;
  var session=root.GetComponent<Session>();
  var live=root.GetComponent<LiveConfig>();
  try {
   for(int level=0;level<world.LevelCount;level++) {
    world.Open(level); yield return null;
    var player=Object.FindFirstObjectByType<PlatformPlayer>();
    var rb=player.GetComponent<Rigidbody2D>();
    var items=Object.FindObjectsByType<Pickup2D>(FindObjectsSortMode.None).Where(p=>p.Type==Pickup2D.Kind.Number).OrderBy(p=>p.transform.position.x).ToArray();
    var gate=Object.FindObjectsByType<Pickup2D>(FindObjectsSortMode.None).Single(p=>p.Type==Pickup2D.Kind.Gate);
    int events=0; System.Action<Session> observe=s=>events++; session.Changed+=observe;
    float elapsed=0; bool pressed=false;
    try {
     while(session.State==Session.Phase.Playing && elapsed<35f) {
      var next=items.FirstOrDefault(p=>p && p.gameObject.activeInHierarchy && p.transform.position.x>player.transform.position.x-.2f);
      bool grounded=rb.GetContacts(new ContactPoint2D[8])>0 && Mathf.Abs(rb.linearVelocity.y)<.15f;
      bool jump=false;
      if(grounded && !pressed) {
       var ahead=Physics2D.Raycast(player.transform.position+new Vector3(.55f,-.35f),Vector2.down,.8f);
       jump=!ahead.collider;
       if(advanced && next && next.transform.position.x-player.transform.position.x<1.8f) {
        var remaining=items.Where(p=>p && p.gameObject.activeInHierarchy && p!=next && p.transform.position.x>next.transform.position.x).Select(p=>p.Value).ToArray();
        jump |= NumberRules.Solvable(remaining,session.Target-session.Sum);
       }
      }
      InputSystem.QueueStateEvent(keyboard,jump?new KeyboardState(Key.D,Key.Space):new KeyboardState(Key.D));
      pressed=jump; elapsed+=Time.deltaTime; yield return null;
     }
     Debug.Log($"BOT_PHYSICS,{(advanced?"advanced":"simple")},{world.LevelName(level)},{session.State},{session.Sum},{elapsed:F2},{events}");
     Assert.That(session.Sum,Is.GreaterThanOrEqualTo(0));
    } finally {session.Changed-=observe;}
    InputSystem.QueueStateEvent(keyboard,new KeyboardState()); world.Menu(); yield return null;
   }
  } finally {InputSystem.RemoveDevice(keyboard);world.Menu();Object.Destroy(root);foreach(var c in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)) if(c.name=="Camera") Object.Destroy(c.gameObject);}
 }
}
