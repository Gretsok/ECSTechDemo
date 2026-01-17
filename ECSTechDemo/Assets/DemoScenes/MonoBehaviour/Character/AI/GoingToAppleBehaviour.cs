using UnityEngine;

public class GoingToAppleBehaviour : MonoBehaviour
{
    [SerializeField] private float _wantedSpeed = 5f;
    
    private WithAvoidanceMover _mover;
    public void InjectDependencies(WithAvoidanceMover mover)
    {
        _mover = mover;
    }
    
    private GameObject _apple;
    public void SetApple(GameObject apple)
    {
        _apple = apple;
    }

    private void Update()
    {
        if (!_apple)
            return;
        if (!_mover)
            return;
        
        _mover.SetMovementData((_apple.transform.position - transform.position).normalized, _wantedSpeed);
    }
}
