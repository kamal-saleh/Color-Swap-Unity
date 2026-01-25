using System.Collections.Generic;
using UnityEngine;

public class SwapController : MonoBehaviour
{
    [SerializeField] private List<Connection> connections;

    public bool TrySwap(CircleNode dragged, CircleNode target)
    {
        if (!AreConnected(dragged, target))
            return false;

        SwapBases(dragged, target);
        UpdateConnections(dragged, target);

        return true;
    }

    private bool AreConnected(CircleNode a, CircleNode b)
    {
        foreach (var c in connections)
        {
            if ((c.A == a && c.B == b) || (c.A == b && c.B == a))
                return true;
        }
        return false;
    }

    private void SwapBases(CircleNode a, CircleNode b)
    {
        var baseA = a.GetBase();
        var baseB = b.GetBase();

        a.SetBase(baseB);
        b.SetBase(baseA);

        a.MoveToBase();
        b.MoveToBase();
    }

    private void UpdateConnections(CircleNode a, CircleNode b)
    {
        foreach (var c in connections)
        {
            if (c.A == a)
                c.A = b;
            else if (c.A == b)
                c.A = a;

            if (c.B == a)
                c.B = b;
            else if (c.B == b)
                c.B = a;
        }
    }
}
