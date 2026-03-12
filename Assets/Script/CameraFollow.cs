using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;
    public float offsetX = 0;

    void LateUpdate()
    {
        Vector3 newPosition = transform.position;
        newPosition.x = Mathf.Lerp(transform.position.x, target.position.x + offsetX, smoothSpeed * Time.deltaTime);

        transform.position = newPosition;
    }
}