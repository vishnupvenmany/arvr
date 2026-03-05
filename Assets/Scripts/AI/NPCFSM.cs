using UnityEngine;

public class NPCFSM : MonoBehaviour
{
    public enum State { Grazing, Alert, Fleeing, Resting }
    public State currentState = State.Grazing;

    [Header("Detection Settings")]
    public float detectionRadius = 20f;
    public LayerMask tigerLayer;
    public Transform tigerTransform;

    [Header("Movement")]
    public float fleeSpeed = 6f;
    public float grazeSpeed = 1f;

    private float stateTimer = 0f;

    void Update()
    {
        float currentDetectionRadius = detectionRadius;

        // Apply Stealth mechanics if tiger is in tall grass
        // Assuming Tiger has a script or tag to check its environment
        if (IsTigerHidden())
        {
            currentDetectionRadius *= 0.4f; // 60% reduction
        }

        float distToTiger = Vector3.Distance(transform.position, tigerTransform.position);

        switch (currentState)
        {
            case State.Grazing:
                if (distToTiger < currentDetectionRadius) ChangeState(State.Alert);
                break;

            case State.Alert:
                if (distToTiger < currentDetectionRadius * 0.5f) ChangeState(State.Fleeing);
                if (distToTiger > currentDetectionRadius * 1.5f) ChangeState(State.Grazing);
                break;

            case State.Fleeing:
                Flee(tigerTransform.position);
                if (distToTiger > currentDetectionRadius * 2.0f) ChangeState(State.Grazing);
                break;

            case State.Resting:
                if (distToTiger < currentDetectionRadius) ChangeState(State.Alert);
                break;
        }
    }

    void ChangeState(State newState)
    {
        currentState = newState;
        stateTimer = 0f;
        Debug.Log($"{gameObject.name} state changed to: {newState}");
    }

    void Flee(Vector3 dangerSource)
    {
        Vector3 dir = (transform.position - dangerSource).normalized;
        transform.position += dir * fleeSpeed * Time.deltaTime;
        transform.rotation = Quaternion.LookRotation(dir);
    }

    bool IsTigerHidden()
    {
        // Logic to check if tiger is in "Tall Grass" layer
        // This would typically involve a Raycast or a check against the Tiger's current biome status
        return false; // Placeholder
    }
}
