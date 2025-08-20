using UnityEngine;

public class ParallaxController : MonoBehaviour
{
    public Transform cameraTransform;
    public Vector2 parallaxMultiplier;

    private Vector3 lastCameraPosition;

    void Start()
    {
        lastCameraPosition = cameraTransform.position;
    }

    void Update()
    {
        Vector3 deltaMovement = cameraTransform.position - lastCameraPosition;
        transform.position += new Vector3(deltaMovement.x * parallaxMultiplier.x, deltaMovement.y * parallaxMultiplier.y, 0);
        lastCameraPosition = cameraTransform.position;
    }
}
