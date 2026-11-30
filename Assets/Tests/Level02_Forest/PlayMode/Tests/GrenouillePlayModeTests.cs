using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class GrenouillePlayModeTests
{
    [UnityTest]
    public IEnumerator Grenouille_MangeLeChampignonLePlusProche()
    {
        Time.timeScale = 1f;
        var proche = new GameObject("Proche").AddComponent<Champignon>();
        proche.transform.position = new Vector2(1.5f, 0f);
        var loin = new GameObject("Loin").AddComponent<Champignon>();
        loin.transform.position = new Vector2(-20f, 0f);

        var grenouille = new GameObject("Grenouille").AddComponent<Grenouille>();
        grenouille.transform.position = Vector2.zero;

        float limite = 5f;
        while (proche != null && limite > 0f)
        {
            limite -= Time.deltaTime;
            yield return null;
        }

        Assert.IsTrue(proche == null, "Le champignon proche n'a pas été mangé");
        Assert.IsTrue(loin != null, "Le champignon éloigné n'aurait pas dû être mangé");

        Object.Destroy(grenouille.gameObject);
        if (loin != null) Object.Destroy(loin.gameObject);
    }
  

}
