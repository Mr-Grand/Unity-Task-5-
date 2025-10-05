using UnityEngine;

public class CapsuleAnimation : MonoBehaviour
{
    [SerializeField] private Vector3 transformationSpeed = Vector3.one * 1f;
    
    void Update()
    {
        transform.localScale += transformationSpeed *  Time.deltaTime;
    }
}
