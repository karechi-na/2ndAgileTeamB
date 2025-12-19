//=============================================================================================
// エンドシーン管理クラス
// 制作者：鈴木
//=============================================================================================

using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;
using System.Collections;

/// <summary>
/// エンドシーン管理クラス
/// </summary>
public class EndSceneManager : MonoBehaviour
{
    [Header("シーン遷移先取得用変数")]
    [SerializeField] private SceneReference sceneReference = null;

    [Header("勝利者が誰か表示するTextMeshPro")]
    [SerializeField] private TextMeshProUGUI winnerText = null;

    //タイトル遷移用確認フラグ
    private bool[] titleBackFlag = { false, false, false, false };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        // 一括でfalseに初期化
        Array.Fill(titleBackFlag, false);

        if (!Singleton.instance.notWinner)
        {
            winnerText.text = $"winner {Singleton.instance.winnerNum + 1}P!";
        }
        else
        {
            winnerText.text = "勝者なし！";
        }
    }

    private void Update()
    {
        // タイトルに戻れる状況かチェックする
        // 各プレイヤーがAボタンを押す
        for (int i = 0; i < Singleton.instance.gamePads.Length; i++)
        {
            var pad = Singleton.instance.gamePads[i];

            if (pad.aButton.isPressed && !titleBackFlag[i])
                titleBackFlag[i] = true;
        }


        // 以下はシーン遷移条件を満たしているかを見る
        bool allPressedFlag = true;

        for (int i = 0; i < titleBackFlag.Length; i++)
        {
            // falseのフラグが見つかったら
            if (!titleBackFlag[i])
            {
                // 遷移条件のフラグをfalseにして遷移できないようにしてforから抜ける
                allPressedFlag = false;
                break;
            }
        }
        // 条件を満たしたら遷移
        if (allPressedFlag)
        {
            //逃げ側のプレイヤー決定
            Singleton.instance.playerCondition = UnityEngine.Random.Range(0, 4);

            //シーン遷移
            StartCoroutine(LoadScene());
        }
    }

    /// <summary>
    /// シーン遷移用コルーチン
    /// </summary>
    private IEnumerator LoadScene()
    {
        // 1秒待機
        yield return new WaitForSeconds(1.0f);

        // シーン切り替え
        SceneManager.LoadScene(sceneReference.TitleSceneName);
    }
}
