using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

public class SceneCommands : MonoBehaviour
{
    public CanvasGroup fade; 
    public float fadeDuration = 1f;

    [YarnCommand("load_scene")]
    public async Task LoadScene(string sceneName)
    {
        if (fade != null)
        {
            for (float a = 0; a < 1; a += Time.deltaTime / fadeDuration)
            {
                fade.alpha = a;
                await Awaitable.NextFrameAsync();
            }
            fade.alpha = 1;
        }

        SceneManager.LoadScene(sceneName);
    }
}