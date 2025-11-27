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

    //[Header("カメラの子階層に入れるキャンバス")]
    //public Canvas cameraCanvas;

    //private Camera renderCamera = null;


    private void Start()
    {
        // 初期の回転を少し下向きに設定
        Quaternion camRot = transform.rotation = Quaternion.Euler(3.0f, 0.0f, 0.0f);

        //cameraCanvas.renderMode = RenderMode.ScreenSpaceCamera;
        //renderCamera = GetComponent<Camera>();
        //cameraCanvas.worldCamera = renderCamera;

        ////cameraCanvasを自身の子階層に
        //cameraCanvas.transform.SetParent(transform, false);

    }

    private void LateUpdate()
    {
        if (player == null) return;

        // プレイヤーの回転を使ったオフセット計算
        Vector3 offset = player.rotation * new Vector3(0, cameraHeight, -cameraDistance);

        // カメラの位置を更新
        transform.position = player.position + offset;

        transform.rotation = player.rotation * Quaternion.Euler(3.0f, 0.0f, 0.0f);


        // プレイヤーの少し上を向く
        //transform.LookAt(player.position + Vector3.up * 1.5f);


        ////プレイヤーの後ろについていくように
        //Vector3 behind = -player.forward * cameraDistance;

        //Vector3 newPos = player.position + behind + Vector3.up * cameraHeight;

        //transform.position = newPos;

        //transform.LookAt(player);

        ////Bloom適応のためにレイヤー変更
        //this.gameObject.layer = 3;

    }

    /// <summary>
    /// プレイヤーのTransformを参照するメソッド
    /// </summary>
    /// <param name="target"></param>
    public void SetPlayer(Transform target)
    {
        player = target;
    }
}
