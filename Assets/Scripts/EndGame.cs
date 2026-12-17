using UnityEngine;
using Yarn.Unity;

public static class EndGame
{
    [YarnCommand("EndGame")]
    public static void EndTheGame()
    {
        Application.Quit();
    }
}
