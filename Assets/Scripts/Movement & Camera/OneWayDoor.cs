using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using Yarn.Unity;

public class OneWayDoor : MonoBehaviour
{
    public CanvasGroup fade;
    public Transform spawnPoint;
    public bool locked = true;

    public bool isElevatorDoor;
    public string nextScene;

    public MonoBehaviour[] movementLock;
    public PlayerController playerController;

    IEnumerator OnTriggerEnter(Collider other)
    {
        if((locked && !isElevatorDoor) || !other.CompareTag("Player")) yield break;
        if(locked || !other.CompareTag("Player")) yield break;
        
        SoundManager.Play(SoundManager.Instance.door);

        //GetComponent<Collider>().enabled = false;
        foreach (var s in movementLock) s.enabled = false;
        playerController.StopMovement();

        for(float i = 0; i < 1; i += Time.deltaTime)
        {
            fade.alpha = i;
            yield return null;
        }
        fade.alpha = 1;

        if (isElevatorDoor)
        {
            SceneManager.LoadScene(nextScene);
            fade.alpha = 0;
            yield break;
        }

        Rigidbody rb = other.attachedRigidbody;
        rb.position = spawnPoint.position;
        rb.rotation = spawnPoint.rotation;
        rb.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);

        foreach(var s in movementLock) s.enabled = true;
        GetComponent<Collider>().enabled = true;

        for(float i = 1; i > 0; i -= Time.deltaTime)
        {
            fade.alpha = i;
            yield return null;
        }
        fade.alpha = 0;
    }

    [YarnCommand("Unlock")]
    public void Unlock()
    {
        locked = false;
    }

    [YarnCommand("Lock")]
    public void Lock()
    {
        locked = true;
    }
}