using System.Linq;
using UnityEngine;
using UnityEngine.UI;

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
    }

    private void Update()
    {
        // ミサイルの残弾数が変わったら実行
        if (remainingMissiles != previousRemainingMissiles)
        {
            RefreshMissilesUI();
            previousRemainingMissiles = remainingMissiles;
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
