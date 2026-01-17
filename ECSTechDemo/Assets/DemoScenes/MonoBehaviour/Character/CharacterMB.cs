using UnityEngine;

public class CharacterMB : MonoBehaviour
{
    [Header("Behaviours")]
    [SerializeField]
    private GoingToAppleBehaviour _goingToAppleBehaviour;
    [SerializeField]
    private WanderingBehaviour _wanderingBehaviour;

    [Header("Components")]
    [SerializeField]
    private AppleSensor _appleSensor;
    [SerializeField] 
    private WithAvoidanceMover _mover;
    
    private void Awake()
    {
        _goingToAppleBehaviour.enabled = false;
        _wanderingBehaviour.enabled = false;
        
        _mover.InjectDependencies(transform);
        _goingToAppleBehaviour.InjectDependencies(_mover);
        _wanderingBehaviour.InjectDependencies(_mover);
    }

    private void UpdateActiveBehaviour()
    {
        if (_appleSensor.ClosestApple)
        {
            _goingToAppleBehaviour.SetApple(_appleSensor.ClosestApple);
            _goingToAppleBehaviour.enabled = true;
            _wanderingBehaviour.enabled = false;
        }
        else
        {
            _goingToAppleBehaviour.enabled = false;
            _wanderingBehaviour.enabled = true;
        }
    }
    
    private void Update()
    {
        UpdateActiveBehaviour();
    }
}
