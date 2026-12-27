using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int Score = 0;
    public int Lives = 3;
    public float timeremaining = 60f;
    public int targetScore = 50;
    public bool isGameOver = false;

    private bool hasWon = false;
    private UIManager uiManager;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f; // Stava na vreme 1 znaci deka go stava vo normal speed
    }

    private void Start()
    {
        uiManager = FindAnyObjectByType<UIManager>(); // ja bara scenata za UiManager i ja cuva vo vairablata pogore
    }

    private void Update()
    {
        if (isGameOver) // ako igrata e zavrsena napravi go slednoto
        {
            if (Input.GetKeyDown(KeyCode.R))
            {                               // ako se klikne "R" restartira igrata
                Restart();
            }
            return;
        }

        UpdateTimer();  // ako igrata ne e zavrsena prodolzi go vremeto
    }

    private void UpdateTimer()
    {
        timeremaining -= Time.deltaTime;  // se izramnuva pobrzi so pospori kompjuteri za da bide isto vremeto

        if (timeremaining <= 0) // ako snemalo vreme, ne odi vo minus tuku povikaj EndGame
        {
            timeremaining = 0;
            EndGame(false);  
        }
    }

    public void AddScore(int amount) // public ovozmozuva drugi skripti da im vlaga na ovaa skripta poradi toa sto treba da se stavi score
    {
        if (isGameOver) return; // ako igrata e zavrsena, ne dodavaj score

        Score += amount;  // dodava score Score = score + amount

        if (Score >= targetScore) //ako stigne do kolku treba, igrata zavrsuva 
        {
            EndGame(true);
        }
    }

    public void LoseLife()
    {
        if (isGameOver) return;

        Lives--;  // minusira zivot lives = lives - 1

        if (Lives <= 0) // zivotite se pomali ili ednakvi so "0", end game
        {
            Lives = 0;
            EndGame(false);
        }
    }

    private void EndGame(bool isWin)
    {
        isGameOver = true; // oznacuva deka igrata e zavrsena
        hasWon = isWin; // ako e win, hasWon = true, ako e lose, hasWon = false
        Time.timeScale = 0f; // zamrznuva igrata

        uiManager.winScreen.SetActive(isWin);
        uiManager.loseScreen.SetActive(!isWin);
    }

    private void Restart()
    {
        int sceneToLoad = SceneManager.GetActiveScene().buildIndex;

        // Win: go to the next level. Lose: replay this one.
        if (hasWon)
        {
            sceneToLoad++;

            if (sceneToLoad == SceneManager.sceneCountInBuildSettings)
            {
                sceneToLoad = 0;
            }
        }

        SceneManager.LoadScene(sceneToLoad); // go to the next level or replay the current one
    }
}