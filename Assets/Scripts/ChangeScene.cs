using Mono.Cecil;
using UnityEngine;
using UnityEngine.SceneManagement;
public class ChangeScene : MonoBehaviour
{

    //static is used so that the function can be called from any script using ChangeScene.MoveToScene(x)
    //loads new scene
    public static void MoveToScene(int sceneID)
    {
        SceneManager.LoadScene(sceneID);
    }
}
