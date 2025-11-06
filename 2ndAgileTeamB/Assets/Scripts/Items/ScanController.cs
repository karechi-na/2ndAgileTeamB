using UnityEngine;
using DG.Tweening;
using System.Collections;

/// <summary>
/// スキャン
/// </summary>
public class ScanController : MonoBehaviour
{
    [Header("生成元のプレイヤーID")]
    [SerializeField] public int playerID = 0;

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
        playerController = usePlayer;

        playerID = playerController.playerNum;

        StartCoroutine(ScanStart());
    }

    /// <summary>
    /// スキャン開始コルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator ScanStart()
    {
        transform.DOScale(scanScale, 2.0f);

        yield return new WaitForSeconds(scanTime);

        gameObject.SetActive(false);
    }
}
