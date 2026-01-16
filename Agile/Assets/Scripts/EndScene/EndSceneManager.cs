//=============================================================================================
// エンドシーン管理クラス
// 制作者：鈴木
//=============================================================================================

using UnityEngine;
using UnityEngine.UI;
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

    [Header("順位のUI（1，2，3，4）")]
    [SerializeField] private TextMeshProUGUI[] rankingUI = null;

    [Header("順位を区切るフレーム")]
    [SerializeField] private Image[] rankingFrame = null;

    //タイトル遷移用確認フラグ
    private bool[] titleBackFlag = { false, false, false, false };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        // 一括でfalseに初期化
        Array.Fill(titleBackFlag, false);


        // テキスト表示
        switch (Singleton.instance.winnerNum)
        {
            // 勝者なし
            case -1:
                foreach (var ui in rankingUI)
                {
                    ui.text = "";
                }
                foreach (var image in rankingFrame)
                {
                    image.enabled = false;
                }
                winnerText.text = "No winner...";
                break;
            // 勝者表示
            case 0:
            case 1:
            case 2:
            case 3:
                UiInitialize();
                winnerText.text = $"winner {Singleton.instance.winnerNum + 1}P!";
                break;
            // 例外
            default:
                winnerText.text = "bagutta!";
                break;
        }
    }

    // Update is called once per frame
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

    /// <summary>
    /// UIを初期状態にする(勝者がいる状態を前提)
    /// </summary>
    private void UiInitialize()
    {
        // 順位表示TextMeshProに数字を割り振り
        for (int i = 0; i <= rankingUI.Length; i++)
        {
            rankingUI[i].text = $"{i + 1}";
        }
        // 枠線を表示
        foreach (var image in rankingFrame)
        {
            image.enabled = true;
        }
    }
}
