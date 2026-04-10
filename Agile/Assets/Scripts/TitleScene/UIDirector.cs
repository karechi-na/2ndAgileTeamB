//===================================================================
// 担当：スズキ
//===================================================================

using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Collections;
using UnityEngine.SceneManagement;

public class UIDirector : MonoBehaviour
{
    private enum DisplayState
    {
        [Tooltip("操作説明外の時")] game,
        [Tooltip("操作説明表示中")] instruction
    }
    private DisplayState displayState = DisplayState.game;

    [Header("シーン遷移先の情報をまとめたスクリプタブルオブジェクト")]
    [SerializeField] private SceneReference sceneRef = null;

    private bool[] startFlag = { false, false, false, false };

    private bool titleFlag = false;

    private void Start()
    {
        TitleSceneManager.Instance.TmpEnabled(true);
        TitleSceneManager.Instance.InstructionImageDisplay(false);
        TitleSceneManager.Instance.InstructionTextChange();

        Array.Fill(startFlag, false);

        // ゲームパッドを割り当てる
        AssignGamePads();

        // ロビー画面に移れる状態になるまで待機
        StartCoroutine(TitleToLobby());
    }

    private void Update()
    {
        // シーンの状態で処理が変わる
        if (displayState == DisplayState.game)
        {
            #region 操作説明の画像表示状態に切り替える処理
            TitleSceneManager.Instance.InstructionTextChange("Ybutton : Instruction");

            if (Singleton.instance.gamePads[0].yButton.isPressed ||
                Singleton.instance.gamePads[1].yButton.isPressed ||
                Singleton.instance.gamePads[2].yButton.isPressed ||
                Singleton.instance.gamePads[3].yButton.isPressed)
            {
                displayState = DisplayState.instruction;
            }
            #endregion

            #region シーン切り替えに関する処理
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
                        TitleSceneManager.Instance.PlayerReadyTextChange(i, "OK");
                        // テキストにDOTweenでアニメーションをつける
                        TitleSceneManager.Instance.TmpBlink(i);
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
            #endregion
        }
        else if (displayState == DisplayState.instruction)
        {
            TitleSceneManager.Instance.InstructionImageDisplay(true);
            TitleSceneManager.Instance.InstructionTextChange("Bbutton : Close");

            if (Singleton.instance.gamePads[0].bButton.isPressed ||
                Singleton.instance.gamePads[1].bButton.isPressed ||
                Singleton.instance.gamePads[2].bButton.isPressed ||
                Singleton.instance.gamePads[3].bButton.isPressed)
            {
                TitleSceneManager.Instance.InstructionImageDisplay(false);
                displayState = DisplayState.game;
            }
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
        TitleSceneManager.Instance.ImageColorChange();
        yield return TitleSceneManager.Instance.ImageFadeOut(1.0f);
        TitleSceneManager.Instance.PlayerBackGroundDisplay(true);
        TitleSceneManager.Instance.PlayerNameDisplay(true);
        TitleSceneManager.Instance.PlayerReadyTextDisplay(true);

        // 文字消す
        TitleSceneManager.Instance.TmpEnabled(false);
        TitleSceneManager.Instance.LogoEnabled(false);

        // 0.5秒待機
        yield return new WaitForSeconds(0.5f);

        // Imageのアルファ値を0.5秒で0にする
        yield return TitleSceneManager.Instance.ImageFadeOut(0.0f);

        titleFlag = true;
    }

    /// <summary>
    /// 準備完了からシーン遷移までの待機コルーチン
    /// </summary>
    private IEnumerator SceneTransition()
    {
        //1秒待機
        yield return new WaitForSeconds(0.5f);
        yield return TitleSceneManager.Instance.ImageFadeOut(1.0f);

        // 待機後シーン遷移
        LoadScene();
    }

    /// <summary>
    /// シーン遷移メソッド
    /// </summary>
    public void LoadScene()
    {
        // 遷移先のシーン名をLoadingDataに格納
        LoadingData.NextScene = sceneRef.SceneName;

        // 非同期読み込みシーンへ遷移
        SceneManager.LoadScene(sceneRef.LoadSceneName);
    }
}
