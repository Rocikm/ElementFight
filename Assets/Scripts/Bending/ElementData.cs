using UnityEngine;

[CreateAssetMenu(menuName = "Bending/Element")]
public class ElementData : ScriptableObject
{
    public ElementType elementType;
    public float baseDamage = 10f;
    public float staminaCost = 10f;
    public float speed = 5;
    public MovementType movementType;
    public bool alignForwardDirection;
    public bool requiresPreparation;
    public float preparationTime;
    public float cleanupTime;
    public Vector3 spawnOffset;
    public Vector3 prepareOffset;
    public float expirationTimePrep = 5f;
    public float expirationTimeLaunch = 5f;
    public Vector3 initialDirection = Vector3.forward;
    public ElementAudioData audioData;
}

public enum ElementType
{
    Air,
    Water,
    Earth,
    Fire
}

public enum MovementType
{
    Straight,
    Curved
}
