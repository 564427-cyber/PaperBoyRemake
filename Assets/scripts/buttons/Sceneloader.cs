using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Sceneloader : MonoBehaviour
{
    public void SceneChange()
    {
        SceneManager.LoadScene(0);
    }
}