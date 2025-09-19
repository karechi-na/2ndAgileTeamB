//=================================================================================================
//タイトルシーン管理スクリプト
//制作：鈴木
//=================================================================================================

using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class TitleSceneManager : MonoBehaviour
{
    //Aボタンを押した時に増える
    private int startCount = 0;

    private bool[] startFlag = { false, false, false, false };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AssignGamePads();
    }

    // Update is called once per frame
    void Update()
    {
        if (Singleton.instance.gamePads[0].aButton.isPressed)
        {
            if (!startFlag[0])
            {
                startFlag[0] = true;
                Debug.Log("Player1です");
            }
        }
        if (Singleton.instance.gamePads[1].aButton.isPressed)
        {
            if (!startFlag[1])
            {
                startFlag[1] = true;
                Debug.Log("Player2です");
            }
        }
        if (Singleton.instance.gamePads[2].aButton.isPressed)
        {
            if (!startFlag[2])
            {
                startFlag[2] = true;
                Debug.Log("Player3です");
            }
        }
        if (Singleton.instance.gamePads[3].aButton.isPressed)
        {
            if (!startFlag[3])
            {
                startFlag[3] = true;
                Debug.Log("Player4です");
            }
        }

        if (startFlag.All(x => x))
        {
            SceneManager.LoadScene("SampleScene");
        }

    }

    /// <summary>
    /// ゲームパッド割り当てメソッド
    /// </summary>
    private void AssignGamePads()
    {
        for (int i = 0; i < Singleton.instance.gamePads.Length; i++)
        {
            if (Gamepad.all.Count > i)
            {
                Singleton.instance.gamePads[i] = Gamepad.all[i];
                Debug.Log($"Player{i + 1}に{Gamepad.all[i].displayName}を割り当てました。");
            }
            else
            {
                Singleton.instance.gamePads[i] = null;
            }
        }
    }
}
