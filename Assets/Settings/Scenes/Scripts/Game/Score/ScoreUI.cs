
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    private TMP_Text _scoreText;
    private ScoreController _scoreController;

    private void Awake()
    {
        _scoreText = GetComponent<TMP_Text>();
        _scoreController = FindObjectOfType<ScoreController>();
    }

    public void UpdateScore()
    {
        _scoreText.text = $"Score: {_scoreController.Score}";
    }
}
