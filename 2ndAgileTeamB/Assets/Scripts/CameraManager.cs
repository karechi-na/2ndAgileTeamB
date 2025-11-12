//=================================================================================================
//各プレイヤーのカメラ追従機能
//制作：鈴木
//=================================================================================================

using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class CameraManager : MonoBehaviour
{
    [Header("プレイヤー")]
    [SerializeField] private Transform player = null;

    [Header("カメラの高さ"), Range(0.5f, 3)]
    public float cameraHeight = 3.0f;

    [Header("プレイヤーとのz方向の距離"), Range(3, 10)]
    public float cameraDistance = 10.0f;

    [Header("カメラの子階層に入れるキャンバス")]
    public Canvas cameraCanvas;

    //ロックオンしている、されている時のイメージ
    //public Image lockOnImage = null;
    //public Image warningImage = null;

    private Camera renderCamera = null;

    private void Start()
    {
        cameraCanvas.renderMode = RenderMode.ScreenSpaceCamera;
        renderCamera = GetComponent<Camera>();
        cameraCanvas.worldCamera = renderCamera;

        //lockOnImage = cameraCanvas.GetComponentsInChildren<Image>()
        //                          .FirstOrDefault(img => img.name == "LockOn");

        //warningImage = cameraCanvas.GetComponentsInChildren<Image>()
        //                           .FirstOrDefault(img => img.name == "Warning");

        //cameraCanvasを自身の子階層に
        cameraCanvas.transform.SetParent(transform, false);

    }

    private void LateUpdate()
    {
        if (player == null) return;

        //プレイヤーの後ろについていくように
        Vector3 behind = -player.forward * cameraDistance;

        Vector3 newPos = player.position + behind + Vector3.up * cameraHeight;

        transform.position = newPos;

        transform.LookAt(player);

        //Bloom適応のためにレイヤー変更
        this.gameObject.layer = 3;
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
