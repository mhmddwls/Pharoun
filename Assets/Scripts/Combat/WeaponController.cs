using UnityEngine;
public class WeaponController:MonoBehaviour{
 public void Attack(){if(Physics.Raycast(transform.position+Vector3.up,transform.forward,out RaycastHit h,4)){Enemy e=h.collider.GetComponentInParent<Enemy>();if(e)e.TakeDamage(25);}}
 void Update(){if(Input.GetKeyDown(KeyCode.F)||Input.GetMouseButtonDown(0))Attack();}
}
