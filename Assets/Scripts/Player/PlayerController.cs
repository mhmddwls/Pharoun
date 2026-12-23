using UnityEngine;
[RequireComponent(typeof(CharacterController))]
public class PlayerController:MonoBehaviour{
 public float speed=5, gravity=-18; CharacterController cc; Vector3 fall; bool f,b,l,r;
 void Awake(){cc=GetComponent<CharacterController>();}
 void Update(){float x=Input.GetAxisRaw("Horizontal")+(r?1:0)-(l?1:0);float z=Input.GetAxisRaw("Vertical")+(f?1:0)-(b?1:0);cc.Move((transform.right*x+transform.forward*z).normalized*speed*Time.deltaTime);if(cc.isGrounded&&fall.y<0)fall.y=-2;fall.y+=gravity*Time.deltaTime;cc.Move(fall*Time.deltaTime);}
 public void MoveButton(string d,bool v){if(d=="f")f=v;if(d=="b")b=v;if(d=="l")l=v;if(d=="r")r=v;}
}
