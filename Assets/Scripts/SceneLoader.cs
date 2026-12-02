using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadGameScene(string LabScene)
    {
        SceneManager.LoadScene(LabScene);
    }
}
