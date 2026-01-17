using System.Numerics;
using Unity.Mathematics;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;

public class WithAvoidanceMover : MonoBehaviour
{
    private Vector3[] _directionsToScan = new []
    {
        new Vector3(1, 0, 0), // E
        new Vector3(0.66f, 0f, 0.66f), // NE
        new Vector3(0f, 0f, 1f), // N
        new Vector3(-0.66f, 0f, 0.66f), // NW
        new Vector3(-1, 0, 0), // W
        new Vector3(-0.66f, 0f, -0.66f), // SW
        new Vector3(-0f, 0f, -1f), // S
        new Vector3(0.66f, 0f, -0.66f), // SE
    };

    private Transform _root;

    public void InjectDependencies(Transform root)
    {
        _root = root;
    }
    
    [SerializeField]
    private LayerMask _layerMask;

    private Vector3 _wantedDirection;
    private float _wantedSpeed;

    public void SetMovementData(Vector3 wantedDirection, float wantedSpeed)
    {
        _wantedDirection = wantedDirection;
        _wantedDirection.Normalize();
        _wantedSpeed = wantedSpeed;
    }
    
    private void FixedUpdate()
    {
        if (_wantedDirection == Vector3.zero)
            return;
        _wantedDirection = GetCorrectedDirection(_wantedDirection);
        _root.position += _wantedDirection * (_wantedSpeed * Time.fixedDeltaTime);
        _root.LookAt(transform.position + _wantedDirection, Vector3.up);
    }

    private Vector3 GetCorrectedDirection(Vector3 wantedDirection)
    {
        int closestDirection = -1, secondClosestDirection = -1;

        float closestAngle = float.MaxValue, secondClosestAngle = float.MaxValue;
        for (int i = 0; i < _directionsToScan.Length; i++)
        {
            var angle = Vector3.Angle(wantedDirection, _directionsToScan[i]);
            if (closestDirection == -1
                || closestAngle > angle)
            {
                if (closestDirection != -1)
                {
                    secondClosestAngle = closestAngle;
                    secondClosestDirection = closestDirection;
                }
                closestDirection = i;
                closestAngle = angle;
                continue;
            }
            if (secondClosestDirection == -1
                || secondClosestAngle > angle)
            {
                secondClosestDirection = i;
                secondClosestAngle = angle;
                continue;
            }
        }
        
        int[] processedIndexes = new int[_directionsToScan.Length];
        
        bool rightIsPair = closestDirection > secondClosestDirection;
        int leftIndex = 1, rightIndex = 1;
        // Tip: We directly put 8 instead of directionsToScan.Count so the compiler can inline the for-loop.
        for (int i = 0; i < 8; i++)
        {
            // Every iteration, we look left then right or right then left according to the position of the second closest direction to scan.
            int impairIndex = math.select(rightIndex, leftIndex, rightIsPair);
            int pairIndex = math.select(leftIndex, rightIndex, rightIsPair);
            int deltaIndex = math.select(math.select(impairIndex, pairIndex, i % 2 == 0), 0, i == 0);
            int operationSign = math.select(-1, 1, (rightIsPair && i % 2 == 0) || (!rightIsPair && i % 2 != 0));
            int indexToAdd =  operationSign * deltaIndex;
            int processedIndex = closestDirection + indexToAdd;

            // Ensuring our index stays in the _directionsToScan range.
            processedIndex = (processedIndex + _directionsToScan.Length) % _directionsToScan.Length;
            
            // Incrementing used indexes
            leftIndex += math.select(0, 1, 
            i != 0 && ((rightIsPair && operationSign == -1) || (!rightIsPair && operationSign == 1)));
            rightIndex += math.select(0, 1, 
            i != 0 && ((rightIsPair && operationSign == 1) || (!rightIsPair && operationSign == -1)));
 
            processedIndexes[i] = processedIndex;
            Debug.DrawLine(_root.position + Vector3.up, _root.position + Vector3.up + _directionsToScan[i], Color.red);
        }

        Debug.DrawLine(_root.position, _root.position + wantedDirection * 1.5f, Color.blue);
        for (int i = 0; i < _directionsToScan.Length; i++)
        {
            if (!Physics.Raycast(transform.position + Vector3.up, 
                                _directionsToScan[processedIndexes[i]], 
                                out RaycastHit hit,
                                1f,
                                _layerMask))
            {
                Debug.DrawLine(_root.position + Vector3.up, _root.position + Vector3.up + _directionsToScan[processedIndexes[i]], Color.green);
                Debug.DrawLine(_root.position + Vector3.up, _root.position + Vector3.up + wantedDirection, Color.orange);
                return _directionsToScan[processedIndexes[i]];//math.select(_directionsToScan[processedIndexes[i]], wantedDirection, i == 0);
            }
            
        }

        return Vector3.zero;
    }
}
