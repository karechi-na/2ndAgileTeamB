//=============================================================================================
// エンドシーン管理クラス
// 制作者：鈴木
//=============================================================================================

using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;
using System.Linq;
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
    void Start()
    {
        // 一括でfalseに初期化
        Array.Fill(titleBackFlag, false);

        winnerText.text = $"winner {Singleton.instance.winnerNum + 1}P!";
    }

    // Update is called once per frame
    void Update()
    {
        // タイトルに戻れる状況かチェックする
        // 各プレイヤーがAボタンを押す
        for (int i = 0; i < Singleton.instance.gamePads.Length; i++)
        {
            var pad = Singleton.instance.gamePads[i];

            if (pad.aButton.isPressed && !titleBackFlag[i])
                titleBackFlag[i] = true ;
        }

        // 全員がAボタンを押したら実行
        if (titleBackFlag.All(x => x))
        {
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
