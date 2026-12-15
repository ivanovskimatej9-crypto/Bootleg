using UnityEngine;
using UnityEngine.SceneManagement;
public class Stats : MonoBehaviour
{
public int Score;
public float timeremaining = 60f;
public int Lives = 3;
public bool isGameOver;
public int targetScore; // ako e public staveno e vo instructorot vo unity, i tamu moze da se smeni kolku moze da bide target score

private void Update()
{
    if (isGameOver && Input.GetKeyDown(KeyCode.R))
        {
            Restart();
        }
    UpdateTimer();
}
public void AddScore(int amount)
{
   if (isGameOver)
        {
            return;    
        }
    Score += amount;    // dodava poeni na score
    if (Score >= targetScore)    // ako score e pogolem ili ednakov na target score, zavrsi igra
    {
        EndGame(true);
    } 
}
public void UpdateTimer()
{
   if (isGameOver)
        {
            return;    
        }
    timeremaining -= Time.deltaTime; //minusira vremeto od posledniot frane na igrata, Time.deltaTime e vremeto od posledniot frame
    if (timeremaining <= 0)    // minusira vreme na vremeto do 0 
    {
         
        timeremaining = 0;
        EndGame(false);
        // Handle game over logic here
    }
}
public void ReduceLife()
    {
        if (isGameOver)
        {
            return;
        }
        Lives --;    // minusira zivot na playerot
        if (Lives <= 0)
        {
            Lives = 0;
            EndGame(false);
        }
    }
    public void EndGame(bool isWin)
    {
        isGameOver = true;
        Time.timeScale = 0f;
        UIManager uiManager = FindAnyObjectByType<UIManager>(); // naogja vo ui manager skripta za da se aktivira eden od screenovite
        uiManager.winScreen.SetActive(isWin); // win screen
        uiManager.loseScreen.SetActive(!isWin); // not win 
        if (isWin)
        {
            Debug.Log("You Win!");
        }
        else
        {
            Debug.Log("Game Over!");
        }
    }
    public void Restart()
    {
        Time.timeScale = 1f; //Reset the time scale to normal
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex; // Get the current scene index
        int nextSceneIndex = currentSceneIndex + 1; // odi na slednata scena/level vo igrata
        if (nextSceneIndex == SceneManager.sceneCountInBuildSettings) // ako e poslednata scena, vrati na prvata scena
        {
            nextSceneIndex = 0;
        }
        SceneManager.LoadScene(nextSceneIndex); // Load the next scene
    }
}