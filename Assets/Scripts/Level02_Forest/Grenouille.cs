using System.Collections.Generic;
using UnityEngine;

public class Grenouille : MonoBehaviour
{

    private const float SeuilOrientation = 0.01f;
    private static readonly int ParamEnSaut = Animator.StringToHash("EnSaut");
    [SerializeField] private float vitesse = 2f;
    [SerializeField] private float dureeSaut = 0.4f;
    [SerializeField] private float dureePause = 0.8f;
    [SerializeField] private float distanceManger = 0.4f;

    private Animator animator;
    private Champignon cible;
    private float minuteur;
    private bool enSaut;
    private SpriteRenderer rendu;
    void Awake()
    {
        rendu = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    private void Update()
    {
        minuteur -= Time.deltaTime;

        if (cible == null) ChoisirCible();
        if (cible == null)
        {
            DefinirSaut(false);
            return;
        }

        if (enSaut) Sauter();
        else if (minuteur <= 0f) CommencerSaut();

    }

    private void Sauter()
    {
        Orienter();
        DeplacerVersCible();

        if (EstAssezProche()) MangerCible();
        else if (minuteur <= 0f) CommencerPause();
    }
       
    private void Orienter()
    {
        float dx = cible.transform.position.x - transform.position.x;
        if (rendu != null && Mathf.Abs(dx) < SeuilOrientation) rendu.flipX = dx > 0f;
    }

    private void DeplacerVersCible()
    {
        transform.position = Vector2.MoveTowards(
            transform.position, cible.transform.position, vitesse * Time.deltaTime);
    }

    private bool EstAssezProche()
    {
        return Vector2.Distance(transform.position, cible.transform.position) <= distanceManger;
    }

    private void MangerCible()
    {
        Destroy(cible.gameObject);
        cible = null;
        CommencerPause();
    }

    private void CommencerSaut()
    {
        DefinirSaut(true);
        minuteur = dureeSaut;
    }

    private void CommencerPause()
    {

        DefinirSaut(false);
        minuteur = dureePause;

    }
           
        private void ChoisirCible()
    {
        Champignon[] champignons = FindObjectsByType<Champignon>(FindObjectsSortMode.None);
        if (champignons.Length == 0) return;

        var positions = new List<Vector2>();
        foreach (Champignon c in champignons) positions.Add(c.transform.position);

        int index = Ciblage.IndexPlusProche(transform.position, positions);
        if (index >= 0) cible = champignons[index];
        
    }

    private void DefinirSaut(bool valeur)
    {
        enSaut = valeur;
        if (animator != null) animator.SetBool(ParamEnSaut, valeur);
    }
}
