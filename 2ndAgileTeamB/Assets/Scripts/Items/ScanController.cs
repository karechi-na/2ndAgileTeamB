using UnityEngine;
using DG.Tweening;
using System.Collections;

/// <summary>
/// スキャン
/// </summary>
public class ScanController : MonoBehaviour
{
    [Header("生成元のプレイヤーID")]
    [SerializeField] public UserID playerID = UserID.None;

    [Header("生成元のプレイヤーコントローラー")]
    [SerializeField] private PlayerController playerController = null;

    [Header("スキャン持続時間")]
    [SerializeField] private float scanTime = 0.0f;

    [Header("スキャン範囲")]
    [SerializeField] private Vector3 scanScale = Vector3.zero;

    /// <summary>
    /// スキャンオブジェクト生成メソッド
    /// </summary>
    /// <param name="usePlayer">呼び出し元のプレイヤー情報</param>
    public void ScanObjectSpwan(PlayerController usePlayer)
    {
        //引数として渡されたプレイヤー情報をメンバ変数に保持
        playerController = usePlayer;

        //保持したプレイヤー情報からプレイヤー番号を取得し保持
        playerID = playerController.userId;

        //スキャン開始
        StartCoroutine(ScanStart());
    }

    /// <summary>
    /// スキャン開始コルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator ScanStart()
    {
        //スキャン範囲拡大
        transform.DOScale(scanScale, 2.0f);

        yield return new WaitForSeconds(scanTime);

        //時間になったら非表示
        gameObject.SetActive(false);
    }
}
