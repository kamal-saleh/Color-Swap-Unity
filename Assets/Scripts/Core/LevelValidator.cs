using System.Collections.Generic;
using UnityEngine;

public class LevelValidator : MonoBehaviour
{
    [SerializeField] private List<Connection> connections;

    public bool IsSolved()
    {
        foreach (var c in connections)
        {
            if (!c.IsValid())
                return false;
        }
        return true;
    }
}
