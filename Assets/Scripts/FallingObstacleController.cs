/*using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class FallingObstacleController : MonoBehaviour
{

    float wait = 0.5f;
    public GameObject fallingObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("Fall", wait, wait);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Fall()
    {
        Instantiate(fallingObject, new Vector3(Random.Range(-10, 10), 10, 0), Quaternion.identity);
    }
}*/


using UnityEngine;
using UnityEngine.UI;

public class FallingObstacleController : MonoBehaviour
{
    [SerializeField] private float wait = 0.2f;
    [SerializeField] private GameObject fallingObject;
    [SerializeField] private Text scoreText;
    [SerializeField] private Text recordText;

    private int score = 0;
    private int record = 0;

    void Start()
    {
        // Загружаем сохранённый рекорд (если есть)
        LoadRecord();

        InvokeRepeating("Fall", wait, wait);
        UpdateUI();
    }

    void LoadRecord()
    {
        // PlayerPrefs - способ сохранять данные между запусками игры
        // "HighScore" - ключ, по которому сохраняем значение
        record = PlayerPrefs.GetInt("HighScore", 0);
    }

    void SaveRecord()
    {
        PlayerPrefs.SetInt("HighScore", record);
        PlayerPrefs.Save();  // Сохраняем на диск
    }

    void Fall()
    {
        Vector3 spawnPos = new Vector3(Random.Range(-10f, 10f), 10f, 0f);
        GameObject newObstacle = Instantiate(fallingObject, spawnPos, Quaternion.identity);
        Destroy(newObstacle, 5f);

        score++;

        if (score > record)
        {
            record = score;
            SaveRecord();  // Сохраняем новый рекорд
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Счёт: " + score;

        if (recordText != null)
            recordText.text = "Рекорд: " + record;
    }

    public void GameOver()
    {
        CancelInvoke("Fall");
        score = 0;
        UpdateUI();
        // Рекорд остаётся сохранённым!
    }

    // Опционально: кнопка для сброса рекорда
    public void ResetRecord()
    {
        record = 0;
        SaveRecord();
        UpdateUI();
    }
}