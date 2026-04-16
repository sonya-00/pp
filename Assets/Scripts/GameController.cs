using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;

    public Canvas GameOverCanvas;
    public TMP_Text TimerText;
     
    private void Awake()
    {
        if (playerController != null)
        {
            playerController.PlayerDied += WhenPlayerDies;
        }

        if (GameOverCanvas.gameObject.activeSelf)
        {
            GameOverCanvas.gameObject.SetActive(false);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   



    void WhenPlayerDies()
    {
        GameOverCanvas.gameObject.SetActive(true);
        TimerText.text = "You Lasted:" + Math.Round(Time.timeSinceLevelLoad, 2);

        if (playerController != null)
        {
            playerController.PlayerDied -= WhenPlayerDies;
        }

    }

    public void RetryClicked()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    }

}
