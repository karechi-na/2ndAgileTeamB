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
    public float cameraHeight = 3.0f;

    [Header("プレイヤーとのz方向の距離"), Range(3, 10)]
    public float cameraDistance = 10.0f;


    private void LateUpdate()
    {
        if (player == null) return;


        //Vector3 newPos = new Vector3(player.position.x,
        //                                 player.position.y + cameraHeight,
        //                                 player.position.z - cameraDistance);

        Vector3 behind = -player.forward * cameraDistance;

        Vector3 newPos = player.position + behind + Vector3.up * cameraHeight;

        transform.position = newPos;

        //this.transform.rotation = Quaternion.identity;

        transform.LookAt(player);

        //Bloom適応のためにレイヤー変更
        this.gameObject.layer = 3;
    }

    public void SetPlayer(Transform target)
    {
        player = target;
    }
}
