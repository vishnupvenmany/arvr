using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class TigerSense : MonoBehaviour
{
    public PostProcessVolume volume;
    private ColorGrading colorGrading;
    
    [Header("Settings")]
    public float transitionSpeed = 5f;
    public LayerMask preyLayer;
    public Material thermalGlowMaterial;
    
    private bool isSenseActive = false;
    private float targetSaturation = 0f;

    void Start()
    {
        volume.profile.TryGetSettings(out colorGrading);
    }

    void Update()
    {
        // Check for trigger hold (assuming OVR or typical XR input)
        // isSenseActive = OVRInput.Get(OVRInput.Button.PrimaryIndexTrigger);
        
        // Simulating with keyboard for testing
        if (Input.GetKeyDown(KeyCode.T)) isSenseActive = !isSenseActive;

        targetSaturation = isSenseActive ? -100f : 0f;
        
        if (colorGrading != null)
        {
            colorGrading.saturation.value = Mathf.Lerp(colorGrading.saturation.value, targetSaturation, Time.deltaTime * transitionSpeed);
        }

        UpdatePreyHighlights(isSenseActive);
    }

    void UpdatePreyHighlights(bool active)
    {
        // In a real implementation, we'd swap shaders or enable a global thermal effect
        GameObject[] prey = GameObject.FindGameObjectsWithTag("Prey");
        foreach (var p in prey)
        {
            // Simple approach: Toggle a child object with a glow mesh or swap material
            Renderer r = p.GetComponent<Renderer>();
            if (r != null)
            {
                r.material.SetColor("_EmissionColor", active ? Color.red * 2.0f : Color.black);
                if (active) r.material.EnableKeyword("_EMISSION");
                else r.material.DisableKeyword("_EMISSION");
            }
        }
    }
}
