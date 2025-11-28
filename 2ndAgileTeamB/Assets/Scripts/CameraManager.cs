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

    private void LateUpdate()
    {
        if (player == null) return;

        // プレイヤーの回転を使ったオフセット計算
        Vector3 offset = player.rotation * new Vector3(0, cameraHeight, -cameraDistance);

        // カメラの位置を更新
        transform.position = player.position + offset;

        transform.rotation = player.rotation * Quaternion.Euler(3.0f, 0.0f, 0.0f);
    }

    /// <summary>
    /// プレイヤーのTransformを参照するメソッド
    /// </summary>
    public void SetPlayer(Transform target)
    {
        player = target;
    }
}
