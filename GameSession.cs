using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
    [SerializeField] int playerLives = 3;
    [SerializeField] int score = 0;

    [SerializeField] TextMeshProUGUI livesText;
    [SerializeField] TextMeshProUGUI scoreText;

    void Awake() //싱글턴
    {
        int numGameSessions = FindObjectsOfType<GameSession>().Length; // 1. 현재 씬에 'GameSession' 컴포넌트가 몇 개 있는지 찾습니다.
        if (numGameSessions > 1) // 2. 만약 1개보다 많다면 (즉, 이미 DontDestroyOnLoad로 유지된 GameSession이 있는데 새로 또 생성되려 한다면)
        {
            Destroy(gameObject); // 3. 새로 생성된 자기 자신을 파괴합니다.
        }
        else // 4. 1개뿐이라면 (최초의 GameSession이라면)
        {
            DontDestroyOnLoad(gameObject); // 5. 이 오브젝트를 씬이 바뀌어도 파괴되지 않도록 설정합니다.
        }    
    }

    void Start()
    {
        livesText.text = "Life : " + playerLives.ToString(); // 인트를 스트링으로 변환
        scoreText.text = "Score : " + score.ToString();
    }

    public void ProcessPlayerDeath()
    {
        if (playerLives > 1) // 1. 생명이 1개보다 많으면 (즉, 2개 이상이면)
        {
            TakeLife(); // 2. 생명을 깎고 현재 레벨을 다시 시작합니다.
        }
        else // 3. 그렇지 않으면 (생명이 1개이거나 0개이면)
        {
            ResetGameSession(); // 4. 게임을 완전히 리셋합니다.
        }    
    }

    public void AddToScore(int pointsToAdd)
    {
        score += pointsToAdd;
        scoreText.text = "Score : " + score.ToString();

    }

    void TakeLife()
    {
        playerLives--;
        int currentScenIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScenIndex);
        livesText.text = "Life : " + playerLives.ToString();
    }

    void ResetGameSession()
    {
        FindObjectOfType<ScenePersist>().ResetScenePersist();
        SceneManager.LoadScene(0); // 1. 첫 번째 씬(보통 메인 메뉴)으로 돌아갑니다.
        Destroy(gameObject); // 2. 이 GameSession 오브젝트를 "파괴"합니다.
    }
}
