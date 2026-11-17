using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>Greybox-only horizontal movement so the placeholder can be walked along the floor.</summary>
public class PlayerMover : MonoBehaviour
{
    public float speed = 4f;
    public float minX = -8.2f;
    public float maxX = 8.2f;

    void Update()
    {
        float axis = ReadAxis();
        if (Mathf.Approximately(axis, 0f)) return;

        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x + axis * speed * Time.deltaTime, minX, maxX);
        transform.position = p;
    }

    float ReadAxis()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null)
        {
            float v = 0f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) v -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) v += 1f;
            return v;
        }
#endif
        float legacy = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) legacy -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) legacy += 1f;
        return legacy;
    }
}
