using UnityEngine;
using UnityEngine.EventSystems;

public class DetectFolder : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        if (eventData.pointerDrag.TryGetComponent<Folder>(out var folder) && folder.Equals(FolderManager.Instance.GetCurrentFolder())&& folder.IsRatted())
        {
            Debug.Log("¡Una carpeta ha sido soltada sobre la zona de entrega!"); //TODO quitar el debug
            GameEvents.TriggerFolderDropped();
        }
    }
}
