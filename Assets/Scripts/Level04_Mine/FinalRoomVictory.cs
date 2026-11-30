
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalRoomVictory : MonoBehaviour
{
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private AudioSource backgroundMusic;
    [SerializeField] private AudioClip victorySound;
    [SerializeField] private GameObject victoryBackground;

    private bool hasWon;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasWon || !other.CompareTag("Player"))
            return;

        hasWon = true;

        if (backgroundMusic != null)
            backgroundMusic.Stop();

        if (victoryPanel != null)
            victoryPanel.SetActive(true);



        if (victorySound != null)
            AudioSource.PlayClipAtPoint(
                victorySound,
                other.transform.position
            );

        Time.timeScale = 0f;
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
