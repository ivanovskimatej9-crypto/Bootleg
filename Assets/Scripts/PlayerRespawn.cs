using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Transform respawnPoint;
    private Rigidbody2D rb;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    public void setCheckpoint(Transform checkpoint)
    {
        respawnPoint = checkpoint;
    }
    public void Respawn()
    {
        transform.position = respawnPoint.position;
        rb.linearVelocity = Vector2.zero;
        FindAnyObjectByType<Stats>().ReduceLife();
    }
}