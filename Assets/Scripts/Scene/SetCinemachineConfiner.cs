using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SetCinemachineConfiner : MonoBehaviour
{
    [SerializeField] private CinemachineConfiner2D cinemachineConfiner;

    private void Awake()
    {
        SetConfiner();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += SceneManager_sceneLoaded;
    }

    private void SceneManager_sceneLoaded(Scene arg0, LoadSceneMode arg1)
    {
        SetConfiner();
    }

    private void SetConfiner()
    {
        cinemachineConfiner.BoundingShape2D = GameObject.FindWithTag(Tags.cameraConfiner).GetComponent<Collider2D>();
        cinemachineConfiner.InvalidateBoundingShapeCache();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= SceneManager_sceneLoaded;
    }
}
