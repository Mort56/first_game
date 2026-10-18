using UnityEngine;

public class PlayerTarget : MonoBehaviour
{
    public static Transform playerTransform { get; private set; }
    
    private void Awake()
    {
        playerTransform = transform;
    }

}
