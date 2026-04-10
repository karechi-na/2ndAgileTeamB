//===================================================================
// 担当：スズキ
//===================================================================

using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class CanvasManager : MonoBehaviour
{
    [Header("ロックオンしているときの画像")]
    public Image lockOnImage = null;

    [Header("ロックオンされている時の画像")]
    public Image warningImage = null;

    [Header("ミサイルの残弾数を表すアイコンの配列")]
    public Image[] missileImages = new Image[6];

    [Header("オーバーヒートUI")]
    public Image overHeatGauge = null;

    [Header("ミサイルの残弾数")]
    public int remainingMissiles = 0;

    [Header("ゲージのマックス時のサイズ")]
    public Vector3 gaugeMaxSize = Vector3.zero;

    // ミサイルの残弾数の変化を検知する用の変数
    private int previousRemainingMissiles = 0;

    [Header("通常照準")]
    [SerializeField] public Image targetCursor = null;

    [Header("死亡時のブラックアウト用Image")]
    public Image blackOutImage = null;

    public CursorState cursorDisplay;

    private void Start()
    {
        // 各UIの初期状態を設定
        lockOnImage.enabled = false;

        warningImage.enabled = false;

        for (int i = 0; i < missileImages.Length; i++)
        {
            missileImages[i].enabled = (i < 4);
        }

        // ミサイルの残弾数を取得
        remainingMissiles = missileImages.Count(img => img.enabled);

        // ゲージのサイズを取得
        gaugeMaxSize = overHeatGauge.rectTransform.localScale;

        cursorDisplay = CursorState.Normal;
    }

    private void Update()
    {
        // ミサイルの残弾数が変わったら実行
        if (remainingMissiles != previousRemainingMissiles)
        {
            RefreshMissilesUI();
            previousRemainingMissiles = remainingMissiles;
        }

        //照準色変更
        switch (cursorDisplay)
        {
            case CursorState.Normal:
                targetCursor.DOColor(Color.green, 1.0f);
                break;
            case CursorState.TargetSerach:
                targetCursor.DOColor(Color.yellow, 1.0f);
                break;
            case CursorState.TargetLookOn:
                targetCursor.DOColor(Color.red, 1.0f);
                break;
            default:
                break;
        }
    }

    private void RefreshMissilesUI()
    {
        for (int i = 0; i < missileImages.Length; i++)
        {
            missileImages[i].enabled = (i < remainingMissiles);
        }
    }
}


/// <summary>
/// 照準の状態
/// </summary>
public enum CursorState
{
    none,//-1
    Normal,
    TargetSerach,
    TargetLookOn
}