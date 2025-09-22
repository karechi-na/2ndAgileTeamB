using UnityEngine;
using UnityEngine.UIElements;

public class CameraControlle : MonoBehaviour
{
    [SerializeField] private Transform body = null;

    [SerializeField] private Transform cameraPos = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = cameraPos.position;

        var angle = new Vector3(body.eulerAngles.x, body.eulerAngles.y, 0);

        transform.eulerAngles = angle;
    }
}
