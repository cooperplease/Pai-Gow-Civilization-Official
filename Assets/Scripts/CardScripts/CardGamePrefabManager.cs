using System.Threading.Tasks;
using UnityEngine;

public class CardGamePrefabManager : MonoBehaviour
{
    public PlayingAreaVisual playingAreaVisual;
    public Transform cameraFocus;
    public Transform playerPosition;

    public async Task<CardPlayer> StartGame(CardPlayer player1, CardPlayer player2)
    {
        Transform focus = cameraFocus != null ? cameraFocus : playingAreaVisual != null ? playingAreaVisual.transform : transform;

        if (!GameplayLock.TryLock(focus, playerPosition))
        {
            return null;
        }

        CursorLockMode previousLock = Cursor.lockState;
        bool previousVisible = Cursor.visible;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        try
        {
            CardGameManager gameManager = new CardGameManager(player1, player2, playingAreaVisual);
            return await gameManager.StartGame();
        }
        finally
        {
            Cursor.lockState = previousLock;
            Cursor.visible = previousVisible;
            GameplayLock.Unlock();
        }
    }
}
