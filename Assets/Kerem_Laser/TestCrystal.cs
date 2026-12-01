using UnityEngine;

public class TestCrystal : MonoBehaviour, ILaserInteractable
{
    [SerializeField] private LaserColor requiredColor = LaserColor.Red;
    private SpriteRenderer spriteRenderer;
    private bool isActivated;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
            spriteRenderer.color = new Color(0.35f, 0.35f, 0.35f);
    }

    public void OnLaserHit(LaserColor incomingColor, out bool passThrough, out LaserColor outgoingColor)
    {
        passThrough = false;
        outgoingColor = incomingColor;

        if (!isActivated && incomingColor == requiredColor)
        {
            isActivated = true;
            if (spriteRenderer != null)
                spriteRenderer.color = LaserBeam.ToUnityColor(requiredColor);
        }
    }
}