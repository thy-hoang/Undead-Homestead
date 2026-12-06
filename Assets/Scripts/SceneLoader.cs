/***************************************************************
*file: SceneLoader.cs
*author: Josephine Villar
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program loads a specified Unity scene when the
*scene loading function is called.
*
****************************************************************/

using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    //function: LoadGameScene
    //purpose: this function loads the Unity scene specified by the scene name
    public void LoadGameScene(string labScene)
    {
        SceneManager.LoadScene(labScene);
    }
}