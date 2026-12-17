using UnityEngine;
using Yarn.Unity;

public class EndGame
{
    [YarnCommand("EndGame")]
    public void EndTheGame()
    {
        Application.Quit();
    }
}
