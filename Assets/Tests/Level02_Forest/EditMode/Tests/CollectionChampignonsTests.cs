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
        for (int i = 0; i < 4; i++) 
        Assert.IsTrue(c.Cueillir(), $"La cueillette {i+1} devrait être acceptée");
        Assert.IsFalse(c.NiveauReussi, "Le niveau ne doit pas être réussi à 4 champignons");
        Assert.IsTrue(c.Cueillir(), "La 5 e cueillette devrait être acceptée");
        Assert.AreEqual(5, c.Cueillis);
        Assert.IsTrue(c.NiveauReussi, "Le niveau doit être réussi à 5 champignons");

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
