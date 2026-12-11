using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public SpriteRenderer flag;
    private bool isTriggered;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (isTriggered) 
            {
                return; 
            }
            other.GetComponent<PlayerRespawn>().setCheckpoint(transform);
            flag.color = Color.green;
            isTriggered = true; 
        }
    }
}
