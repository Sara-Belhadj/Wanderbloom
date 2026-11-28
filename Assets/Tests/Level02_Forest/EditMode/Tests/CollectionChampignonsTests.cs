using System;
using NUnit.Framework;
using UnityEngine;

public class CollectionChampignonsTests
{
    [Test]
    public void Depart_ZeroCueilli()
    {
        var c = new CollecteChampignons(5);
        Assert.AreEqual(0, c.Cueillis);
        Assert.IsFalse(c.NiveauReussi);
    }
    [Test]

    public void Cueillir_AjouterUn()
    {
        var c = new CollecteChampignons(5);
        Assert.IsTrue(c.Cueillir());
        Assert.AreEqual(1, c.Cueillis);
    }
    [Test]
    public void CinqCueillette_NiveauReussi()
    {
        var c = new CollecteChampignons(5);
        for (int i = 0; i < 5; i++) c.Cueillir();
        Assert.IsTrue(c.NiveauReussi);

    }
    [Test]

    public void SixiemeCueillette_Refusee()
    {
        var c = new CollecteChampignons(5);
        for (int i = 0; i < 5; i++) c.Cueillir();
        Assert.IsFalse(c.Cueillir());
        Assert.AreEqual(5, c.Cueillis);
    }
    [Test]
    public void ObjectifZero_Refuse()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new CollecteChampignons(0));
    }
    [Test]
    public void Changement_EnvoieLeNouveauCompte()
    {
        var c = new CollecteChampignons(5);
        int recu = -1;
        c.Changement += n => recu = n;
        c.Cueillir();
        Assert.AreEqual(1, recu);
    }
}
