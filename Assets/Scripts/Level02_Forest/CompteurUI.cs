using TMPro;
using UnityEngine;


public class CompteurUI : MonoBehaviour
{
    [SerializeField] private TMP_Text texte;
    private ForestManager manager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = FindFirstObjectByType<ForestManager>();
        
        if( manager != null && manager.Collecte != null)
        {
            manager.Collecte.Changement += MettreAJour;
            MettreAJour(manager.Collecte.Cueillis);
        }
        
        
    }

    private void OnDestroy()
    {
        if (manager != null && manager.Collecte !=null)
            manager.Collecte.Changement -= MettreAJour;
    }

    private void MettreAJour(int cueillis)
    {
        texte.text = $"{cueillis} / {manager.Collecte.Objectif}";
        
    }
}
