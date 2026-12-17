using System.Collections;
using UnityEngine;
using Yarn.Unity;

public class ElevatorScript : MonoBehaviour
{
   public float dropDistance = 5f;
   public float speed = 2f;
   
   public AudioClip elevatorDing;
   AudioSource audioSource;

   [YarnCommand("elevator_down")]
   public void CallDown()
   {
      StartCoroutine(MoveElevator());
   }

   public IEnumerator MoveElevator() 
   {
 
      float targetY = transform.position.y - dropDistance;

      while (transform.position.y > targetY)
      {
         Vector3 p = transform.position;
         p.y = Mathf.MoveTowards(p.y, targetY, speed * Time.deltaTime);
         transform.position = p;
         yield return null;
      }
      GetComponent<AudioSource>().PlayOneShot(elevatorDing);
   }

}
