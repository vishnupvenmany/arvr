using UnityEngine;
using UnityEngine.XR;

public class TigerHaptics : MonoBehaviour
{
    [Header("Heartbeat Settings")]
    public float minBPM = 70f;
    public float maxBPM = 140f;
    public float pulseIntensity = 0.5f;
    public float pulseDuration = 0.1f;

    private float nextPulseTime;
    private float currentBPM;

    void Start()
    {
        currentBPM = minBPM;
    }

    void Update()
    {
        // Scale BPM based on closeness to nearest prey (simulated)
        float distToPrey = GetDistanceToNearestPrey();
        currentBPM = Mathf.Lerp(maxBPM, minBPM, distToPrey / 50f);

        if (Time.time >= nextPulseTime)
        {
            TriggerHapticPulse();
            float pulseInterval = 60f / currentBPM;
            nextPulseTime = Time.time + pulseInterval;
        }
    }

    void TriggerHapticPulse()
    {
        InputDevice device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        HapticCapabilities capabilities;
        if (device.TryGetHapticCapabilities(out capabilities))
        {
            if (capabilities.supportsImpulse)
            {
                device.SendHapticImpulse(0, pulseIntensity, pulseDuration);
            }
        }
        
        // Pulse left hand slightly delayed for more realism
        InputDevice leftDevice = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        leftDevice.SendHapticImpulse(0, pulseIntensity * 0.8f, pulseDuration);
    }

    float GetDistanceToNearestPrey()
    {
        GameObject[] prey = GameObject.FindGameObjectsWithTag("Prey");
        float minDist = float.MaxValue;
        foreach (var p in prey)
        {
            float d = Vector3.Distance(transform.position, p.transform.position);
            if (d < minDist) minDist = d;
        }
        return Mathf.Clamp(minDist, 0f, 50f);
    }
}
