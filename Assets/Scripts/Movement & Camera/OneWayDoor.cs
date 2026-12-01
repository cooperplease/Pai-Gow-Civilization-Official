using UnityEngine;
using System.Collections;
using UnityEngine.Serialization;

public class OneWayDoor : MonoBehaviour
{
    public CanvasGroup fade;
    public Transform spawnPoint;
    
    [SerializeField] public MonoBehaviour[] movementLock;
    
    public PlayerController playerController;

    IEnumerator OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        GetComponent<Collider>().enabled = false;

        foreach (var s in movementLock) s.enabled = false;

        playerController.StopMovement();

        for (float i = 0; i < 1; i += Time.deltaTime)
        {
            fade.alpha = i; 
            yield return null;
        }

        fade.alpha = 0;
        
        rb.position = spawnPoint.position;
        rb.rotation = spawnPoint.rotation;
        rb.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
        
        foreach(var i in movementLock)
        {
            i.enabled = true;
        }
    }
}
