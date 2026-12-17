using UnityEngine;
using TMPro;

public class UIController : MonoBehaviour
{
    public TMP_Text scoreText;
    public GameObject winPanel;

    void Update()
    {
        if (GameManager.Instance == null) return;
        scoreText.text = "Score: " + GameManager.Instance.score;
        winPanel.SetActive(GameManager.Instance.isWin);
    }
}
