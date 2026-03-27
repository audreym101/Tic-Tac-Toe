using UnityEngine;

public class ButtonHover : MonoBehaviour
{
    Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    public void OnHoverEnter()
    {
        transform.localScale = originalScale * 1.05f;
    }

    public void OnHoverExit()
    {
        transform.localScale = originalScale;
    }
}