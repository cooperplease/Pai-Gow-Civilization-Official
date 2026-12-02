using System.Threading.Tasks;
using UnityEngine;

public class CardGamePrefabManager : MonoBehaviour
{
    public PlayingAreaVisual playingAreaVisual;
    public async Task<CardPlayer> StartGame(CardPlayer player1, CardPlayer player2)
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        
        CardGameManager gameManager = new CardGameManager(player1, player2, playingAreaVisual);
        CardPlayer winner = await gameManager.StartGame();
        
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        return winner;
    }
}
