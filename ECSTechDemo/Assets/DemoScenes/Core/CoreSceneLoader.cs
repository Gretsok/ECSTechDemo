using UnityEngine;
using UnityEngine.SceneManagement;

public class CoreSceneLoader : MonoBehaviour
{
    private void Awake()
    {
        var handle = SceneManager.LoadSceneAsync("CoreScene", LoadSceneMode.Additive);
        handle.completed += op =>
        {
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("CoreScene"));
        };
    }
}
