using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GameOverUI : BaseBehaviour
{
    [SerializeField] GameObject ui;
    [SerializeField] TMP_Text infoText;
    [SerializeField] Button restartButton;

    void Start()
    {
        restartButton.onClick.RemoveAllListeners();
        restartButton.onClick.AddListener(() => SceneManager.LoadScene(0));

        ui.SetActive(false);

        GameController.OnGameOver += OnGameOver;
    }

    void OnDestroy()
    {
        GameController.OnGameOver -= OnGameOver;
    }

    public void OnGameOver()
    {
        infoText.text = $"Score: {GameController.Instance.Score}<br>Enemy Slain: {GameController.Instance.EnemySlain}";
        ui.SetActive(true);
    }
}