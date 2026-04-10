//===================================================================
// 担当：スズキ
//===================================================================

using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using DG.Tweening;

public class UIBlink : MonoBehaviour
{
    // 画像の切り替え秒数
    private const float IMAGE_CHANGE_SECONDS = 0.5f;

    private readonly Color black = new Color(0.1f, 0.1f, 0.1f, 0.0f);

    [Header("タイトルのロゴ")]
    [SerializeField] private Image titleLogo = null;

    [Header("タイトルの背景イメージ")]
    [SerializeField] private Image titleBackGroundImage = null;

    [Header("タイトルの、ボタンを押して待機画面に移るまでのTMP")]
    [SerializeField] private TextMeshProUGUI buttonPushInfo = null;

    [Header("操作説明の画像")]
    [SerializeField] private Image instructionImage = null;

    [Header("操作説明の画像を非表示にする説明テキスト")]
    [SerializeField] private TextMeshProUGUI instructionImageClose = null;

    [Header("プレイヤーの背景(4色のイメージ)")]
    [SerializeField] private Image[] playerBackGround = null;

    [Header("プレイヤー名（〇P）")]
    [SerializeField] private TextMeshProUGUI[] playerName = null;

    [Header("各プレイヤーの準備完了かを表示するTMP")]
    [SerializeField] private TextMeshProUGUI[] playerReadyText = null;

    /// <summary>
    /// ロゴの表示切り替えメソッド
    /// </summary>
    public void LogoEnabled(bool logoEnabledFlag)
    {
        titleLogo.enabled = logoEnabledFlag;
    }

    /// <summary>
    /// 画像の色を変更するメソッド
    /// </summary>
    public void ImageColorChange()
    {
        titleBackGroundImage.color = black;
    }

    /// <summary>
    /// 画像を非表示にフェードアウトしていくメソッド
    /// </summary>
    public IEnumerator ImageFadeOut(float fadeValue, float changeSeconds = IMAGE_CHANGE_SECONDS)
    {
        yield return titleBackGroundImage
            .DOFade(fadeValue, changeSeconds)
            .WaitForCompletion();
    }

    /// <summary>
    /// TMPの表示状態切り替えメソッド
    /// </summary>
    /// <param name="enabledFlag">表示状況切り替えbool値</param>
    public void TmpEnebled(bool enabledFlag)
    {
        buttonPushInfo.enabled = enabledFlag;
    }

    /// <summary>
    /// 操作説明の画像の表示切り替えをするメソッド
    /// </summary>
    public void InstructionImageDisplay(bool displayFlag)
    {
        instructionImage.enabled = displayFlag;
    }

    /// <summary>
    /// 画面右下のテキストを変更するメソッド
    /// </summary>
    public void InstructionTextChange(string changeText)
    {
        instructionImageClose.text = changeText;
    }

    /// <summary>
    /// プレイヤーの背景Image(各4色)の表示切替
    /// </summary>
    public void PlayerBackGroundDisplay(bool displayFlag)
    {
        for (int i = 0; i < playerBackGround.Length; i++)
        {
            playerBackGround[i].enabled = displayFlag;
        }
    }

    /// <summary>
    /// プレイヤーの名前（〇P）を表示切り替えするメソッド
    /// </summary>
    /// <param name="playerNumber"></param>
    /// <param name="displayFlag"></param>
    public void PlayerNameDisplay(bool displayFlag)
    {
        for (int i = 0; i < playerName.Length; i++)
        {
            playerName[i].enabled = displayFlag;
        }
    }

    public void PlayerReadyTextDisplay(bool displayFlag)
    {
        for (int i = 0; i < playerReadyText.Length; i++)
        {
            playerReadyText[i].enabled = displayFlag;
        }
    }

    /// <summary>
    /// プレイヤーの準備状態を表示するTMPのテキストを切り替えるメソッド
    /// </summary>
    public void PlayerReadyTextChange(int gamePadNumber, string changeText)
    {
        playerReadyText[gamePadNumber].text = changeText;
    }

    /// <summary>
    /// 準備完了のテキストを点滅させるメソッド
    /// </summary>
    /// <param name="gamepadNumber">点滅させるテキストの配列番号</param>
    public void TmpBlink(int gamepadNumber)
    {
        playerReadyText[gamepadNumber].DOFade(0.0f, 1.5f)
                                      .SetLoops(-1, LoopType.Yoyo)
                                      .SetEase(Ease.InCirc);
    }
}
