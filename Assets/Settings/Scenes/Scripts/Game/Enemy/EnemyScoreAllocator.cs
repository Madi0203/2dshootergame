using UnityEngine;

public class EnemyScoreAllocator : MonoBehaviour
{
    [SerializeField] private int _killScore = 10;

    private ScoreController _scoreController;
    private YouWinManager _youWinManager;

    private void Awake()
    {
        _scoreController = FindObjectOfType<ScoreController>();
        _youWinManager = FindObjectOfType<YouWinManager>();

        if (_youWinManager == null)
            Debug.LogError("YouWinManager NOT FOUND IN SCENE");

        if (_scoreController == null)
            Debug.LogError("ScoreController NOT FOUND IN SCENE");
    }

    public void AllocateScore()
    {
        Debug.Log("AllocateScore CALLED");

        _scoreController?.AddScore(_killScore);
        _youWinManager?.AddScore(_killScore);
    }
}
