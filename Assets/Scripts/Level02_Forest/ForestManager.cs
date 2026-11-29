using UnityEngine;

public class ForestManager : MonoBehaviour
{
    
    [SerializeField] private int objectif = 5;
    public CollecteChampignons Collecte {  get; private set; }

    private void Awake()
    {
        Collecte = new CollecteChampignons(objectif);
    }

}
