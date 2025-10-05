using UnityEngine;

public class SphereAnimation : MonoBehaviour
{
    [SerializeField] private float movementSpeed;
 
    
    void Update()
    {
        var nextPosition = transform.position;
        nextPosition.z += movementSpeed*Time.deltaTime;
        transform.position = nextPosition;
    }
}
