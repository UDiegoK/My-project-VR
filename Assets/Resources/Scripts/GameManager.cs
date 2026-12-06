using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Controla toda la partida en una sola escena, SIN recargarla:
///   Menu -> Playing -> Won / Lost -> (reinicio en el lugar) -> Menu / Playing
/// Incluye temporizador, conteo de objetos, HUD, pantallas finales y
/// los "desactivadores" de objetos de decoracion.
/// Colocar en un GameObject vacio de la escena.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { Menu, Playing, Won, Lost }
    public GameState State { get; private set; } = GameState.Menu;
    public bool IsPlaying => State == GameState.Playing;

    [Header("Reglas")]
    [Tooltip("Cantidad total de objetos interactuables en la escena.")]
    [SerializeField] private int totalObjects = 6;

    [Tooltip("Objetos necesarios para ganar. 'Mas de 5' con 6 objetos = 6.")]
    [SerializeField] private int objectsToWin = 6;

    [Tooltip("Tiempo limite en segundos.")]
    [SerializeField] private float timeLimit = 60f;

    [Header("Menu principal (Canvas)")]
    [Tooltip("Canvas que contiene el menu principal y el panel de creditos.")]
    [SerializeField] private GameObject menuCanvas;

    [Tooltip("Durante el menu, los objetivos no se pueden agarrar ni seleccionar.")]
    [SerializeField] private bool lockObjectivesInMenu = true;

    [Header("Desactivadores de objetos (decoracion, etc.)")]
    [Tooltip("ACTIVOS en el menu. Se DESACTIVAN al pulsar Jugar y se REACTIVAN al volver al menu.")]
    [SerializeField] private GameObject[] disableOnPlay;

    [Tooltip("Para tus propias funciones: se llama al entrar al menu.")]
    public UnityEvent onMenuEntered;

    [Tooltip("Para tus propias funciones: se llama al empezar la partida.")]
    public UnityEvent onGameStarted;

    [Header("HUD en juego")]
    [SerializeField] private GameObject hudCanvas;
    [SerializeField] private TMP_Text interactedText;   // "Interactuados: 2"
    [SerializeField] private TMP_Text remainingText;    // "Restantes: 4"
    [SerializeField] private TMP_Text timerText;        // "00:45"

    [Header("Pantalla de victoria (Canvas independiente)")]
    [SerializeField] private GameObject winCanvas;
    [SerializeField] private TMP_Text winCountText;

    [Header("Pantalla de derrota (Canvas independiente)")]
    [SerializeField] private GameObject loseCanvas;
    [SerializeField] private TMP_Text loseCountText;

    [Header("Posicion de canvas (opcional)")]
    [Tooltip("DESACTIVADO (por defecto): el menu usa la posicion que tiene en la escena.")]
    [SerializeField] private bool placeMenuInFrontOfPlayer = false;

    [Tooltip("DESACTIVADO (por defecto): victoria y derrota usan la posicion que tienen en la escena.")]
    [SerializeField] private bool placeEndScreensInFrontOfPlayer = false;

    [Tooltip("Solo se usa si alguna de las dos opciones anteriores esta activa.")]
    [SerializeField] private float screenDistance = 1.5f;

    private float timeRemaining;
    private int interactedCount;
    private int lastShownSecond = -1;
    private ObjectiveInteractable[] objectives;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;

        objectives = FindObjectsByType<ObjectiveInteractable>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        EnterMenu();
    }

    private void Update()
    {
        if (State != GameState.Playing) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            RefreshTimer();
            Lose();
            return;
        }

        RefreshTimer();
    }

    // ------------------------------------------------------------------
    // Estados
    // ------------------------------------------------------------------

    private void EnterMenu()
    {
        State = GameState.Menu;
        ResetRound();
        ResetObjectives();

        // Reactiva los objetos que se apagan durante la partida.
        SetObjectsActive(disableOnPlay, true);
        SetObjectivesInteractable(!lockObjectivesInMenu);

        if (hudCanvas != null) hudCanvas.SetActive(false);
        if (winCanvas != null) winCanvas.SetActive(false);
        if (loseCanvas != null) loseCanvas.SetActive(false);

        if (menuCanvas != null)
        {
            menuCanvas.SetActive(true);
            if (placeMenuInFrontOfPlayer)
            {
                PlaceInFrontOfPlayer(menuCanvas);
                // El tracking del visor puede tardar unos frames en estabilizarse.
                StartCoroutine(ReplaceMenuAfterDelay(0.3f));
            }
        }

        onMenuEntered.Invoke();
    }

    /// <summary>Boton Jugar del menu.</summary>
    public void StartGame()
    {
        if (State == GameState.Menu) BeginGame();
    }

    private void BeginGame()
    {
        State = GameState.Playing;
        ResetRound();
        ResetObjectives();

        // Apaga los objetos de decoracion configurados.
        SetObjectsActive(disableOnPlay, false);
        SetObjectivesInteractable(true);

        if (menuCanvas != null) menuCanvas.SetActive(false);
        if (winCanvas != null) winCanvas.SetActive(false);
        if (loseCanvas != null) loseCanvas.SetActive(false);
        if (hudCanvas != null) hudCanvas.SetActive(true);

        onGameStarted.Invoke();
    }

    private void Win()
    {
        State = GameState.Won;
        if (hudCanvas != null) hudCanvas.SetActive(false);

        if (winCountText != null)
            winCountText.text = $"Objetos interactuados: {interactedCount}";

        ShowEndScreen(winCanvas);
    }

    private void Lose()
    {
        State = GameState.Lost;
        if (hudCanvas != null) hudCanvas.SetActive(false);

        if (loseCountText != null)
            loseCountText.text = $"Objetos interactuados: {interactedCount}";

        ShowEndScreen(loseCanvas);
    }

    private void ResetRound()
    {
        timeRemaining = timeLimit;
        interactedCount = 0;
        lastShownSecond = -1;
        RefreshCounters();
        RefreshTimer();
    }

    // ------------------------------------------------------------------
    // Interacciones
    // ------------------------------------------------------------------

    /// <summary>
    /// Lo llama cada objetivo la primera vez que el jugador interactua con el.
    /// Devuelve true si la interaccion se conto (solo ocurre durante la partida).
    /// </summary>
    public bool RegisterInteraction()
    {
        if (State != GameState.Playing) return false;

        interactedCount++;
        RefreshCounters();

        if (interactedCount >= objectsToWin)
            Win();

        return true;
    }

    // ------------------------------------------------------------------
    // Botones de las pantallas finales (NO recargan la escena)
    // ------------------------------------------------------------------

    /// <summary>Intentar de nuevo: reinicia la partida en el lugar.</summary>
    public void RetryGame()
    {
        BeginGame();
    }

    /// <summary>Menu principal: vuelve al estado de menu en el lugar.</summary>
    public void GoToMainMenu()
    {
        EnterMenu();
    }

    // ------------------------------------------------------------------
    // Utilidades
    // ------------------------------------------------------------------

    private static void SetObjectsActive(GameObject[] list, bool active)
    {
        if (list == null) return;

        foreach (GameObject go in list)
            if (go != null) go.SetActive(active);
    }

    /// <summary>Devuelve cada objetivo a su posicion inicial y lo suelta si estaba agarrado.</summary>
    private void ResetObjectives()
    {
        if (objectives == null) return;

        foreach (ObjectiveInteractable obj in objectives)
            if (obj != null) obj.ResetObjective();
    }

    private void SetObjectivesInteractable(bool enabled)
    {
        if (objectives == null) return;

        foreach (ObjectiveInteractable obj in objectives)
            if (obj != null) obj.SetInteractionEnabled(enabled);
    }

    private IEnumerator ReplaceMenuAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (State == GameState.Menu && menuCanvas != null && placeMenuInFrontOfPlayer)
            PlaceInFrontOfPlayer(menuCanvas);
    }

    private void ShowEndScreen(GameObject canvas)
    {
        if (canvas == null) return;

        canvas.SetActive(true);
        if (placeEndScreensInFrontOfPlayer)
            PlaceInFrontOfPlayer(canvas);
    }

    private void PlaceInFrontOfPlayer(GameObject canvas)
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 forward = cam.transform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
        forward.Normalize();

        Vector3 pos = cam.transform.position + forward * screenDistance;
        canvas.transform.position = pos;
        canvas.transform.rotation = Quaternion.LookRotation(pos - cam.transform.position);
    }

    private void RefreshCounters()
    {
        int remaining = Mathf.Max(0, totalObjects - interactedCount);

        if (interactedText != null) interactedText.text = $"Interactuados: {interactedCount}";
        if (remainingText != null) remainingText.text = $"Restantes: {remaining}";
    }

    private void RefreshTimer()
    {
        if (timerText == null) return;

        int seconds = Mathf.CeilToInt(timeRemaining);
        if (seconds == lastShownSecond) return; // evita reescribir el texto cada frame
        lastShownSecond = seconds;

        timerText.text = $"{seconds / 60:00}:{seconds % 60:00}";
    }
}
