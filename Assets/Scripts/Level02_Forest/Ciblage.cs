using System.Collections.Generic;
using UnityEngine;

public class Ciblage
{
    public static int IndexPlusProche(Vector2 origine, IReadOnlyList<Vector2> positions)
    {
        int meilleur = -1;
        float meilleuereDistance = float.MaxValue;

        for (int i = 0; i < positions.Count; i++)
        {
            float distance = (positions[i] - origine).sqrMagnitude;
            if (distance < meilleuereDistance)
            {
                meilleuereDistance = distance;
                meilleur = i;
            }

        }
        return meilleur;

    }

}