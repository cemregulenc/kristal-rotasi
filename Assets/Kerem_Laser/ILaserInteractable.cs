using UnityEngine;

public enum LaserColor
{
    White,
    Red,
    Green,
    Blue,
    Yellow
}

public interface ILaserInteractable
{
    void OnLaserHit(LaserColor incomingColor, out bool passThrough, out LaserColor outgoingColor);
}