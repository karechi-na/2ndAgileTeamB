//=================================================================================================
//ゲームシーン管理スクリプト
//制作：鈴木
//=================================================================================================

using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("シーン遷移先の情報を持ったスクリプタブルオブジェクト")]
    [SerializeField] private SceneReference sceneReference;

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

    //カウントダウン
    private float startCountDownTime = 0;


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

                PlayerController runnerController = null;

                foreach (var player in players)
                {
                    if (player == null) continue;

                    PlayerController playerController = player.GetComponent<PlayerController>();

                    if (playerController != null && playerController.winnerJudgeFlag)
                    {
                        runnerController = playerController;
                        break;
                    }
                }

                if (runnerController != null)
                {
                    Singleton.instance.winnerNum = (int)runnerController.userId;
                }
                else
                {
                    Singleton.instance.notWinner = true;
                }

                SceneManager.LoadScene(sceneReference.EndSceneName);
            }
            // 2桁表示に変換
            string seconds = Mathf.FloorToInt(timerSeconds).ToString("D2");
            timerText.text = timerMinutes + ":" + seconds;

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
