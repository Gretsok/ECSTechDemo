using UnityEngine;

public class SimpleCameraController : MonoBehaviour
{
    [SerializeField] 
    private float _cameraSpeed = 10f;
    
    void Update()
    {
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(Vector3.left * (_cameraSpeed * Time.deltaTime));
        }

        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(Vector3.right * (_cameraSpeed * Time.deltaTime));
        }

        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(Vector3.up * (_cameraSpeed * Time.deltaTime));
        }

        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(Vector3.down * (_cameraSpeed * Time.deltaTime));
        }

        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log($"TODO: Should spawn apple on screen at {Input.mousePosition}" );
        }
    }
}
