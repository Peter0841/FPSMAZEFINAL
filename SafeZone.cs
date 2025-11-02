using UnityEngine;

public class SafeZone : MonoBehaviour
{
    public bool gameStarted = false; 

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && !gameStarted)
        {
            gameStarted = true;
            Debug.Log("Player left safe zone. Game starts!");
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && gameStarted)
        {
            CharacterController cc = other.GetComponent<CharacterController>();
            if (cc != null)
            {
                Vector3 pushDirection = (other.transform.position - transform.position).normalized;
                pushDirection.y = 0; 
                cc.Move(pushDirection * 5f * Time.deltaTime);
            }
        }
    }
}