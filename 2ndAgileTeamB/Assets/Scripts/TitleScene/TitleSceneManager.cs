//=================================================================================================
//タイトルシーン管理スクリプト
//制作：鈴木
//=================================================================================================

using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

public class TitleSceneManager : MonoBehaviour
{
    //Aボタンを押した時に増える
    private int startCount = 0;

    //4プレイヤー全員の準備完了判定フラグ
    private bool[] startFlag = { false, false, false, false };

    [Header("準備完了テキスト")]
    [SerializeField] private TextMeshProUGUI[] playerReadyText = new TextMeshProUGUI[] { };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AssignGamePads();

        //準備完了テキスト一括無効化
        playerReadyText.ToList().ForEach(t => t.enabled = false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Singleton.instance.gamePads[0].aButton.isPressed)
        {
            if (!startFlag[0])
            {
                startFlag[0] = true;
                playerReadyText[0].enabled = true;
                playerReadyText[0].text = "1P\nReady!";
                Debug.Log("Player1です");
            }
        }
        if (Singleton.instance.gamePads[1].aButton.isPressed)
        {
            if (!startFlag[1])
            {
                startFlag[1] = true;
                playerReadyText[1].enabled = true;
                playerReadyText[1].text = "2P\nReady!";
                Debug.Log("Player2です");
            }
        }
        if (Singleton.instance.gamePads[2].aButton.isPressed)
        {
            if (!startFlag[2])
            {
                startFlag[2] = true;
                playerReadyText[2].enabled = true;
                playerReadyText[2].text = "3P\nReady!";
                Debug.Log("Player3です");
            }
        }
        if (Singleton.instance.gamePads[3].aButton.isPressed)
        {
            if (!startFlag[3])
            {
                startFlag[3] = true;
                playerReadyText[3].enabled = true;
                playerReadyText[3].text = "4P\nReady!";
                Debug.Log("Player4です");
            }
        }

        //全員準備完了で実行
        if (startFlag.All(x => x))
        {
            Singleton.instance.playerCondition = Random.Range(0, 4);

            StartCoroutine(SceneTransition());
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

    /// <summary>
    /// 準備完了からシーン遷移までの待機コルーチン
    /// </summary>
    private IEnumerator SceneTransition()
    {
        //1秒待機
        yield return new WaitForSeconds(1.0f);

        SceneManager.LoadScene("SampleScene");
    }
}
