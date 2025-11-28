//=================================================================================================
//タイトルシーン管理スクリプト
//制作：鈴木
//=================================================================================================

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using DG.Tweening;

/// <summary>
/// タイトルシーンを管理するマネージャークラス
/// </summary>
public class TitleSceneManager : MonoBehaviour
{
    [Header("準備完了テキスト")]
    [SerializeField] private TextMeshProUGUI[] playerReadyText = new TextMeshProUGUI[] { };

    [Header("シーン遷移先の情報をまとめたスクリプタブルオブジェクト")]
    [SerializeField] private SceneReference scene;

    [Header("タイトルロゴのイメージ")]
    [SerializeField] private Image titleBackGroundImage = null;

    [Header("タイトルの「ボタンを押せ！」のTextMeshPro")]
    [SerializeField] private TextMeshProUGUI buttonPushInfo = null;

    //4プレイヤー全員の準備完了判定フラグ
    private bool[] startFlag = { false, false, false, false };

    // タイトルからロビーに移ったか
    private bool titleFlag = false;

    private void Start()
    {
        // 初期状態に
        buttonPushInfo.enabled = true;

        // 一括でfalseに
        Array.Fill(startFlag, false);

        // ゲームパッドを割り当てる
        AssignGamePads();

        // ロビー画面に移れる状態になるまで待機
        StartCoroutine(TitleToLobby());
    }

    // Update is called once per frame
    private void Update()
    {

        if (titleFlag)
        {
            // プレイヤーの準備完了確認処理
            for (int i = 0; i < Singleton.instance.gamePads.Length; i++)
            {
                // i番地に登録されているGamePadを受け取る
                var pad = Singleton.instance.gamePads[i];

                // 受け取ったGamePadがAボタンを押したら実行
                if (pad.aButton.isPressed && !startFlag[i])
                {
                    // シーン遷移用フラグのi番地をtrueに
                    startFlag[i] = true;
                    // 各プレイヤーに対応したテキストを更新
                    playerReadyText[i].text = "OK!";
                    // テキストにDOTweenでアニメーションをつける
                    playerReadyText[i].DOFade(0.0f, 1.5f)
                                      .SetLoops(-1, LoopType.Yoyo)
                                      .SetEase(Ease.InCirc);
                }
            }
        }


        // 以下はシーン遷移条件を満たしているかを見る
        bool allPressedFlag = true;

        for (int i = 0; i < startFlag.Length; i++)
        {
            // falseのフラグが見つかったら
            if (!startFlag[i])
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
            StartCoroutine(SceneTransition());
        }
    }

    /// <summary>
    /// ゲームパッド割り当てメソッド
    /// </summary>
    private void AssignGamePads()
    {
        // ゲームパッド登録処理
        for (int i = 0; i < Singleton.instance.gamePads.Length; i++)
        {
            if (Gamepad.all.Count > i)
            {
                // ここでゲームパッドを登録
                Singleton.instance.gamePads[i] = Gamepad.all[i];
                // 確認
                Debug.Log($"Player{i + 1}に{Gamepad.all[i].displayName}を割り当てました。");
            }
            else
            {
                Singleton.instance.gamePads[i] = null;
            }
        }
    }

    /// <summary>
    /// タイトル画面表示からロビー表示に切り替えるコルーチン
    /// </summary>
    private IEnumerator TitleToLobby()
    {
        // 誰かがボタンを押すまで待機
        yield return new WaitUntil(() =>
                            Singleton.instance.gamePads[0].aButton.isPressed ||
                            Singleton.instance.gamePads[1].aButton.isPressed ||
                            Singleton.instance.gamePads[2].aButton.isPressed ||
                            Singleton.instance.gamePads[3].aButton.isPressed
                            );

        // Imageの色を黒色に
        yield return titleBackGroundImage.DOColor(Color.black, 0.5f).WaitForCompletion();

        // 文字消す
        buttonPushInfo.enabled = false;

        // 0.5秒待機
        yield return new WaitForSeconds(0.5f);

        // Imageのアルファ値を0.5秒で0にする
        yield return titleBackGroundImage.DOFade(0, 0.5f).WaitForCompletion();

        titleFlag = true;
    }

    /// <summary>
    /// 準備完了からシーン遷移までの待機コルーチン
    /// </summary>
    private IEnumerator SceneTransition()
    {
        //1秒待機
        yield return new WaitForSeconds(0.5f);
        yield return titleBackGroundImage.DOFade(1, 0.5f).WaitForCompletion();

        // 待機後シーン遷移
        LoadScene();
    }

    /// <summary>
    /// シーン遷移メソッド
    /// </summary>
    public void LoadScene()
    {
        // 遷移先のシーン名をLoadingDataに格納
        LoadingData.NextScene = scene.SceneName;

        // 非同期読み込みシーンへ遷移
        SceneManager.LoadScene(scene.LoadSceneName);
    }
}
