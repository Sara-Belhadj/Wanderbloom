using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;


public class CiblageTests
{
    [Test]
    public void ListeVide_RetourneMoinsUn()
    {
        Assert.AreEqual(-1, Ciblage.IndexPlusProche(Vector2.zero, new List<Vector2>()));

    }
    [Test]
    public void UneSeulePosition_RetourneZero()
    {
        var p = new List<Vector2> { new Vector2(10, 10) };
        Assert.AreEqual(0, Ciblage.IndexPlusProche(Vector2.zero, p));
    }
    [Test]
    public void PlusieursPositions_RetourneLaPlusProche()
    {
        var p = new List<Vector2> { new Vector2(5, 0), new Vector2(1, 1), new Vector2(-4, 0) };
        Assert.AreEqual(1, Ciblage.IndexPlusProche(Vector2.zero, p));
    }
    [Test]
    public void Egalite_RetourneLaPremiere()
    {
        var p = new List<Vector2> { new Vector2(2, 0), new Vector2(-2, 0) };
        Assert.AreEqual(0, Ciblage.IndexPlusProche(Vector2.zero, p));
    }
    
}
