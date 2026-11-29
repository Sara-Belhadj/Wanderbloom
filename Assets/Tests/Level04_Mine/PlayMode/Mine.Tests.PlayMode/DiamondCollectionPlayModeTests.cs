
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class DiamondCollectionPlayModeTests
{
    [UnityTest]
    public IEnumerator SceneMineSeChargeCorrectement()
    {
        // Arrange
        const string scenePath = "Assets/Scenes/Level04_Mine.unity";

        // Act
        AsyncOperation chargement =
            SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Single);

        while (!chargement.isDone)
        {
            yield return null;
        }

        // Assert
        Scene scene = SceneManager.GetActiveScene();

        Assert.IsTrue(scene.isLoaded, "La scène de la mine ne s'est pas chargée.");
        Assert.AreEqual("Level04_Mine", scene.name);

        // Vérifier que le joueur existe après le chargement
        GameObject player = GameObject.Find("Player");

        Assert.IsNotNull(
            player,
            "Le joueur est introuvable dans la scène de la mine."
        );
    }


}
