using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class YouWinManager : MonoBehaviour
{
    [Header("Win Condition")]
    public int targetScore = 50;

    [Header("UI")]
    [SerializeField] private GameObject youWinPanel;
    [SerializeField] private TMP_Text scoreText;

    private int currentScore = 0;
    private bool hasWon = false;

    private void Start()
    {
        youWinPanel.SetActive(false);
    }

    public void AddScore(int amount)
    {
        Debug.Log("YouWinManager.AddScore CALLED with: " + amount);

        if (hasWon) return;

        currentScore += amount;
        Debug.Log("CurrentScore = " + currentScore + " / Target = " + targetScore);

        if (currentScore >= targetScore)
        {
            Debug.Log("WIN CONDITION MET");
            Win();
        }
    }



    private void Win()
    {
        hasWon = true;
        Time.timeScale = 0f;

        youWinPanel.SetActive(true);
        scoreText.text = "Score: " + currentScore;
    }

    public void Home()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main Menu");
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;

        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
    }


}

