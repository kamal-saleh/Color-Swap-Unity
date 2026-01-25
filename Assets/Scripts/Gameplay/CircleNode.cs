using UnityEngine;
using DG.Tweening;

public class CircleNode : MonoBehaviour
{
    public Color Color => color;

    [SerializeField] private Color color;
    [SerializeField] private RectTransform baseSlot;

    private RectTransform rect;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    public void MoveToBase(float duration = 0.2f)
    {
        rect.DOAnchorPos(baseSlot.anchoredPosition, duration);
    }

    public void SetBase(RectTransform newBase)
    {
        baseSlot = newBase;
    }

    public RectTransform GetBase()
    {
        return baseSlot;
    }
}
