using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    [SerializeField] private float speed = 2f;
    [SerializeField] private float distance = 1.5f;

    private Vector3 startPos;

    private void Awake()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        float pingPong = Mathf.PingPong(Time.time * speed, distance * 2f) - distance;
        transform.position = new Vector3(startPos.x + pingPong, startPos.y, startPos.z);
    }
}
