using UnityEngine;
using UnityEngine.SceneManagement;

public class clickScnceHQ : MonoBehaviour
{
    public void LoadMyScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
}