using UnityEngine;
using UnityEngine.EventSystems;

public class CredidsButton : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            SceneTransitionManager.Instance.LoadScene("Credits");
    }
}
