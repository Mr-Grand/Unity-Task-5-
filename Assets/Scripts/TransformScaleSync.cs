using UnityEngine;

public class TransformScaleSync : MonoBehaviour
{
    [SerializeField] private Transform target;
    
    void Update()
    {
        var mainObject = target.transform.lossyScale;
        transform.localScale = mainObject;
    }
}
