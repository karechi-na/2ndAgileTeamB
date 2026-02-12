//=================================================================================================
//タイトルシーン管理スクリプト
//制作：鈴木
//=================================================================================================

using System.Collections;
using UnityEngine;

/// <summary>
/// タイトルシーンを管理するマネージャークラス
/// </summary>
public class TitleSceneManager : SingletonMonobehaviour<TitleSceneManager>
{
    [Header("UI関係を扱うクラス")]
    [SerializeField] private UIBlink uiBlink = null;
    
    public void TmpEnabled(bool enabledFlag)
    {
        uiBlink.TmpEnebled(enabledFlag);
    }

    public void TextChange(int gamePadNumber, string changeText)
    {
        uiBlink.PlayerReadyTextChange(gamePadNumber, changeText);
    }

    public void TmpBlink(int gamePadNumber)
    {
        uiBlink.TmpBlink(gamePadNumber);
    }

    public void InstructionImageDisplay(bool displayFlag)
    {
        uiBlink.InstructionImageDisplay(displayFlag);
    }

    public void InstructionTextChange(string changeText = "")
    {
        uiBlink.InstructionTextChange(changeText);
    }

    public IEnumerator ImageColorChange()
    {
        yield return uiBlink.ImageColorChange();
    }

    public IEnumerator ImageFadeOut(float fadeValue)
    {
        yield return uiBlink.ImageFadeOut(fadeValue);
    }
}
