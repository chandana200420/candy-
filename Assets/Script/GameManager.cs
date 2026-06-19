using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int Score = 0;
    public int lives = 3;
    public bool gameOver = false;
    public TextMeshProUGUI ScoreText;
    public GameObject LivesHolder;
    public GameObject GameOverPanel;
    

    public void Awake()
    {
        instance = this;

    }
   
    // increment the score
    public void Increment()
    {  if (!gameOver)
        {
            Score++;
            ScoreText.text = Score.ToString();
        }
        
        //print(Score);
    }
    //decrement of lives
    public void Decrement()
    { if (lives > 0)
        {
            lives--;
            print(lives);

            LivesHolder.transform.GetChild(lives).gameObject.SetActive(false);
        }
      if (lives <= 0 && !gameOver)
        {
            gameOver = true;
            GameOver();
        }
    }
    public void GameOver()
    {
        CandySpawner.Instance.StopSpawningCandy();

        GameObject.Find("Player").GetComponent<PlayerController>().canMove = false;
        GameOverPanel.SetActive(true);
        print("GameOver()");
    }
    public void Restart()
    {
        SceneManager.LoadScene("Game");
    }
    public void Menu()
    {
        SceneManager.LoadScene("Main");
    }
}
