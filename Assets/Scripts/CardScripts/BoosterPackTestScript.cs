using UnityEngine;

public class BoosterPackTestScript : MonoBehaviour
{
    [SerializeField] private GameObject inventoryManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventoryManager.GetComponent<InventoryManagerUI>().OpenWithBoosterPack(GlobalVariables.GetBoosterContents("Old Man"));
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
