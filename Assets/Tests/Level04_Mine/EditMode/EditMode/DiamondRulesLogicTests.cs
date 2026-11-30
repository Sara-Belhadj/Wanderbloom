
using NUnit.Framework;

public class DiamondRulesLogicTests
{
    [Test]
    public void ObjectifNonAtteintAvec14Diamants()
    {
        // Act
        bool resultat = DiamondRules.HasReachedGoal(14, 15);

        // Assert
        Assert.IsFalse(resultat);
    }

    [Test]
    public void ObjectifAtteintAvec15Diamants()
    {
        // Act
        bool resultat = DiamondRules.HasReachedGoal(15, 15);

        // Assert
        Assert.IsTrue(resultat);
    }

    [Test]
    public void ObjectifDepasseAvec16Diamants()
    {
        // Act
        bool resultat = DiamondRules.HasReachedGoal(16, 15);

        // Assert
        Assert.IsTrue(resultat);
    }
}
