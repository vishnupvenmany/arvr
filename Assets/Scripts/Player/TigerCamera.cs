using UnityEngine;

public class TigerCamera : MonoBehaviour
{
    [Header("Constraint Settings")]
    public float shoulderHeight = 1.06f; // 3.5 feet in meters
    public Transform playerRoot;
    
    [Header("Comfort Settings")]
    public CanvasGroup comfortVignette;
    public float vignetteSpeedThreshold = 2.0f;
    public float maxVignetteAlpha = 0.7f;

    private CharacterController controller;

    void Start()
    {
        controller = playerRoot.GetComponent<CharacterController>();
    }

    void LateUpdate()
    {
        // Lock camera height relative to root
        Vector3 pos = transform.localPosition;
        pos.y = shoulderHeight;
        transform.localPosition = pos;

        // Apply comfort vignette based on movement speed
        if (comfortVignette != null && controller != null)
        {
            float speed = controller.velocity.magnitude;
            float targetAlpha = (speed > vignetteSpeedThreshold) ? 
                Mathf.InverseLerp(vignetteSpeedThreshold, 5.0f, speed) * maxVignetteAlpha : 0f;
            
            comfortVignette.alpha = Mathf.Lerp(comfortVignette.alpha, targetAlpha, Time.deltaTime * 3f);
        }
    }
}
