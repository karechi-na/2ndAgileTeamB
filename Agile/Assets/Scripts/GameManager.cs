//=================================================================================================
//ゲームシーン管理スクリプト
//制作：鈴木
//=================================================================================================

using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

/// <summary>
/// ゲーム全体を見るクラス
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("シーン遷移先の情報を持ったスクリプタブルオブジェクト")]
    [SerializeField] private SceneReference sceneReference;

    [Header("勝利判定フラグスクリプト")]
    [SerializeField] private WinnerFlag winnerFlag = null;

    [Header("プレイヤーのプレハブ")]
    [SerializeField] private GameObject playerPrefab = null;

    [Header("各プレイヤーのカメラに対応させるキャンバス")]
    [SerializeField] private Canvas canvasPrefab = null;

    [Header("各プレイヤーの状態を表すキャンバス")]
    [SerializeField] private Canvas conditionCanvas = null;

    [Header("カウントダウンタイマー")]
    [SerializeField] private TextMeshProUGUI timerText = null;

    [Header("ゲーム開始カウントダウンテキスト")]
    [SerializeField] private TextMeshProUGUI startCountDownText = null;

    [Header("ゲーム終了判定用bool")]
    public bool gameEndFlag = false;

    //カウントダウンタイマー
    public float timerMinutes = 1.0f;
    public float timerSeconds = 0.0f;

    [Header("各プレイヤーの登録しておくGameObject型配列")]
    [SerializeField] private GameObject[] players = new GameObject[4];
    private PlayerController[] playerControllers;

    //カウントダウン
    private float startCountDownTime = 0;

    /// <summary>
    /// 初期化
    /// </summary>
    private void Start()
    {
       InitializeGame();
    }

    /// <summary>
    /// 更新
    /// </summary>
    private void Update()
    {
        if (!gameEndFlag)
        {
            //タイマー
            if (timerMinutes >= 0.0f && timerSeconds >= 0.0f)
            {
                timerSeconds -= Time.deltaTime;


                if (timerSeconds <= 0.0f && timerMinutes >= 0.0f)
                {
                    timerSeconds = 59.9999f;
                    timerMinutes -= 1;
                }
            }
            // タイマーが0になったら
            else
            {
                // プレイヤーの操作を不可能に
                gameEndFlag = true;

                if (winnerFlag.currentHolder != UserID.None)
                {
                    Singleton.instance.winnerNum = (int)winnerFlag.currentHolder;
                }
                else
                {
                    Singleton.instance.winnerNum = -1;
                }

                // シーン遷移
                SceneManager.LoadScene(sceneReference.EndSceneName);
            }
            // 2桁表示に変換
            string seconds = Mathf.FloorToInt(timerSeconds).ToString("D2");
            timerText.text = timerMinutes + ":" + seconds;

        }
    }

    /// <summary>
    /// プレイヤーの初期状態(おに、逃げ)設定メソッド
    /// </summary>
    private void InitializeGame()
    {
        // 各プレイヤーが持つPlayerControllerを取得
        for (int i = 0; i <= players.Length; i++)
        {
            playerControllers[i] = players[i].GetComponent<PlayerController>();
        }
        
        // タイトルから本編に移る際に決めた逃げ側が誰かを取得
        int firstHolderIndex = Singleton.instance.playerCondition;
        // 取得した数字を一致するPlayerControllerのuserIDを取得
        UserID firstHolderId = playerControllers[firstHolderIndex].userId;

        // 旗が持つ勝者が誰かの初期化をする
        winnerFlag.OnInitialize(firstHolderId);

        // 各プレイヤーのStateを設定
        foreach (var pcs in playerControllers)
        {
            if (pcs.userId == firstHolderId)
            {
                pcs.SetState(PlayerController.PlayerState.Hunter);
            }
            else
            {
                pcs.SetState(PlayerController.PlayerState.Runner);
            }
        }
    }

    private IEnumerator StartCountDown()
    {
        startCountDownTime = 3.0f;

        //カウントダウン
        while (startCountDownTime > 0.0f)
        {
            startCountDownText.text = Mathf.CeilToInt(startCountDownTime).ToString();
            yield return new WaitForSeconds(1.0f);
            startCountDownTime -= 1.0f;
        }

        //カウントダウンが0になったらStartに表示を切り替え
        startCountDownText.text = "Start!";
        yield return new WaitForSeconds(1.0f);

        //テキストを見えなくする
        startCountDownText.enabled = false;

        //プレイヤー操作可能に
        gameEndFlag = false;
    }
}
