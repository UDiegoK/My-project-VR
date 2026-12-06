using UnityEngine;

/// <summary>
/// Botones del menu principal (Jugar, Creditos, Salir).
/// Colocar en el Canvas del menu: cada vez que el menu se muestra,
/// vuelve al panel principal.
/// El menu vive en la misma escena que el juego; Jugar solo cambia el estado
/// del GameManager, no carga ninguna escena.
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [Header("Paneles")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject creditsPanel;

    private void OnEnable()
    {
        ShowMain();
    }

    public void Play()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("No hay GameManager en la escena.", this);
            return;
        }

        GameManager.Instance.StartGame();
    }

    public void ShowCredits()
    {
        if (mainPanel != null) mainPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(true);
    }

    public void ShowMain()
    {
        if (creditsPanel != null) creditsPanel.SetActive(false);
        if (mainPanel != null) mainPanel.SetActive(true);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
