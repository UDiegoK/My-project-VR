using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Reproduce un sonido cuando el jugador interactua con este objeto.
/// Colocar en el mismo GameObject que tiene un XR Simple Interactable
/// (o XR Grab Interactable).
/// </summary>
[RequireComponent(typeof(XRBaseInteractable))]
[RequireComponent(typeof(AudioSource))]
public class InteractionSound : MonoBehaviour
{
    public enum TriggerMode
    {
        Hover,      // al apuntar / acercar la mano
        Select,     // al presionar el grip / trigger (agarrar o seleccionar)
        Activate    // al presionar el boton de activar mientras se sostiene
    }

    [Header("Sonido")]
    [SerializeField] private AudioClip clip;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    [Header("Cuando sonar")]
    [SerializeField] private TriggerMode triggerMode = TriggerMode.Select;

    private XRBaseInteractable interactable;
    private AudioSource audioSource;

    private void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f; // sonido 3D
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

    private void OnHoverEntered(HoverEnterEventArgs args)
    {
        if (triggerMode == TriggerMode.Hover) PlaySound();
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        if (triggerMode == TriggerMode.Select) PlaySound();
    }

    private void OnActivated(ActivateEventArgs args)
    {
        if (triggerMode == TriggerMode.Activate) PlaySound();
    }

    private void PlaySound()
    {
        if (clip == null)
        {
            Debug.LogWarning($"[{name}] No hay AudioClip asignado.", this);
            return;
        }
        audioSource.PlayOneShot(clip, volume);
    }
}
