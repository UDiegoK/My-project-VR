using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Marca un objeto como "objetivo": la primera vez que el jugador interactua
/// con el DURANTE LA PARTIDA, avisa al GameManager. Cada objeto cuenta una sola vez.
/// Tambien sabe volver a su posicion inicial para reiniciar la partida sin
/// recargar la escena.
/// Colocar junto a un XR Simple Interactable o XR Grab Interactable.
/// Es compatible con InteractionSound e InteractionNameDisplay.
/// </summary>
[RequireComponent(typeof(XRBaseInteractable))]
public class ObjectiveInteractable : MonoBehaviour
{
    public enum TriggerMode
    {
        Hover,
        Select,
        Activate
    }

    [SerializeField] private TriggerMode triggerMode = TriggerMode.Select;

    private XRBaseInteractable interactable;
    private Rigidbody body;
    private bool counted;

    // Estado inicial (para reiniciar sin recargar la escena)
    private bool stateCached;
    private Vector3 initialPosition;
    private Quaternion initialRotation;

    private void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();
        body = GetComponent<Rigidbody>();
        CacheInitialState();
    }

    private void OnEnable()
    {
        interactable.hoverEntered.AddListener(OnHoverEntered);
        interactable.selectEntered.AddListener(OnSelectEntered);
        interactable.activated.AddListener(OnActivated);
    }

    private void OnDisable()
    {
        interactable.hoverEntered.RemoveListener(OnHoverEntered);
        interactable.selectEntered.RemoveListener(OnSelectEntered);
        interactable.activated.RemoveListener(OnActivated);
    }

    private void CacheInitialState()
    {
        if (stateCached) return;

        initialPosition = transform.position;
        initialRotation = transform.rotation;
        stateCached = true;
    }

    /// <summary>
    /// Lo usa el GameManager para bloquear o permitir la interaccion
    /// (por ejemplo, bloqueada mientras se muestra el menu principal).
    /// </summary>
    public void SetInteractionEnabled(bool value)
    {
        if (interactable == null) interactable = GetComponent<XRBaseInteractable>();
        if (interactable != null) interactable.enabled = value;
    }

    /// <summary>
    /// Devuelve el objeto a su posicion inicial y permite contarlo de nuevo.
    /// Desactiva su interactable, lo que lo suelta si alguien lo sostenia.
    /// El GameManager lo vuelve a habilitar despues con SetInteractionEnabled.
    /// </summary>
    public void ResetObjective()
    {
        if (interactable == null) interactable = GetComponent<XRBaseInteractable>();
        if (body == null) body = GetComponent<Rigidbody>();
        CacheInitialState();

        counted = false;

        if (interactable != null) interactable.enabled = false; // suelta el objeto

        transform.SetPositionAndRotation(initialPosition, initialRotation);

        if (body != null && !body.isKinematic)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
    }

    private void OnHoverEntered(HoverEnterEventArgs args)
    {
        if (triggerMode == TriggerMode.Hover) Count();
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        if (triggerMode == TriggerMode.Select) Count();
    }

    private void OnActivated(ActivateEventArgs args)
    {
        if (triggerMode == TriggerMode.Activate) Count();
    }

    private void Count()
    {
        if (counted) return;

        if (GameManager.Instance == null)
        {
            Debug.LogWarning($"[{name}] No hay GameManager en la escena.", this);
            return;
        }

        // Solo se marca como contado si la partida estaba en curso.
        if (GameManager.Instance.RegisterInteraction())
            counted = true;
    }
}
