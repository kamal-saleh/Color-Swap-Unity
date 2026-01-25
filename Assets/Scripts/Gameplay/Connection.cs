using UnityEngine;

public class Connection : MonoBehaviour
{
    public CircleNode A;
    public CircleNode B;

    public bool IsValid()
    {
        return A.Color != B.Color;
    }
}
