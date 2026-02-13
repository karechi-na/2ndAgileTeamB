//=================================================================================================
//各プレイヤーのカメラ追従機能
//制作：鈴木
//=================================================================================================

using UnityEngine;
using DG.Tweening;

public class CameraManager : MonoBehaviour
{
    [Header("プレイヤー")]
    [SerializeField] private Transform player = null;

    [Header("カメラの補正位置")]
    [SerializeField] private Transform cameraPosition = null;

    [Header("カメラの高さ")]
    public float cameraHeight = 0.0f;

    [Header("プレイヤーとのz方向の距離")]
    public float cameraDistance = 0.0f;

    [Header("ゲームシーンのマネージャー")]
    [SerializeField] private GameManager gameManager = null;

    [Header("各プレイヤーが視認できるキャンバスのTransform")]
    [SerializeField] private Transform[] eyeCanvasUI = null;

    private void LateUpdate()
    {
        if (player == null) return;

        // roll を無視したいのでプレイヤーの forward だけ使う
        transform.position = cameraPosition.position;
        transform.eulerAngles = new Vector3(cameraPosition.eulerAngles.x, cameraPosition.eulerAngles.y, 0.0f);
        //Vector3 forward = player.forward;
        //forward.y = player.forward.y;
        //forward.Normalize();

        //// カメラの回転（上下左右に追従）
        ////Quaternion rot = Quaternion.LookRotation(forward, player.up);
        //transform.DOLookAt(player.position, 0.5f);

        //// オフセット
        //Vector3 offset =  new Vector3(0, cameraHeight, -cameraDistance);

        //transform.position = player.position + offset;

        //// カメラをプレイヤー方向へ向ける（UP固定）
        //transform.rotation = Quaternion.LookRotation(
        //    player.position - transform.position,
        //    player.up
        //);
        for(int i = 0; i < eyeCanvasUI.Length; i++)
        {
            eyeCanvasUI[i].LookAt(gameManager.players[i].transform);
        }
    }

    /// <summary>
    /// プレイヤーのTransformを参照するメソッド
    /// </summary>
    public void SetPlayer(Transform target)
    {
        player = target;
    }
}
