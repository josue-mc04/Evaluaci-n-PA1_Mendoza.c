using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonScenes : MonoBehaviour
{
    [SerializeField] private string Scene;

    public void ChangeToScene()
    {
        SceneManager.LoadScene(Scene);
    }
}
