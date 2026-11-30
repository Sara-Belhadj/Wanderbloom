
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Button))]
public class RestartButton : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(Restart);
    }

    private void Restart()
    {
        Debug.Log("Retour au niveau 1");

        Time.timeScale = 1f;
        SceneManager.LoadScene("Level01_Village");
    }
}
