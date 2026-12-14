using Mono.Cecil;
using UnityEngine;
using UnityEngine.SceneManagement;
public class ChangeScene : MonoBehaviour
{
    public static void MoveToScene(int sceneID)
    {
        SceneManager.LoadScene(sceneID);
    }
}
