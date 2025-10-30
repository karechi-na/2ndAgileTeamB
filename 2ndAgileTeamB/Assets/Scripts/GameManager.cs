//=================================================================================================
//ゲームシーン管理スクリプト
//制作：鈴木
//=================================================================================================

using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering.PostProcessing;
using Kino;

public class GameManager : MonoBehaviour
{
    //プレイヤーの人数
    private readonly int PLAYER_COUNT = 4;

    // プレイヤーの状態を表示するUIのフォントサイズ
    private readonly float PLAYER_CONDITION_TEXT_FONT_SIZE = 100.0f;

    //RectTransformの各要素設定用定数
    private readonly float ANCHOR_POSITION_X = 300.0f;
    private readonly float ANCHOR_POSITION_Y = 100.0f;
    private readonly float ANCHOR_WIDTH = 500.0f;
    private readonly float ANCHOR_HEIGHT = 50.0f;
    private readonly Vector2 RECT_PIVOT = new Vector2(0.5f, 0.5f);

    // ポストプロセスの指定レイヤー
    private readonly string LAYER_NAME = "PostProcess";

    [Header("シーン遷移先の情報を持ったスクリプタブルオブジェクト")]
    [SerializeField] private SceneReference sceneReference;

    [Header("プレイヤーのプレハブ")]
    [SerializeField] private GameObject playerPrefab = null;

    [Header("各プレイヤーのカメラに対応させるキャンバス")]
    [SerializeField] private Canvas canvasPrefab = null;

    [Header("各プレイヤーのキャンバス")]
    [SerializeField] private Canvas[] canvases = new Canvas[4];

    [Header("各プレイヤーの状態を表すキャンバス")]
    [SerializeField] private Canvas conditionCanvas = null;

    [Header("カウントダウンタイマー")]
    [SerializeField] private TextMeshProUGUI timerText = null;

    [Header("ゲーム開始カウントダウンテキスト")]
    [SerializeField] private TextMeshProUGUI startCountDownText = null;

    [Header("ゲーム終了判定用bool")]
    public bool gameEndFlag = false;

    //カウントダウンタイマー
    public float timerMinutes = 3.0f;
    public float timerSeconds = 0.0f;

    // 各プレイヤーの登録しておくGameObject型配列
    private GameObject[] players = new GameObject[4];

    //カウントダウン
    private float startCountDownTime = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //各プレイヤーの生成とそれに伴うカメラ、UIの設定
        for (int i = 0; i < PLAYER_COUNT; i++)
        {
            //プレイヤーを生成
            PlayerController controller = GeneratePlayer(i);
            GameObject player = players[i];

            // 各プレイヤー対応のUIを生成
            var (playerConditionText, rect) = GeneratePlayerUI(i, player);

            // 各プレイヤー対応のカメラを生成
            var (camera, cameraManager) = GenerateCamera(i, player);
            

            //画面を４分割し割り当て
            //各カメラの位置を調整、UIの設定
            switch (i)
            {
                case 0:
                    //カメラ位置を調整
                    camera.rect = new Rect(0.0f, 0.5f, 0.5f, 0.5f);

                    //各プレイヤーの状態を表示するUIの位置とサイズを調整
                    rect.anchorMin = new Vector2(0, 1);
                    rect.anchorMax = new Vector2(0, 1);
                    rect.pivot = RECT_PIVOT;
                    rect.anchoredPosition = new Vector2(ANCHOR_POSITION_X, -ANCHOR_POSITION_Y);
                    rect.sizeDelta = new Vector2(ANCHOR_WIDTH, ANCHOR_HEIGHT);

                    cameraManager.cameraCanvas = canvases[i];

                    controller.canvasManager = canvases[i].GetComponent<CanvasManager>();
                    break;
                case 1:
                    camera.rect = new Rect(0.5f, 0.5f, 0.5f, 0.5f);

                    rect.anchorMin = new Vector2(1, 1);
                    rect.anchorMax = new Vector2(1, 1);
                    rect.pivot = RECT_PIVOT;
                    rect.anchoredPosition = new Vector2(-ANCHOR_POSITION_X, -ANCHOR_POSITION_Y);
                    rect.sizeDelta = new Vector2(ANCHOR_WIDTH, ANCHOR_HEIGHT);

                    cameraManager.cameraCanvas = canvases[i];

                    controller.canvasManager = canvases[i].GetComponent<CanvasManager>();
                    break;
                case 2:
                    camera.rect = new Rect(0.0f, 0.0f, 0.5f, 0.5f);

                    rect.anchorMin = new Vector2(0, 0.5f);
                    rect.anchorMax = new Vector2(0, 0.5f);
                    rect.pivot = RECT_PIVOT;
                    rect.anchoredPosition = new Vector2(ANCHOR_POSITION_X, -ANCHOR_POSITION_Y);
                    rect.sizeDelta = new Vector2(ANCHOR_WIDTH, ANCHOR_HEIGHT);

                    cameraManager.cameraCanvas = canvases[i];

                    controller.canvasManager = canvases[i].GetComponent<CanvasManager>();
                    break;
                case 3:
                    camera.rect = new Rect(0.5f, 0.0f, 0.5f, 0.5f);

                    rect.anchorMin = new Vector2(1, 0.5f);
                    rect.anchorMax = new Vector2(1, 0.5f);
                    rect.pivot = RECT_PIVOT;
                    rect.anchoredPosition = new Vector2(-ANCHOR_POSITION_X, -ANCHOR_POSITION_Y);
                    rect.sizeDelta = new Vector2(ANCHOR_WIDTH, ANCHOR_HEIGHT);

                    cameraManager.cameraCanvas = canvases[i];

                    controller.canvasManager = canvases[i].GetComponent<CanvasManager>();
                    break;
            }
            players[i] = player;
        }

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
                    if (pc != null && pc.playerIndex == (int)PlayerController.PlayerState.Runner)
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
            timerText.text = timerMinutes + ":" + Mathf.FloorToInt(timerSeconds);

        }
    }

    /// <summary>
    /// プレイヤー生成メソッド
    /// </summary>
    private PlayerController GeneratePlayer(int index)
    {
        // 生成
        GameObject player = Instantiate(playerPrefab);

        // プレイヤーのヒエラルキー上の名前を設定
        player.name = $"Player{index + 1}P";

        // PlayerControllerを取得
        PlayerController controller = player.GetComponent<PlayerController>();

        // nullでなければプレイヤー割り振り
        if (controller != null)
        {
            controller.playerNum = index;
        }

        // プレイヤーを格納するGameObject配列に登録
        players[index] = player;

        // PlayerControllerを返す
        return controller;
    }

    /// <summary>
    /// 各プレイヤーのUI生成
    /// 返り値はTextMeshProUGUI、RectTransformのタプル型
    /// </summary>
    private (TextMeshProUGUI text, RectTransform rect) GeneratePlayerUI(int index, GameObject player)
    {
        //各プレイヤーの状態を表示するTextMeshProを生成
        GameObject textObj = new GameObject($"{index + 1}PPlayerConditionText", typeof(TextMeshProUGUI));

        //キャンバスの子に
        textObj.transform.SetParent(conditionCanvas.transform, false);

        // TextMeshProを取得
        TextMeshProUGUI playerConditionText = textObj.GetComponent<TextMeshProUGUI>();

        //フォントサイズを調整
        playerConditionText.fontSize = PLAYER_CONDITION_TEXT_FONT_SIZE;

        //テキスト枠内の表示位置調整
        playerConditionText.alignment = TextAlignmentOptions.Midline;

        //生成したTextMeshProのRectTransformを取得
        RectTransform rect = textObj.GetComponent<RectTransform>();

        //プレイヤーの状態を表示するUI管理スクリプトを取得し生成したTextMeshProにアタッチ
        PlayerConditionDisplay playerConditionDisplay = textObj.AddComponent<PlayerConditionDisplay>();

        //PlayerConditionDisplayのplayer用変数に生成したplayerPrefabを代入
        playerConditionDisplay.player = player;

        // タプル型を返す
        return (playerConditionText, rect);
    }

    /// <summary>
    /// カメラ生成メソッド
    /// 返り値はCamera、CameraManagerのタプル型
    /// </summary>
    private (Camera camera, CameraManager cameraManager) GenerateCamera(int index, GameObject player)
    {
        //カメラを生成
        GameObject cameraObj = new GameObject($"Camera{index + 1}P");
        Camera camera = cameraObj.AddComponent<Camera>();

        // カメラの基本設定
        camera.allowHDR = true;
        camera.allowMSAA = false;
        camera.clearFlags = CameraClearFlags.Skybox;

        //Cameraに追従用スクリプトをアタッチ
        CameraManager cameraManager = cameraObj.AddComponent<CameraManager>();

        //playerの座標を参照
        cameraManager.SetPlayer(player.transform);

        // KinoBloomをアタッチ
        var bloom = camera.gameObject.AddComponent<Kino.Bloom>();

        // KinoBloomの初期化
        bloom.thresholdGamma = 1.0f;       // 光らせる明るさの閾値
        bloom.intensity = 1.0f;            // 発光の強さ
        bloom.softKnee = 0.7f;             // 滑らかさ
        bloom.radius = 2.0f;               // 光の拡散範囲
        bloom.antiFlicker = true;          // 点滅防止

        // タプル型で返す
        return (camera, cameraManager);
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
