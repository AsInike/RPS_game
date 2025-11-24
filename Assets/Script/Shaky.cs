using UnityEngine;

public class ShakyRotation : MonoBehaviour
{
    [Header("Shake Settings")]
    public float rotationAngle = 10f;    
    public float rotationSpeed = 5f;

    private float startRotationZ;

    void Start()
    {
        startRotationZ = transform.localEulerAngles.z;
    }

    void Update()
    {
        float angle = startRotationZ + Mathf.Sin(Time.time * rotationSpeed) * rotationAngle;
        transform.localEulerAngles = new Vector3(
            transform.localEulerAngles.x,
            transform.localEulerAngles.y,
            angle
        );
    }
}
