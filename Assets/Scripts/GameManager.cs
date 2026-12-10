using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject powerupPrefab;
    public GameObject audioPlayer;
    public GameObject playerPrefab;
    public GameObject enemyOnePrefab;
    public GameObject vertEnemyPrefab;
    public GameObject cloudPrefab;
    public GameObject coinPrefab;
    public GameObject healthPrefab;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI powerupText;
    public AudioClip powerupSound;
    public AudioClip powerdownSound;
    public AudioClip shootSound;
    public AudioClip coinSound;
    public AudioClip gainlifeSound;
    public AudioClip explosion_soundSound;

    public float horizontalScreenSize;
    public float verticalScreenSize;

    public int score;

    // Start is called before the first frame update
    void Start()
    {
        horizontalScreenSize = 10f;
        verticalScreenSize = 6.5f;
        score = 0;
        Instantiate(playerPrefab, transform.position, Quaternion.identity);
        CreateSky();
        InvokeRepeating("CreateEnemy", 1, 3);
        InvokeRepeating("CreateVertEnemy", 1, 2);
        InvokeRepeating("CreateCoin", 1, 3);
        InvokeRepeating("CreateHealth", 1, 25);

        StartCoroutine(SpawnPowerup());
        powerupText.text = "No powerups yet!";

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void CreateEnemy()
    {
        Instantiate(enemyOnePrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize) * 0.9f, verticalScreenSize, 0), Quaternion.Euler(180, 0, 0));
    }

    void CreateVertEnemy()
    {
        Instantiate(vertEnemyPrefab, new Vector3(-horizontalScreenSize,Random.Range(-horizontalScreenSize, horizontalScreenSize) * 0.9f, 0), Quaternion.Euler(180, 0, 0));
    }

    void CreateSky()
    {
        for (int i = 0; i < 30; i++)
        {
            Instantiate(cloudPrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize), Random.Range(-verticalScreenSize, verticalScreenSize), 0), Quaternion.identity);
        }
        
    }
    void CreateCoin() 
    {
        Instantiate(coinPrefab, new Vector3(Random.Range(-9f, 9f), 6.5f, 0), Quaternion.identity);
    }

    void CreateHealth()
    {
        Instantiate(healthPrefab, new Vector3(Random.Range(-9f, 9f), 6.5f, 0), Quaternion.identity);
    }

    void CreatePowerup()
    {
        Instantiate(powerupPrefab, new Vector3(Random.Range(-horizontalScreenSize * 0.8f, horizontalScreenSize * 0.8f), verticalScreenSize, 0), Quaternion.identity);
    }

    IEnumerator SpawnPowerup()
    {
        float spawnTime = Random.Range(3, 5);
        yield return new WaitForSeconds(spawnTime);
        CreatePowerup();
        StartCoroutine(SpawnPowerup());
    }

    public void ManagePowerupText(int powerupType)
    {
        switch (powerupType)
        {
            case 1:
                powerupText.text = "Speed!";
                break;
            case 4:
                powerupText.text = "Shield!";
                break;
            default:
                powerupText.text = "No powerups yet!";
                break;
        }
    }

    public void PlaySound(int whichSound)
    {
        switch (whichSound)
        {
            case 1:
                audioPlayer.GetComponent<AudioSource>()
                .PlayOneShot(powerupSound);
                break;
            case 2:
                audioPlayer.GetComponent<AudioSource>()
                .PlayOneShot(powerdownSound);
                break;
            case 3:
                audioPlayer.GetComponent<AudioSource>()
                .PlayOneShot(shootSound);
                break;
            case 4:
                audioPlayer.GetComponent<AudioSource>()
                .PlayOneShot(coinSound);
                break;
            case 5:
                audioPlayer.GetComponent<AudioSource>()
                .PlayOneShot(explosion_soundSound);
                break;
            case 6:
                audioPlayer.GetComponent<AudioSource>()
                .PlayOneShot(gainlifeSound);
                break;
        }
    }

    public void AddScore(int earnedScore)
    {
        score = score + earnedScore;
        scoreText.text = "Score: " + score;
    }

    public void ChangeLivesText (int currentLives)
    {
        livesText.text = "Lives: " + currentLives;
    }

    public void EndGame()
    {
        PlayerPrefs.SetInt("FinalScore", score);

        if (score > PlayerPrefs.GetInt("HighScore", 0))
        {
            PlayerPrefs.SetInt("HighScore", score);
        }

        PlayerPrefs.Save();

        SceneManager.LoadScene("GameOver");
    }
}
