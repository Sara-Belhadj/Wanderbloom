
using NUnit.Framework;
using UnityEngine;

public class DiamondRulesTests
{
    private GameObject gameObject;
    private DiamondCounter counter;

    [SetUp]
    public void SetUp()
    {
        // Arrange
        gameObject = new GameObject("DiamondCounterTest");
        counter = gameObject.AddComponent<DiamondCounter>();

        counter.diamondsCollected = 0;
        counter.diamondsRequired = 10;
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(gameObject);
    }

    [Test]
    public void CompteurCommenceAZero()
    {
        // Assert
        Assert.AreEqual(0, counter.diamondsCollected);
    }

    [Test]
    public void AjouterDiamantAugmenteCompteur()
    {
        // Act
        counter.AddDiamond();

        // Assert
        Assert.AreEqual(1, counter.diamondsCollected);
    }

    [Test]
    public void ObjectifNonAtteintAvecNeufDiamants()
    {
        // Arrange
        counter.diamondsCollected = 9;

        // Act
        bool resultat = counter.HasEnoughDiamonds();

        // Assert
        Assert.IsFalse(resultat);
    }

    [Test]
    public void ObjectifAtteintAvecDixDiamants()
    {
        // Arrange
        counter.diamondsCollected = 10;

        // Act
        bool resultat = counter.HasEnoughDiamonds();

        // Assert
        Assert.IsTrue(resultat);
    }

    [Test]
    public void ObjectifResteAtteintAvecOnzeDiamants()
    {
        // Arrange
        counter.diamondsCollected = 11;

        // Act
        bool resultat = counter.HasEnoughDiamonds();

        // Assert
        Assert.IsTrue(resultat);
    }
}
