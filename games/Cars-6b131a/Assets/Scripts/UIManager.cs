using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text timerText;
    public Text speedText;
    public Rigidbody carRigidbody;

    private void Update()
    {
        if (GameManager.Instance.isRaceStarted)
        {
            timerText.text = "Time: " + GameManager.Instance.raceTimer.ToString("F2");
            float speed = carRigidbody.velocity.magnitude * 3.6f; // Convert m/s to km/h
            speedText.text = "Speed: " + Mathf.RoundToInt(speed) + " km/h";
        }
    }
}