using UnityEngine;
using UnityEngine.EventSystems;

public class DetectFolder : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        if (eventData.pointerDrag.TryGetComponent<Folder>(out var folder) && folder.Equals(FolderManager.Instance.GetCurrentFolder())&& folder.IsRatted())
        {
            GameEvents.OnFolderDropped?.Invoke();
        }
    }
}
