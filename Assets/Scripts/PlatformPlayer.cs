using UnityEngine;
/// <summary>Rigidbody movement with contact-based grounding and fall detection.</summary>
public class PlatformPlayer : MonoBehaviour {
 public Session Game;public LiveConfig Live;[SerializeField] float jumpSpeed=9,fallLimit=-7; Rigidbody2D rb;float x;bool jump;readonly ContactPoint2D[] contacts=new ContactPoint2D[16];
 void Awake()=>rb=GetComponent<Rigidbody2D>();
 void Update(){x=Controls.Move.x;if(Controls.TakeJump())jump=true;if(transform.position.y<fallLimit)Game.Fail("You fell into the storm.");}
 void FixedUpdate(){if(Game.State!=Session.Phase.Playing){rb.linearVelocity=Vector2.zero;return;}bool grounded=false;int n=rb.GetContacts(contacts);for(int i=0;i<n;i++)if(contacts[i].normal.y>.5f)grounded=true;rb.linearVelocity=new Vector2(x*Live.Speed,jump&&grounded?jumpSpeed:rb.linearVelocity.y);jump=false;}
}
