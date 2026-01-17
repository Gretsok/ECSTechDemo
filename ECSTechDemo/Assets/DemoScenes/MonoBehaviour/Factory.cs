using System.Collections;
using UnityEngine;

public class Factory : MonoBehaviour
{
    [SerializeField] private GameObject _prefabToSpawn;
    [SerializeField] private Vector2 _xSpawnRange = new Vector2(-45, 45);
    [SerializeField] private Vector2 _zSpawnRange = new Vector2(-45, 45);
    [SerializeField] private float _numberToSpawn = 500;

    IEnumerator Start()
    {
        for (int i = 0; i <= _numberToSpawn; i++)
        {
            var newObject = Instantiate(_prefabToSpawn, new Vector3(Random.Range(_xSpawnRange.x, _xSpawnRange.y), 0f, Random.Range(_zSpawnRange.x, _zSpawnRange.y)), Quaternion.identity);
            if (i % 15 == 0)
                yield return null;
        }
    }
}
