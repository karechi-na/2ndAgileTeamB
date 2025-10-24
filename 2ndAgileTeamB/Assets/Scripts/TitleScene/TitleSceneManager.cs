//=================================================================================================
//タイトルシーン管理スクリプト
//制作：鈴木
//=================================================================================================

using System;
using System.Linq;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using DG.Tweening;

public class TitleSceneManager : MonoBehaviour
{
    //4プレイヤー全員の準備完了判定フラグ
    private bool[] startFlag = { false, false, false, false };

    [Header("準備完了テキスト")]
    [SerializeField] private TextMeshProUGUI[] playerReadyText = new TextMeshProUGUI[] { };

    [SerializeField] private SceneReference scene;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AssignGamePads();
    }

    // Update is called once per frame
    void Update()
    {
        // プレイヤーの準備完了確認処理
        for (int i = 0; i < Singleton.instance.gamePads.Length; i++)
        {
            var pad = Singleton.instance.gamePads[i];

            if (pad.aButton.isPressed && !startFlag[i])
            {
                startFlag[i] = true;
                playerReadyText[i].text = "OK!";
                playerReadyText[i].DOFade(0.0f, 1.5f)
                                  .SetLoops(-1, LoopType.Yoyo)
                                  .SetEase(Ease.InCirc);
                Debug.Log($"Player{i + 1}です");
            }
        }


        //全員準備完了で実行
        if (startFlag.All(x => x))
        {
            //逃げ側のプレイヤー決定
            Singleton.instance.playerCondition = UnityEngine.Random.Range(0, 4);

            //シーン遷移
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

        LoadScene();
    }

    /// <summary>
    /// シーン遷移メソッド
    /// </summary>
    public void LoadScene()
    {
        if (!string.IsNullOrEmpty(scene.SceneName))
        {
            // 一括でfalseに
            Array.Fill(startFlag, false);

            SceneManager.LoadScene(scene.SceneName);
        }
        else
        {
            Debug.LogWarning("シーンが設定されていません");
        }
    }
}
