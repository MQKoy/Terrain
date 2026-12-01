using UnityEngine;

[System.Serializable]
public class MovementSettings
{
    public string name = "Normal";

    [Min(0.01f)] public float maxSpeed = 8f;
    [Min(0.01f)] public float timeToReachMax = 0.3f;
    [Min(0.01f)] public float timeToStop = 0.1f;
    [Min(0.01f)] public float turnSpeed = 0.5f;
    [Min(0.01f)] public float turnSpeedScalar = 2f;

    [Min(0f)] public float jumpSpeed = 12f;
    public float windSpeed = 0f;

    public float Acceleration => maxSpeed / timeToReachMax;
    public float Deceleration => maxSpeed / timeToStop;
    public float TurnRate => (maxSpeed * turnSpeedScalar) / turnSpeed;

    public static MovementSettings Sticky() => new MovementSettings
    {
        name = "Sticky", maxSpeed = 3f, timeToReachMax = 0.8f, timeToStop = 0.05f,
        turnSpeed = 0.6f, turnSpeedScalar = 1f, jumpSpeed = 7f, windSpeed = 0f
    };

    public static MovementSettings Icy() => new MovementSettings
    {
        name = "Icy", maxSpeed = 11f, timeToReachMax = 1.8f, timeToStop = 2.5f,
        turnSpeed = 2.5f, turnSpeedScalar = 1f, jumpSpeed = 12f, windSpeed = 0f
    };

    public static MovementSettings Windy() => new MovementSettings
    {
        name = "Windy", maxSpeed = 8f, timeToReachMax = 0.3f, timeToStop = 0.1f,
        turnSpeed = 0.5f, turnSpeedScalar = 2f, jumpSpeed = 12f, windSpeed = -4f
    };
}
