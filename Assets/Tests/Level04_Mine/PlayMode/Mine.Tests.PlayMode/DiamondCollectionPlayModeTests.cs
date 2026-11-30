
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class DiamondCollectionPlayModeTests


{

    private GameObject joueurTest;
    private GameObject diamantTest;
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


    [UnityTest]
    public IEnumerator CompteurEtDiamantsPresentsDansLaMine()
    {
        // Arrange
        const string scenePath = "Assets/Scenes/Level04_Mine.unity";

        // Act : charger la scène
        AsyncOperation chargement =
            SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Single);

        while (!chargement.isDone)
        {
            yield return null;
        }

        // Attendre une frame pour initialiser les objets
        yield return null;

        // Assert : vérifier le compteur de diamants
        DiamondCounter compteur =
            Object.FindFirstObjectByType<DiamondCounter>();

        Assert.IsNotNull(
            compteur,
            "Le compteur de diamants est absent de la mine."
        );

        // Vérifier qu'il existe au moins un diamant à collecter
        DiamondCollectible[] diamants =
            Object.FindObjectsByType<DiamondCollectible>(
                FindObjectsSortMode.None
            );

        Assert.IsTrue(
            diamants.Length > 0,
            "Aucun diamant à collecter dans la mine."
        );
    }



    [UnityTest]
    public IEnumerator CollecterDiamantAugmenteCompteur()
    {
        // Arrange : charger la scène de la mine
        const string scenePath = "Assets/Scenes/Level04_Mine.unity";

        AsyncOperation chargement =
            SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Single);

        while (!chargement.isDone)
        {
            yield return null;
        }

        DiamondCounter compteur =
            Object.FindFirstObjectByType<DiamondCounter>();

        Assert.IsNotNull(compteur, "Compteur introuvable.");

        int compteurInitial = compteur.diamondsCollected;

        // Créer un joueur temporaire pour tester la collision
        Vector3 positionTest = new Vector3(1000f, 1000f, 0f);

        joueurTest = new GameObject("JoueurTest");
        GameObject joueur = joueurTest;
        joueur.tag = "Player";
        joueur.transform.position = positionTest;

        Rigidbody2D rb = joueur.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        joueur.AddComponent<CircleCollider2D>();

        // Créer un diamant temporaire
        diamantTest = new GameObject("DiamantTest");
        GameObject diamant = diamantTest;
        diamant.transform.position = positionTest;

        CircleCollider2D collider =
            diamant.AddComponent<CircleCollider2D>();

        collider.isTrigger = true;

        diamant.AddComponent<DiamondCollectible>();

        // Act : attendre que le diamant soit collecté
        // avec un délai maximal de 2 secondes
        float tempsEcoule = 0f;
        float delaiMaximum = 2f;

        while (compteur.diamondsCollected == compteurInitial &&
               tempsEcoule < delaiMaximum)
        {
            yield return new WaitForFixedUpdate();
            tempsEcoule += Time.fixedDeltaTime;
        }

        // Laisser Unity terminer la destruction du diamant
        yield return null;


        // Assert : vérifier la collecte
        Assert.AreEqual(
            compteurInitial + 1,
            compteur.diamondsCollected,
            "Le compteur doit augmenter de 1."
        );

        Assert.IsTrue(
            diamant == null,
            "Le diamant doit disparaître après sa collecte."
        );


        // Vérifier que le compteur reste stable après la collecte
        for (int i = 0; i < 5; i++)
        {
            yield return new WaitForFixedUpdate();
        }

        Assert.AreEqual(
            compteurInitial + 1,
            compteur.diamondsCollected,
            "Un seul diamant ne doit pas augmenter plusieurs fois le compteur."
        );
    }


    [UnityTearDown]
    public IEnumerator NettoyerObjetsTemporaires()
    {
        // Supprimer le joueur créé pour le test
        if (joueurTest != null)
        {
            Object.Destroy(joueurTest);
        }

        // Supprimer le diamant s'il existe encore
        if (diamantTest != null)
        {
            Object.Destroy(diamantTest);
        }

        // Attendre que Unity termine les destructions
        yield return null;

        joueurTest = null;
        diamantTest = null;
    }


}

