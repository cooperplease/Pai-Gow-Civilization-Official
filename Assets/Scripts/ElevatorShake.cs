using UnityEngine;

public class ElevatorShake : MonoBehaviour
{
    public float amount = 0.015f;
    public float tilt = 0.25f;
    public float speed = 6f;

    Vector3 startPos;
    Quaternion startRot;

    void Start()
    {
        startPos = transform.localPosition;
        startRot = transform.localRotation;
    }

    void LateUpdate()
    {
        float t = Time.time * speed;
        float x = Mathf.PerlinNoise(t, 0.1f) - 0.5f;
        float y = Mathf.PerlinNoise(0.1f, t) - 0.5f;
        float z = Mathf.PerlinNoise(t, t + 5f) - 0.5f;

        transform.localPosition = startPos + new Vector3(x, y, 0) * 2f * amount;
        transform.localRotation = startRot * Quaternion.Euler(0, 0, z * 2f * tilt);
    }
}
