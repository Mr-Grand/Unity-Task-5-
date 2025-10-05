using UnityEngine;

public class CapsuleParticleSystemScaleAnimation : MonoBehaviour
{
    [SerializeField] private Transform target;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var mainObject = target.transform.lossyScale;
        transform.localScale = mainObject;
    }
}
