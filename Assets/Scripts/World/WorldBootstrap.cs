using UnityEngine;
public class WorldBootstrap:MonoBehaviour{
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Init(){if(!FindObjectOfType<WorldBootstrap>())new GameObject("WorldBootstrap").AddComponent<WorldBootstrap>();}
 Material M(Color c){var m=new Material(Shader.Find("Standard"));m.color=c;return m;}
 GameObject Prim(PrimitiveType t,string n,Vector3 p,Vector3 s,Color c){var o=GameObject.CreatePrimitive(t);o.name=n;o.transform.position=p;o.transform.localScale=s;o.GetComponent<Renderer>().material=M(c);return o;}
 void Start(){new GameObject("GameManager").AddComponent<GameManager>();new GameObject("QuestManager").AddComponent<QuestManager>();new GameObject("HUD").AddComponent<SimpleHUD>();
 Prim(PrimitiveType.Cube,"Desert",new Vector3(0,-.6f,0),new Vector3(180,1,180),new Color(.76f,.62f,.38f));
 Prim(PrimitiveType.Cube,"Nile",new Vector3(0,-.02f,35),new Vector3(18,.12f,180),new Color(.1f,.4f,.7f));
 Pyramid("Great Pyramid",new Vector3(-25,0,15),18);Pyramid("Second Pyramid",new Vector3(-48,0,32),13);
 Prim(PrimitiveType.Cube,"Temple",new Vector3(25,2,5),new Vector3(22,5,16),new Color(.72f,.58f,.4f));
 var light=new GameObject("Sun").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.2f;light.transform.rotation=Quaternion.Euler(50,-30,0);
 var player=new GameObject("Player");player.transform.position=new Vector3(0,1,-10);player.AddComponent<CharacterController>();player.AddComponent<PlayerController>();player.AddComponent<WeaponController>();
 var visual=Prim(PrimitiveType.Capsule,"PlayerVisual",player.transform.position,new Vector3(.65f,1,.65f),new Color(.2f,.3f,.2f));Destroy(visual.GetComponent<Collider>());visual.transform.SetParent(player.transform);visual.transform.localPosition=Vector3.zero;
 var cam=new GameObject("Main Camera").AddComponent<Camera>();cam.tag="MainCamera";cam.transform.SetParent(player.transform);cam.transform.localPosition=new Vector3(0,2.5f,-5);cam.transform.localRotation=Quaternion.Euler(15,0,0);
 for(int i=0;i<5;i++){var a=Prim(PrimitiveType.Sphere,"Artifact "+i,new Vector3(5+i*4,1,5),Vector3.one*.8f,new Color(.95f,.65f,.05f));a.GetComponent<Collider>().isTrigger=true;a.AddComponent<Rigidbody>().isKinematic=true;a.AddComponent<Artifact>();}
 var enemy=Prim(PrimitiveType.Capsule,"Desert Guardian",new Vector3(10,1,14),Vector3.one,new Color(.5f,.1f,.08f));enemy.AddComponent<Enemy>();
 }
 void Pyramid(string n,Vector3 p,float h){var o=Prim(PrimitiveType.Cube,n+" placeholder",p+Vector3.up*h*.25f,new Vector3(h,h*.5f,h),new Color(.78f,.67f,.48f));o.transform.rotation=Quaternion.Euler(0,45,0);}
}
