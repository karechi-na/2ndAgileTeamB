//=================================================================================================
//各プレイヤーのカメラ追従機能
//制作：鈴木
//=================================================================================================

using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [Header("プレイヤー")]
    [SerializeField] private Transform player = null;

    [Header("カメラの高さ"), Range(0.5f, 3)]
    public float cameraHeight = 0.0f;

    [Header("プレイヤーとのz方向の距離"), Range(3, 10)]
    public float cameraWidth = 0.0f;


    private void Start()
    {
        player = GetComponent<Transform>();
        
    }

    private void LateUpdate()
    {
        transform.localPosition = new Vector3(player.localPosition.x,
                                              player.localPosition.y + cameraHeight,
                                              player.localPosition.z - cameraWidth);
        transform.localRotation = Quaternion.identity;
    }
}
