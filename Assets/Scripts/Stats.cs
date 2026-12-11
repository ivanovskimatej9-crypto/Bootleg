using UnityEngine;

public class Stats : MonoBehaviour
{
public int Score;
public float timeremaining = 60f;
public int Lives = 3;

private void Update()
{
    UpdateTimer();
}
public void AddScore(int amount)
{
    Score += amount;    // dodava poeni na score 
}
public void UpdateTimer()
{
    timeremaining -= Time.deltaTime;
    if (timeremaining <= 0)    // minusira vreme na vremeto do 0 
    {
        timeremaining = 0;
        // Handle game over logic here
    }
}
public void ReduceLife()
    {
        Lives --;    // minusira zivot na playerot
        if (Lives <= 0)
        {
            Lives = 0;
        }
    }
}