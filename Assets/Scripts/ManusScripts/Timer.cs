using UnityEngine;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
    [SerializeField] private string _sceneToLoad = "modifySceneNameHere";
    [SerializeField] private float _timeLimit = 10f;
    private float _currentTime = 0f;
    
    void Start()
    {
        _currentTime = 0f;
    }
    
    void Update()
    {
        _currentTime += Time.deltaTime;
        if (_currentTime >= _timeLimit)
        {
            _currentTime = 0f;
            transitionScene();
        }
    }

    private void transitionScene()
    {
        SceneTransitionManager.Instance.LoadScene(_sceneToLoad);
    }
}
