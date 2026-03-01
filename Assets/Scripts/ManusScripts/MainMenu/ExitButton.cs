using UnityEngine;
using UnityEngine.EventSystems;

public class ExitButton : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData) // Codigo para cerrar la aplicación, con una excepción para WebGL
    {
        if (eventData.button == PointerEventData.InputButton.Left){
            
        #if UNITY_WEBGL && !UNITY_EDITOR
            Application.OpenURL("about:blank"); 
        #else
            Application.Quit();
        #endif
            
        }
    }
}