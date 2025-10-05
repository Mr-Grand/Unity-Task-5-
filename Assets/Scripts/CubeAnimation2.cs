using UnityEngine;

public class CubeAnimation2 : MonoBehaviour
{
    [SerializeField] private Vector3 rotationSpeedAndDirection;
    [SerializeField] private float movementSpeed;
    [SerializeField] private Vector3 scaleSpeed;
    [SerializeField] private Vector3 minimalScale;
    [SerializeField] private Vector3 maximalScale;
    
    
    void Start()
    {
        var baseScale = transform.localScale;
    }

    
    void Update()
    {
        transform.rotation *= Quaternion.Euler(rotationSpeedAndDirection*Time.deltaTime);

        Vector3 newScale = transform.localScale + scaleSpeed*Time.deltaTime;
        newScale.x = Mathf.Clamp(newScale.x, minimalScale.x, maximalScale.x);
        newScale.y = Mathf.Clamp(newScale.y, minimalScale.y, maximalScale.y);
        newScale.z = Mathf.Clamp(newScale.z, minimalScale.z, maximalScale.z);
        transform.localScale = newScale;
        
        Vector3 nextPosition = transform.forward;
        var nextMovementPosition = nextPosition * Time.deltaTime * movementSpeed*2;
        transform.position += nextMovementPosition;
        
    }
}
