using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    public TextMeshPro scoreText;

    void Update()
    {
        scoreText.text = "High Score " + GameManager.Instance.highScore;
    }
}
