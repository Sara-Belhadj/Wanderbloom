using UnityEngine;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;

public class GrenouilleConfigTests
{
    private const string CheminPrefab = "Assets/Prefabs/Grenouille.prefab";
    private GameObject prefab;

    [SetUp]
    public void Charger()
    {
        prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CheminPrefab);
        Assert.IsNotNull(prefab, "Prefab introuvable : vérifie CheminPrefab");
    }

    [Test]
    public void ScriptGrenouille_PresentAvecVitessePositive()
    {
        var g = prefab.GetComponent<Grenouille>();
        Assert.IsNotNull(g);
        float vitesse = new SerializedObject(g).FindProperty("vitesse").floatValue;
        Assert.Greater(vitesse, 0f);
    }
    [Test]
    public void Animator_ControllerAvecParametreEnSaut()
    {
        var animator = prefab.GetComponent<Animator>();
        Assert.IsNotNull(animator);
        var controller = animator.runtimeAnimatorController as AnimatorController;
        Assert.IsNotNull(controller, "Aucun Animator Controller assigné");

        bool trouve = false;
        foreach (var p in controller.parameters)
            if (p.name == "EnSaut" && p.type == AnimatorControllerParameterType.Bool) trouve = true;
        Assert.IsTrue(trouve, "Paramètre booléen En Saut manquant");
    }
    [Test]
    public void SpriteRenderer_Present()
    {
        Assert.IsNotNull(prefab.GetComponent<SpriteRenderer>());
    }

}
