using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class Contract : MonoBehaviour, IPointerClickHandler
{
    private bool start = false;

    [SerializeField] private float _maxTime = 0f;
    private float _currenTime;

    [SerializeField] private GameObject signature;
    [SerializeField] private string nextScenenManager;

    public void Start()
    {
        start = false;
        signature.SetActive(false);
        _currenTime = 0f;
    }

    public void Update()
    {
        if (!start)
            return;

        _currenTime = Time.time;

        if (_currenTime > _maxTime)
        {
            start = true;
            SceneManager.LoadScene(nextScenenManager);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            start = true;
            signature.SetActive(true);
        }
    }

}
