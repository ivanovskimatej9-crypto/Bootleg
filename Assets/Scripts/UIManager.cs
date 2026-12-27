using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
  public TMP_Text ScoreText;
  public TMP_Text TimeText;
  public TMP_Text LivesText;
  public GameObject winScreen;
  public GameObject loseScreen;
  public TMP_Text winStatsText;
  public TMP_Text loseStatsText;

private void Start()
{
  UpdateUI();
}
private void Update()
{
  UpdateUI();
}
private void UpdateUI()

{
  GameManager gameManager = GameManager.Instance;
  ScoreText.text = "Score: " + gameManager.Score;
  TimeText.text = "Time: " + gameManager.timeremaining.ToString("F1"); // F1 se koristi za da se prikaze edna decimala
  LivesText.text = "Lives: " + gameManager.Lives;

  string stats = "Score: " + gameManager.Score + "\n" +
                 "Time: " + gameManager.timeremaining.ToString("F1") + "\n" +
                 "Lives: " + gameManager.Lives;
  winStatsText.text = stats;
  loseStatsText.text = stats;
}
}