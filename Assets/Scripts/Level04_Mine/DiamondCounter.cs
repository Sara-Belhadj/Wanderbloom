
using UnityEngine;
using TMPro;

public class DiamondCounter : MonoBehaviour
{
    public int diamondsCollected = 0;
    public int diamondsRequired = 10;
    public TextMeshProUGUI diamondText;

    // Actualiser l'affichage à chaque activation du compteur
    private void OnEnable()
    {
        UpdateDisplay();
    }

    public void AddDiamond()
    {
        diamondsCollected++;
        UpdateDisplay();

        Debug.Log("Diamants : " + diamondsCollected + "/" + diamondsRequired);
    }

    public bool HasEnoughDiamonds()
    {
        return DiamondRules.HasReachedGoal(
            diamondsCollected,
            diamondsRequired
        );
    }

    // Construire le texte de progression
    private string GetProgressText()
    {
        return $"{diamondsCollected}/{diamondsRequired}";
    }

    // Mettre à jour l'affichage du compteur
    private void UpdateDisplay()
    {
        if (diamondText == null)
        {
            return;
        }

        diamondText.text = GetProgressText();
    }
}
