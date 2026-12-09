using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public sealed class EchoV4ButtonSound : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler, ISubmitHandler {
    public AudioSource source;
    public AudioClip hover, click;
    public void OnPointerEnter(PointerEventData e) { Play(hover); }
    public void OnPointerDown(PointerEventData e) { if(e.button==PointerEventData.InputButton.Left) Play(click); }
    public void OnSubmit(BaseEventData e) { Play(click); }
    void Play(AudioClip clip) { var b=GetComponent<Button>(); if(b && b.IsInteractable() && source && clip) source.PlayOneShot(clip); }
}
