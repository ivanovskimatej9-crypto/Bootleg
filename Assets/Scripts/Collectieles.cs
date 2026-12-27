using UnityEngine;

public class Collectieles : MonoBehaviour
{
  [SerializeField] private int ScoreValue = 10;

   public void OnTriggerEnter2D(Collider2D other)
    {
     
        if (other.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.AddScore(ScoreValue);
            Destroy(gameObject); 
        }

    }

        
     
    

}
