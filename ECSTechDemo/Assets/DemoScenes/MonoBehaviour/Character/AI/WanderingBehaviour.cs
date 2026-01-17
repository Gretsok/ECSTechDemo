using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class WanderingBehaviour : MonoBehaviour
{
    private WithAvoidanceMover _mover;
    public void InjectDependencies(WithAvoidanceMover mover)
    {
        _mover = mover;
    }

    [SerializeField] private float _wantedSpeed = 3f;

    [SerializeField] private Vector2 _wanderingPeriodRange = new Vector2(2f, 6f);
    private float _startTimeOfLastPeriod;
    private float _currentWanderingPeriod;
    private Vector3 _wantedDirection;

    private void GenerateNewWanderingPeriod()
    {
        _currentWanderingPeriod = Random.Range(_wanderingPeriodRange.x, _wanderingPeriodRange.y);
        var randomAngle = Random.Range(0f, 10000f);
        _wantedDirection = new Vector3(math.cos(randomAngle), 0f, math.sin(randomAngle)).normalized;
        _startTimeOfLastPeriod = Time.time;
    }

    private void OnEnable()
    {
        GenerateNewWanderingPeriod();
    }

    private void Update()
    {
        if (!_mover)
            return;

        if (Time.time - _startTimeOfLastPeriod > _currentWanderingPeriod)
        {
            GenerateNewWanderingPeriod();
        }
        
        _mover.SetMovementData(_wantedDirection, _wantedSpeed);
    }
}
