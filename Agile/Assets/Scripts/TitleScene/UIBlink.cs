using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using DG.Tweening;

public class UIBlink : MonoBehaviour
{
    // 画像の切り替え秒数
    private const float IMAGE_CHANGE_SECONDS = 0.5f;

    [Header("タイトルの背景イメージ")]
    [SerializeField] private Image titleBackGroundImage = null;

    [Header("タイトルのボタンを押して待機画面に移るまでのTMP")]
    [SerializeField] private TextMeshProUGUI buttonPushInfo = null;

    [Header("操作説明の画像")]
    [SerializeField] private Image instructionImage = null;

    [Header("操作説明の画像を非表示にする説明テキスト")]
    [SerializeField] private TextMeshProUGUI instructionImageClose = null;

    [Header("各プレイヤーの準備完了かを表示するTMP")]
    [SerializeField] private TextMeshProUGUI[] playerReadyText = null;

    /// <summary>
    /// TMPの表示状態切り替えメソッド
    /// </summary>
    /// <param name="enabledFlag">表示状況切り替えbool値</param>
    public void TmpEnebled(bool enabledFlag)
    {
        buttonPushInfo.enabled = enabledFlag;
    }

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
    /// 画像の色を変更するメソッド
    /// </summary>
    public IEnumerator ImageColorChange(float changeSeconds = IMAGE_CHANGE_SECONDS)
    {
        yield return titleBackGroundImage.DOColor(Color.black, changeSeconds).WaitForCompletion();
    }

    /// <summary>
    /// 画像を非表示にフェードアウトしていくメソッド
    /// </summary>
    public IEnumerator ImageFadeOut(float fadeValue, float changeSeconds = IMAGE_CHANGE_SECONDS)
    {
        yield return titleBackGroundImage.DOFade(fadeValue, changeSeconds).WaitForCompletion();
    }
}
