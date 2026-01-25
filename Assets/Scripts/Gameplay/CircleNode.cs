using UnityEngine;
using DG.Tweening;

public class CircleNode : MonoBehaviour
{
    public Color Color => color;

    [SerializeField] private Color color;
    [SerializeField] private RectTransform baseSlot;
    [SerializeField] private float moveDuration = 0.5f;

    private RectTransform rect;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    public void MoveToBase()
    {
        rect.DOAnchorPos(baseSlot.anchoredPosition, moveDuration);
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
