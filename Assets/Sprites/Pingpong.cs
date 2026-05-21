using UnityEngine;
using UnityEngine.UI;

public class Pingpong : MonoBehaviour
{
    public float scaleAmount = 0.2f;   // How much to grow/shrink
    public float speed = 2f;           // Animation speed

    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale; // Save button's original size
    }

    void Update()
    {
        // PingPong between 0 and 1 → oscillates smoothly
        float pingPong = Mathf.PingPong(Time.time * speed, 1f);

        // Scale button up & down
        transform.localScale = originalScale * (1 + scaleAmount * pingPong);
    }
}
