using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public bool isRaceStarted = false;
    public float raceTimer = 0f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Update()
    {
        if (isRaceStarted)
        {
            raceTimer += Time.deltaTime;
        }
    }

    public void StartRace()
    {
        isRaceStarted = true;
        raceTimer = 0f;
    }

    public void FinishRace()
    {
        isRaceStarted = false;
        Debug.Log("Race Finished! Time: " + raceTimer);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}