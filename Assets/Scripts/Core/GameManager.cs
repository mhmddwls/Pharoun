using UnityEngine;
public class GameManager : MonoBehaviour {
 public static GameManager Instance; public int Artifacts, XP, Health=100;
 void Awake(){ if(Instance!=null){Destroy(gameObject);return;} Instance=this; DontDestroyOnLoad(gameObject); Load();}
 public void Collect(){Artifacts++;XP+=25;Save();}
 public void Save(){PlayerPrefs.SetInt("artifacts",Artifacts);PlayerPrefs.SetInt("xp",XP);PlayerPrefs.SetInt("health",Health);PlayerPrefs.Save();}
 public void Load(){Artifacts=PlayerPrefs.GetInt("artifacts",0);XP=PlayerPrefs.GetInt("xp",0);Health=PlayerPrefs.GetInt("health",100);}
}
