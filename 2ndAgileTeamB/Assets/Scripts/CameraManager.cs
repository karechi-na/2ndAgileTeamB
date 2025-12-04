//=================================================================================================
//各プレイヤーのカメラ追従機能
//制作：鈴木
//=================================================================================================

using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [Header("プレイヤー")]
    [SerializeField] private Transform player = null;

    [Header("カメラの高さ")]
    public float cameraHeight = 0.0f;

    [Header("プレイヤーとのz方向の距離")]
    public float cameraDistance = 0.0f;

    private void Start()
    {
        //transform.SetParent (player);
    }

    private void LateUpdate()
    {
        if (player == null) return;

        // roll を無視したいのでプレイヤーの forward だけ使う
        Vector3 forward = player.forward;
        forward.y = player.forward.y;
        forward.Normalize();

        // カメラの回転（上下左右に追従）
        Quaternion rot = Quaternion.LookRotation(forward, player.up);

        // オフセット
        Vector3 offset = rot * new Vector3(0, cameraHeight, -cameraDistance);

        transform.position = player.position + offset;

        // カメラをプレイヤー方向へ向ける（UP固定）
        transform.rotation = Quaternion.LookRotation(
            player.position - transform.position,
            player.up
        );
    }

    /// <summary>
    /// プレイヤーのTransformを参照するメソッド
    /// </summary>
    public void SetPlayer(Transform target)
    {
        player = target;
    }
}
