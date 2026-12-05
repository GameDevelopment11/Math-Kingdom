using UnityEngine;
/// <summary>Single-use number, portal or hazard trigger.</summary>
public class Pickup2D : MonoBehaviour {public Session Game;public int Value;public enum Kind{Number,Gate,Hazard} public Kind Type;bool used;void OnTriggerEnter2D(Collider2D other){if(used||!other.GetComponent<PlatformPlayer>()||Game.State!=Session.Phase.Playing)return;if(Type==Kind.Gate)Game.Gate();else if(Type==Kind.Hazard)Game.Fail("The Number Storm caught you.");else{used=true;Game.Collect(Value);gameObject.SetActive(false);}}}
