using UnityEngine;
public class QuestManager:MonoBehaviour{
 public static QuestManager Instance;public int found;void Awake(){Instance=this;}
 public void ArtifactFound(){found++;if(found>=3)Debug.Log("Quest complete: Three artifacts discovered!");}
}
