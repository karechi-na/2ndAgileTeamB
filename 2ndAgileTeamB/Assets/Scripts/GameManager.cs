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
    // ポストプロセスの指定レイヤー
    private readonly string LAYER_NAME = "PostProcess";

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


    void Start()
    {
        //gameEndFlag = true;
        //カウントダウンコルーチン開始
        //StartCoroutine(StartCountDown());
    }

    // Update is called once per frame
    void Update()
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
            else
            {
                gameEndFlag = true;

                //最後の逃走者を見つける
                PlayerController runnerPlayer = null;

                foreach (var player in players)
                {
                    if (player == null) continue;

                    PlayerController pc = player.GetComponent<PlayerController>();
                    if (pc != null && pc.state == PlayerController.PlayerState.Runner)
                    {
                        runnerPlayer = pc;
                        break;
                    }
                }

                //シーン遷移後に勝者が誰か表示するためにSingletonに勝者の番号を渡す
                if (runnerPlayer != null)
                {
                    Singleton.instance.winnerNum = runnerPlayer.playerNum;
                    Debug.Log($"勝者{runnerPlayer.playerNum + 1}P！");

                    SceneManager.LoadScene(sceneReference.EndSceneName);
                }
                else
                {
                    Debug.LogWarning("勝者がいませんでした！");
                }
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
