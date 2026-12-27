using UnityEngine;

public class Hazard : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.LoseLife();
            other.gameObject.GetComponent<PlayerRespawn>().Respawn();
        }
    }

  
}
