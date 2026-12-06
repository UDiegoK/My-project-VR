using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Muestra el nombre del objeto en un texto (TextMeshPro, Canvas World Space)
/// mientras el jugador apunta o interactua con el.
/// </summary>
[RequireComponent(typeof(XRBaseInteractable))]
public class InteractionNameDisplay : MonoBehaviour
{
    public enum ShowMode
    {
        WhileHovering,  // visible solo mientras se apunta al objeto
        WhileSelected   // visible solo mientras se sostiene / selecciona
    }

    [Header("UI")]
    [Tooltip("Texto TextMeshPro (en un Canvas World Space) donde se mostrara el nombre.")]
    [SerializeField] private TMP_Text nameLabel;

    [Tooltip("Si se deja vacio se usa el nombre del GameObject.")]
    [SerializeField] private string customName = "";

    [Header("Comportamiento")]
    [SerializeField] private ShowMode showMode = ShowMode.WhileHovering;
    [SerializeField] private bool faceCamera = true;

    private XRBaseInteractable interactable;
    private Transform cam;

    private void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();
        if (Camera.main != null) cam = Camera.main.transform;
        SetLabelVisible(false);
    }

    private void OnEnable()
    {
        interactable.hoverEntered.AddListener(OnHoverEntered);
        interactable.hoverExited.AddListener(OnHoverExited);
        interactable.selectEntered.AddListener(OnSelectEntered);
        interactable.selectExited.AddListener(OnSelectExited);
    }

    private void OnDisable()
    {
        interactable.hoverEntered.RemoveListener(OnHoverEntered);
        interactable.hoverExited.RemoveListener(OnHoverExited);
        interactable.selectEntered.RemoveListener(OnSelectEntered);
        interactable.selectExited.RemoveListener(OnSelectExited);
    }

    private void LateUpdate()
    {
        // Orienta el texto hacia el jugador para que siempre sea legible.
        if (!faceCamera || nameLabel == null || !nameLabel.gameObject.activeInHierarchy) return;
        if (cam == null)
        {
            if (Camera.main == null) return;
            cam = Camera.main.transform;
        }

        Transform t = nameLabel.transform;
        t.rotation = Quaternion.LookRotation(t.position - cam.position);
    }

    private void OnHoverEntered(HoverEnterEventArgs args)
    {
        if (showMode == ShowMode.WhileHovering) ShowName();
    }

    private void OnHoverExited(HoverExitEventArgs args)
    {
        if (showMode == ShowMode.WhileHovering) SetLabelVisible(false);
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        if (showMode == ShowMode.WhileSelected) ShowName();
    }

    private void OnSelectExited(SelectExitEventArgs args)
    {
        if (showMode == ShowMode.WhileSelected) SetLabelVisible(false);
    }

    private void ShowName()
    {
        if (nameLabel == null)
        {
            Debug.LogWarning($"[{name}] No hay TMP_Text asignado.", this);
            return;
        }

        nameLabel.text = string.IsNullOrWhiteSpace(customName) ? gameObject.name : customName;
        SetLabelVisible(true);
    }

    private void SetLabelVisible(bool visible)
    {
        if (nameLabel != null) nameLabel.gameObject.SetActive(visible);
    }
}
