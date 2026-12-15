using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
  public TMP_Text ScoreText;
  public TMP_Text TimeText;
  public TMP_Text LivesText;
  public GameObject winScreen;
  public GameObject loseScreen;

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
  ScoreText.text = "Score: " + FindAnyObjectByType<Stats>().Score;
  TimeText.text = "Time: " + FindAnyObjectByType<Stats>().timeremaining.ToString("F1"); // F1 se koristi za da se prikaze edna decimala
  LivesText.text = "Lives: " + FindAnyObjectByType<Stats>().Lives;

}
}