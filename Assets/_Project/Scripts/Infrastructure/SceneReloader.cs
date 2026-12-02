using UnityEngine.SceneManagement;

public class SceneReloader : ISceneReloader
{
    public void Reload()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.buildIndex);
    }
}