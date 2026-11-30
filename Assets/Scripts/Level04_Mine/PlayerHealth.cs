
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vie du joueur")]
    public int maxHealth = 3;

    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;

    [Header("Dégâts")]
    public float damageEffectDuration = 0.3f;
    public float invincibilityDuration = 1.5f;
    private float nextDamageTime;

    public AudioClip damageSound;

    [Range(0f, 1f)]
    public float damageSoundVolume = 0.5f;

    [Header("Game Over")]
    public GameObject gameOverPanel;
    public AudioClip gameOverSound;
    public AudioSource backgroundMusic;

    [Range(0f, 1f)]
    public float gameOverSoundVolume = 0.7f;

    private int currentHealth;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Coroutine damageEffect;
    private AudioSource gameOverAudioSource;
    private bool isGameOver = false;

    void Start()
    {
        Time.timeScale = 1f;

        currentHealth = maxHealth;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

        gameOverAudioSource = gameObject.AddComponent<AudioSource>();
        gameOverAudioSource.playOnAwake = false;
        gameOverAudioSource.spatialBlend = 0f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateHearts();
    }

    public void TakeDamage(int damage)
    {
        if (isGameOver || currentHealth <= 0 ||
            Time.time < nextDamageTime)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        nextDamageTime = Time.time + invincibilityDuration;

        UpdateHearts();

        if (damageSound != null)
        {
            AudioSource.PlayClipAtPoint(
                damageSound,
                transform.position,
                damageSoundVolume
            );
        }

        if (currentHealth == 0)
        {
            GameOver();
            return;
        }

        if (spriteRenderer != null)
        {
            if (damageEffect != null)
                StopCoroutine(damageEffect);

            damageEffect = StartCoroutine(DamageEffect());
        }

        Debug.Log("Vie restante : " + currentHealth);
    }

    private void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        if (backgroundMusic != null)
        {
            backgroundMusic.Stop();
        }

        Debug.Log("Game Over !");

        if (damageEffect != null)
        {
            StopCoroutine(damageEffect);
            damageEffect = null;
        }

        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (gameOverSound != null)
        {
            gameOverAudioSource.PlayOneShot(
                gameOverSound,
                gameOverSoundVolume
            );
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Debug.Log("RESTART : bouton cliqué !");

        Time.timeScale = 1f;
        SceneManager.LoadScene("Level01_Village");
    }

    IEnumerator DamageEffect()
    {
        spriteRenderer.color =
            new Color(1f, 0.65f, 0.65f);

        yield return new WaitForSeconds(
            damageEffectDuration
        );

        spriteRenderer.color = originalColor;
        damageEffect = null;
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] == null)
                continue;

            if (i < currentHealth)
                hearts[i].sprite = fullHeart;
            else
                hearts[i].sprite = emptyHeart;
        }
    }
}
