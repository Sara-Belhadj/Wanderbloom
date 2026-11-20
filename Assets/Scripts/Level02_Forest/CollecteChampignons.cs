using UnityEngine;
using System;
public class CollecteChampignons 
{
    public int Cueillis { get; private set; }
    public int Objectif { get; }
    public bool NiveauReussi => Cueillis >= Objectif;

    public event Action<int> Changement;
   
    public CollecteChampignons(int objectif)
    {
        if (objectif <= 0)
            throw new ArgumentOutOfRangeException(nameof(objectif));
        Objectif = objectif;
    }

    public bool Cueuillir()
    {
        if (NiveauReussi) return false;
        Cueillis++;
        Changement?.Invoke(Cueillis);
        return true;
    }
   
}
