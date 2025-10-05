using UnityEngine;

public class CubeAnimation : MonoBehaviour
{
    [SerializeField] private Vector3 rotationVector;
    void Update()
    {
        transform.rotation *= Quaternion.Euler(rotationVector);
    } 
}
