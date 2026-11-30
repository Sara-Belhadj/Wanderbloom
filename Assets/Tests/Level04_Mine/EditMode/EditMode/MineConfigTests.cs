
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System;

public class MineConfigTests
{
    [Test]
    public void TestConfigurationSceneMine()
    {
        // Arrange
        const string scenePath = "Assets/Scenes/Level04_Mine.unity";

        // Act
        SceneAsset sceneAsset =
            AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);

        // Assert : la scène existe
        Assert.IsNotNull(sceneAsset, "La scène de la mine est introuvable.");

        var scene = EditorSceneManager.OpenScene(scenePath);
        Assert.IsTrue(scene.isLoaded, "La scène ne se charge pas.");

        var objects = scene.GetRootGameObjects();

        // Vérifier le joueur
        GameObject player =
            Array.Find(objects, obj => obj.name == "Player");

        Assert.IsNotNull(player, "Le joueur est absent.");

        // Vérifier les objets à collecter
        GameObject collectibles =
            Array.Find(objects, obj => obj.name == "Collectibles");

        Assert.IsNotNull(collectibles, "Les collectibles sont absents.");

        // Vérifier les gestionnaires du jeu
        GameObject managers =
            Array.Find(objects, obj => obj.name == "GameManagers");

        Assert.IsNotNull(managers, "Les gestionnaires sont absents.");


        // Vérifier que le gestionnaire contient
        // le composant responsable des diamants
        DiamondCounter compteur =
            managers.GetComponentInChildren<DiamondCounter>(true);

        Assert.IsNotNull(
            compteur,
            "Le composant DiamondCounter est absent des gestionnaires."
        );

        // Vérifier que l'objectif est configuré à 15 diamants
        Assert.AreEqual(
            15,
            compteur.diamondsRequired,
            "L'objectif de collecte doit être de 15 diamants."
        );


        // Vérifier que le compteur est relié au texte UI
        Assert.IsNotNull(
            compteur.diamondText,
            "Le texte UI du compteur de diamants n'est pas assigné."
        );


    }


}
