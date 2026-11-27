using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class MenuNiveau : MonoBehaviour
{
    [SerializeField] private GameObject panneauRegles;
    [SerializeField] private GameObject panneauPause;

    public bool EnPause { get; private set; }
   
    void Start()
    {
        panneauRegles.SetActive(true);
        panneauPause.SetActive(false);
        Time.timeScale = 0f;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!panneauRegles.activeSelf && ToucheEchap()) BasculerPause();
        
    }

    public void Jouer()
    {
        panneauRegles.SetActive(false);
        Time.timeScale = 1f;
    }

    public void BasculerPause()
    {
        EnPause = !EnPause;
        panneauPause.SetActive(EnPause);
        Time.timeScale = EnPause ? 0f : 1f;
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    private static bool ToucheEchap()
    {
#if ENABLE_INPUT_SYSTEM
return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }
}
