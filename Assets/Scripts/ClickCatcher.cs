using System;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Ловить клік по UI-області й віддає позицію на екрані (працює з будь-якою системою вводу).</summary>
public class ClickCatcher : MonoBehaviour, IPointerClickHandler
{
    public Action<Vector2> Clicked;

    public void OnPointerClick(PointerEventData eventData) => Clicked?.Invoke(eventData.position);
}
