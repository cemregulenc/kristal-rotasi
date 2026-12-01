using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LaserBeam : MonoBehaviour
{
    [Header("Lazer Ayarlari")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private float maxDistance = 30f;
    [SerializeField] private int maxReflections = 15;
    [SerializeField] private LayerMask hitLayers;
    [SerializeField] private LayerMask mirrorLayer;
    [SerializeField] private LaserColor initialColor = LaserColor.Red;

    private LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    private void Update()
    {
        if (firePoint == null) return;
        CastReflectedBeam();
    }

    private void CastReflectedBeam()
    {
        List<Vector3> points = new List<Vector3>();
        List<Color> segmentColors = new List<Color>();

        Vector2 currentOrigin = firePoint.position;
        Vector2 currentDirection = firePoint.right;
        LaserColor currentColor = initialColor;

        points.Add(currentOrigin);

        for (int i = 0; i < maxReflections; i++)
        {
            RaycastHit2D hit = Physics2D.Raycast(currentOrigin, currentDirection, maxDistance, hitLayers);
            Color activeUnityColor = ToUnityColor(currentColor);

            if (hit.collider != null)
            {
                points.Add(hit.point);
                segmentColors.Add(activeUnityColor);

                // 1. Kristal veya Renk Filtresi gibi etkilesimli bir nesneyse
                ILaserInteractable interactable = hit.collider.GetComponent<ILaserInteractable>();
                if (interactable != null)
                {
                    interactable.OnLaserHit(currentColor, out bool passThrough, out LaserColor outgoingColor);
                    if (passThrough)
                    {
                        currentColor = outgoingColor;
                        currentOrigin = hit.point + currentDirection * 0.02f;
                        continue;
                    }
                    break;
                }

                // 2. Ayna katmanindaysa yansit
                if (((1 << hit.collider.gameObject.layer) & mirrorLayer) != 0)
                {
                    currentDirection = Vector2.Reflect(currentDirection, hit.normal);
                    currentOrigin = hit.point + currentDirection * 0.02f;
                }
                else
                {
                    // 3. Duvar veya engelse dur
                    break;
                }
            }
            else
            {
                points.Add(currentOrigin + currentDirection * maxDistance);
                segmentColors.Add(activeUnityColor);
                break;
            }
        }

        lineRenderer.positionCount = points.Count;
        lineRenderer.SetPositions(points.ToArray());
        ApplySegmentColors(points, segmentColors);
    }

    private void ApplySegmentColors(List<Vector3> points, List<Color> segmentColors)
    {
        if (segmentColors.Count == 0) return;

        float totalLength = 0f;
        for (int i = 0; i < points.Count - 1; i++)
        {
            totalLength += Vector3.Distance(points[i], points[i + 1]);
        }

        if (totalLength <= 0.0001f)
        {
            lineRenderer.startColor = segmentColors[0];
            lineRenderer.endColor = segmentColors[0];
            return;
        }

        Gradient gradient = new Gradient();
        List<GradientColorKey> colorKeys = new List<GradientColorKey>
        {
            new GradientColorKey(segmentColors[0], 0f)
        };

        float accumulated = 0f;
        for (int i = 0; i < segmentColors.Count; i++)
        {
            if (i > 0 && segmentColors[i] != segmentColors[i - 1] && colorKeys.Count <= 6)
            {
                float t = Mathf.Clamp(accumulated / totalLength, 0.002f, 0.998f);
                colorKeys.Add(new GradientColorKey(segmentColors[i - 1], t - 0.001f));
                colorKeys.Add(new GradientColorKey(segmentColors[i], t));
            }
            accumulated += Vector3.Distance(points[i], points[i + 1]);
        }

        colorKeys.Add(new GradientColorKey(segmentColors[segmentColors.Count - 1], 1f));

        gradient.SetKeys(
            colorKeys.ToArray(),
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) }
        );

        lineRenderer.colorGradient = gradient;
    }

    public static Color ToUnityColor(LaserColor color)
    {
        switch (color)
        {
            case LaserColor.Red: return Color.red;
            case LaserColor.Green: return Color.green;
            case LaserColor.Blue: return Color.blue;
            case LaserColor.Yellow: return Color.yellow;
            default: return Color.white;
        }
    }
}