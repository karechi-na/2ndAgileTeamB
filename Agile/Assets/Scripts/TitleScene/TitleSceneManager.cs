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
    
    public void LogoEnabled(bool logoEnabled)
    {
        uiBlink.LogoEnabled(logoEnabled);
    }

    public void ImageColorChange()
    {
        uiBlink.ImageColorChange();
    }

    public IEnumerator ImageFadeOut(float fadeValue)
    {
        yield return uiBlink.ImageFadeOut(fadeValue);
    }

    public void TmpEnabled(bool enabledFlag)
    {
        uiBlink.TmpEnebled(enabledFlag);
    }

    public void InstructionImageDisplay(bool displayFlag)
    {
        uiBlink.InstructionImageDisplay(displayFlag);
    }

    public void InstructionTextChange(string changeText = "")
    {
        uiBlink.InstructionTextChange(changeText);
    }

    public void PlayerBackGroundDisplay(bool displayFlag)
    {
        uiBlink.PlayerBackGroundDisplay(displayFlag);
    }

    public void PlayerNameDisplay(bool displayFlag)
    {
        uiBlink.PlayerNameDisplay(displayFlag);
    }

    public void PlayerReadyTextDisplay(bool displayFlag)
    {
        uiBlink.PlayerReadyTextDisplay(displayFlag);
    }

    public void PlayerReadyTextChange(int gamePadNumber, string changeText)
    {
        uiBlink.PlayerReadyTextChange(gamePadNumber, changeText);
    }

    public void TmpBlink(int gamePadNumber)
    {
        uiBlink.TmpBlink(gamePadNumber);
    }

}
