//=================================================================================================
//タイトルシーン管理スクリプト
//制作：鈴木
//=================================================================================================

using System;
using System.Linq;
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

    [Header("タイトルのイメージ")]
    [SerializeField] private Image titleImage = null;

    [Header("タイトルの「ボタンを押せ！」のTextMeshPro")]
    [SerializeField] private TextMeshProUGUI AbuttonInfo = null;

    [SerializeField] private TextMeshProUGUI timeCount = null;

    [SerializeField] private float timer = 0.0f;

    [SerializeField] private GameObject canvasObj = null;

    [SerializeField] private bool isFlag = false;

    //4プレイヤー全員の準備完了判定フラグ
    private bool[] startFlag = { false, false, false, false };

    // タイトルからロビーに移ったか
    private bool titleFlag = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 初期状態に
        AbuttonInfo.enabled = true;

        // 一括でfalseに
        Array.Fill(startFlag, false);

        // ゲームパッドを割り当てる
        AssignGamePads();

        // ロビー画面に移れる状態になるまで待機
        StartCoroutine(TitleToLobby());
    }

    // Update is called once per frame
    void Update()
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

                    // Console上で確認
                    Debug.Log($"Player{i + 1}です");
                }
            }
        }


        //全員準備完了で実行
        if (startFlag.All(x => x) && !isFlag)
        {
            //逃げ側のプレイヤー決定
            Singleton.instance.playerCondition = UnityEngine.Random.Range(0, 4);

            //シーン遷移
            StartCoroutine(SceneTransition());
            isFlag = true;
            Debug.Log("コルーチン開始");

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
        yield return titleImage.DOColor(Color.black, 0.5f).WaitForCompletion();

        // 文字消す
        AbuttonInfo.enabled = false;

        // 1.0秒待機
        yield return new WaitForSeconds(0.5f);

        // Imageのアルファ値を0にする
        yield return titleImage.DOFade(0, 0.5f).WaitForCompletion();

        titleFlag = true;
    }

    /// <summary>
    /// 準備完了からシーン遷移までの待機コルーチン
    /// </summary>
    private IEnumerator SceneTransition()
    {
        // シーン遷移前に画面を暗転させるのありかもね

        //1秒待機
        yield return new WaitForSeconds(1.0f);

        // 待機後シーン遷移
        LoadScene();
    }

    /// <summary>
    /// シーン遷移メソッド
    /// </summary>
    public void LoadScene()
    {
        // エラーチェック
        // スクリプタブルオブジェクトに遷移先が登録されているかチェック
        if (!string.IsNullOrEmpty(scene.SceneName))
        {
            //canvasObj.SetActive(false);
            // シーン遷移
            SceneManager.LoadSceneAsync(scene.SceneName);

            timer += 1.0f;
            timeCount.text = "" + timer;
            Debug.Log("シーン繊維開始");
        }
        // エラーを吐いた場合Consoleに表示
        else
        {
            Debug.LogWarning("シーンが設定されていません");
        }
    }
}
