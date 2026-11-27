using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class Champignon : MonoBehaviour
{
    [SerializeField] private AudioClip sonCueillette;
    private bool joueuseDansLaZone;
    private ForestManager manager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = FindFirstObjectByType<ForestManager>();
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) joueuseDansLaZone = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) joueuseDansLaZone = false;
    }

  
    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (joueuseDansLaZone && ToucheEPressee()) Cueillir();
        
    }

    private void Cueillir()
    {
        if (manager != null && manager.Collecte != null && manager.Collecte.Cueillir())
        {
            if (sonCueillette != null)
                AudioSource.PlayClipAtPoint(sonCueillette, transform.position);
            Destroy(gameObject);
        }
    }

    private static bool ToucheEPressee()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }
}
