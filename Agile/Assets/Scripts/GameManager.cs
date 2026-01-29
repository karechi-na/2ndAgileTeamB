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
    public float totalTime = 180.0f;

    [Header("各プレイヤーの登録しておくGameObject型配列")]
    [SerializeField] private GameObject[] players = new GameObject[4];
    private PlayerController[] playerControllers;

    //カウントダウン
    private float startCountDownTime = 0;

    /// <summary>
    /// 初期化
    /// </summary>
    private void OnEnable()
    {
       InitializeGame();
    }

    /// <summary>
    /// 更新
    /// </summary>
    private void Update()
    {
        if (gameEndFlag) return;

        totalTime -= Time.deltaTime;

        if (totalTime <= 0.0f)
        {
            EndGame();
            return;
        }

        int minutes = Mathf.FloorToInt(totalTime / 60.0f);
        int seconds = Mathf.FloorToInt(totalTime % 60.0f);

        timerText.text = $"{minutes} : {seconds}";

    }

    /// <summary>
    /// プレイヤーの初期状態(おに、逃げ)設定メソッド
    /// </summary>
    private void InitializeGame()
    {
        // 各プレイヤーが持つPlayerControllerを取得
        //for (int i = 0; i < players.Length; i++)
        //{
        //    playerControllers[i] = players[i].GetComponent<PlayerController>();
        //}

        playerControllers = new PlayerController[players.Length];
        int i = 0;
        foreach (var player in players)
        {
            playerControllers[i] = player.GetComponent<PlayerController>();
            i++;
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
                pcs.SetState(PlayerController.PlayerState.Runner);
            }
            else
            {
                pcs.SetState(PlayerController.PlayerState.Hunter);
            }
        }
    }

    private void EndGame()
    {
        gameEndFlag = true;

        Singleton.instance.winnerNum =
            winnerFlag.currentHolder != UserID.None
            ? (int)winnerFlag.currentHolder : -1;

        SceneManager.LoadScene(sceneReference.EndSceneName);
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
