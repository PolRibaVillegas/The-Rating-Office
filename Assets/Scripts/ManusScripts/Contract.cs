using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class Contract : MonoBehaviour, IPointerClickHandler
{
    private bool start = false;
    private bool hasTriggeredLoad = false; // <-- Nuestro seguro para evitar múltiples cargas

    [SerializeField] private float _maxTime = 0f;
    private float _currenTime;

    [SerializeField] private GameObject signature;
    [SerializeField] private string nextScenenManager;

    public void Start()
    {
        start = false;
        hasTriggeredLoad = false;
        signature.SetActive(false);
        _currenTime = 0f;
    }

    public void Update()
    {
        // Si no ha empezado, o SI YA HEMOS CARGADO, no hacemos nada
        if (!start || hasTriggeredLoad)
            return;

        // Sumamos el tiempo que pasa en cada frame
        _currenTime += Time.deltaTime;

        if (_currenTime >= _maxTime)
        {
            hasTriggeredLoad = true; // <-- Cerramos el candado para que no vuelva a entrar
            SceneTransitionManager.Instance.LoadScene(nextScenenManager);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && !start)
        {
            start = true;
            signature.SetActive(true);
        }
    }
}
