using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SetCameraPositionControl : MonoBehaviour
{
    [SerializeField] private CinemachineCamera cinemachineCamera;

    private void Awake()
    {
        SetObjectToFollow();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += SceneManager_sceneLoaded;
    }

    private void SceneManager_sceneLoaded(Scene arg0, LoadSceneMode arg1)
    {
        SetObjectToFollow();
    }

    private void SetObjectToFollow()
    {
        cinemachineCamera.Follow = GameObject.FindWithTag(Tags.player).transform;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= SceneManager_sceneLoaded;
    }
}