using System.Threading.Tasks;
using UnityEngine;

public class CardGamePrefabManager : MonoBehaviour
{
    public PlayingAreaVisual playingAreaVisual;
    public Transform cameraFocus;
    public Transform playerPosition;

    [SerializeField] private GameObject InventoryPrefab;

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
        
        bool playerWon = false;

        try
        {
            CardGameManager gameManager = new CardGameManager(player1, player2, playingAreaVisual);
            CardPlayer winner = await gameManager.StartGame();

            if (winner != null && winner == player1)
            {
                playerWon = true;
                HandlePlayerWin();
            }

            return winner;
        }
        finally
        {
            if (!playerWon)
            {
                Cursor.lockState = previousLock;
                Cursor.visible = previousVisible;
                GameplayLock.Unlock();
            }
        }
    }

    private void HandlePlayerWin()
    {
        Time.timeScale = 0f;

        if (InventoryPrefab != null)
        {
            GameObject winObj;
            if (InventoryPrefab.scene.IsValid())
            {
                InventoryPrefab.SetActive(true);
                winObj = InventoryPrefab;
            }else
            {
                winObj = Instantiate(InventoryPrefab);
            }
            
            InventoryManagerUI inventoryManager = winObj.GetComponentInChildren<InventoryManagerUI>();
            if (inventoryManager != null)
            {
                inventoryManager.OpenWithBoosterPack(GlobalVariables.GetBoosterContents("Old Man"));
            }
        }
    }
}
