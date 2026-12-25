using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

public class EndGame : MonoBehaviour
{
    [YarnCommand("EndGame")]
    public static void EndTheGame()
    {
        Application.Quit();
        SceneManager.LoadScene("EndGame");
    }
}
