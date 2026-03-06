using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Hedef Ayarları")]
    [SerializeField] private Transform target;
    
    [Header("Takip Ayarları")]
    [SerializeField] private float smoothSpeed = 5f;

    private float initialX;
    private float initialZ;
    private float highestY;

    private void Start()
    {
        initialX = transform.position.x;
        initialZ = transform.position.z;
        highestY = transform.position.y;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        if (target.position.y > highestY)
        {
            highestY = target.position.y;
        }

        Vector3 targetPosition = new Vector3(initialX, highestY, initialZ);
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
    }
}
