using UnityEngine;
public class Artifact:MonoBehaviour{
 public string artifactName="Ancient Ankh";bool taken;
 void Update(){transform.Rotate(0,45*Time.deltaTime,0);}
 void OnTriggerEnter(Collider c){if(taken||c.GetComponent<PlayerController>()==null)return;taken=true;if(GameManager.Instance)GameManager.Instance.Collect();Destroy(gameObject);}
}
