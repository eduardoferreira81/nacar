using UnityEngine;
using UnityEngine.EventSystems;

public sealed class NacarShowcaseDrag : MonoBehaviour, IDragHandler
{
    public NacarShowcaseOrbit orbit;
    public void OnDrag(PointerEventData eventData)
    {
        if(orbit!=null) orbit.Rotate(eventData.delta);
    }
}