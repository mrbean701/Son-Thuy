using UnityEngine;

/// <summary>Scale a backdrop sprite so it always covers the orthographic camera view.</summary>
[ExecuteAlways]
public class BackdropFit : MonoBehaviour
{
    SpriteRenderer sr;

    void OnEnable() => Fit();

    void Update()
    {
        if (Application.isPlaying) Fit();
    }

    void Fit()
    {
        var cam = Camera.main;
        if (cam == null || !cam.orthographic) return;
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        if (sr == null || sr.sprite == null) return;

        float viewH = cam.orthographicSize * 2f;
        float viewW = viewH * cam.aspect;
        Vector2 size = sr.sprite.bounds.size;
        if (size.x <= 0f || size.y <= 0f) return;

        float k = Mathf.Max(viewW / size.x, viewH / size.y);
        transform.localScale = new Vector3(k, k, 1f);
    }
}
