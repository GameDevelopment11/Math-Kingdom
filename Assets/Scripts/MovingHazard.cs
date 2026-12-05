using UnityEngine;
/// <summary>Oscillating hazard with editor-adjustable travel and speed.</summary>
public class MovingHazard : MonoBehaviour {public float distance=1.2f,speed=2;Vector3 origin;void Start()=>origin=transform.position;void Update()=>transform.position=origin+Vector3.right*Mathf.Sin(Time.time*speed)*distance;}
