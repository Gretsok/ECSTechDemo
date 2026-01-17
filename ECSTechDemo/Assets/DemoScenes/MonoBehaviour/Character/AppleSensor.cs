using UnityEngine;

public class AppleSensor : MonoBehaviour
{
    [SerializeField] private float _range = 8f;
    [SerializeField] private LayerMask _layerMask;
    
    public GameObject ClosestApple { get; private set; }
    
    private void FixedUpdate()
    {
        var colliders = Physics.OverlapSphere(transform.position + Vector3.up, _range, _layerMask);

        float maxDistance = float.MaxValue;
        Collider closest = null;
        for (int i = 0; i < colliders.Length; i++)
        {
            var collider = colliders[i];
            float distance = Vector3.Distance(transform.position, collider.transform.position);
            
            if (!closest
                || distance < maxDistance)
            {
                closest = collider;
                maxDistance = distance;
            }
        }

        ClosestApple = closest?.gameObject;
    }
}
