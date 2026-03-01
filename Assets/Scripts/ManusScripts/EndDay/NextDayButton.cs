using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
public class NextDayButton : MonoBehaviour, IPointerClickHandler
{
    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            GameEvents.OnNextScene?.Invoke();
        }
    }
}
