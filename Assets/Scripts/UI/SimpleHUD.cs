using UnityEngine;
public class SimpleHUD:MonoBehaviour{
 PlayerController p;void Start(){p=FindObjectOfType<PlayerController>();}
 void OnGUI(){int n=GameManager.Instance?GameManager.Instance.Artifacts:0;GUI.Box(new Rect(10,10,220,55),"PHARAOH: ANCIENT EGYPT\nArtifacts: "+n);if(!p)return;
 float y=Screen.height-60;Hold(new Rect(90,y,65,48),"▲","f");Hold(new Rect(20,y,65,48),"◀","l");Hold(new Rect(160,y,65,48),"▶","r");Hold(new Rect(90,y-50,65,48),"▼","b");
 if(GUI.Button(new Rect(Screen.width-105,y,95,48),"ATTACK"))p.GetComponent<WeaponController>().Attack();}
 void Hold(Rect r,string s,string d){p.MoveButton(d,GUI.RepeatButton(r,s));}
}
