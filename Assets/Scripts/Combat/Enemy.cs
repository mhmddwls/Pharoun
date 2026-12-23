using UnityEngine;
public class Enemy:MonoBehaviour{
 public int health=50;public void TakeDamage(int n){health-=Mathf.Abs(n);if(health<=0)Destroy(gameObject);}
}
