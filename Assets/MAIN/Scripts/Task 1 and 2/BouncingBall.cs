using UnityEngine;

public class BouncingBall : MonoBehaviour
{
    public float speedThreshold = 0.5f;
    public float bounceForce = 10f;
    private Rigidbody rb;
    private Renderer rend;
    private float lowSpeedTimer = 0f;
    private float currentSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rend = GetComponent<Renderer>();
        rb.AddForce(Vector3.up * bounceForce, ForceMode.VelocityChange);
    }

    void FixedUpdate()
    {
        currentSpeed = rb.linearVelocity.magnitude;

        if (rb.linearVelocity.y <= 0.1f && transform.position.y <= 1.5f)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, bounceForce, rb.linearVelocity.z);
        }
    }

    void Update()
    {
        if (currentSpeed < speedThreshold)
        {
            rend.material.color = Color.gray;
            lowSpeedTimer += Time.deltaTime;
        }
        else
        {
            rend.material.color = Color.Lerp(Color.green, Color.red, currentSpeed / 5f);
            lowSpeedTimer = 0f;
        }
    }
}