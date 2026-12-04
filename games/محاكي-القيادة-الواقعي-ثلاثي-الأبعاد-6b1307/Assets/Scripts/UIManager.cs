using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour {
    public Rigidbody playerRb;
    public Text speedText;

    void Update() {
        if (playerRb != null && speedText != null) {
            float speed = playerRb.velocity.magnitude * 3.6f;
            speedText.text = "السرعة: " + speed.ToString("F0") + " كم/س";
        }
    }
}