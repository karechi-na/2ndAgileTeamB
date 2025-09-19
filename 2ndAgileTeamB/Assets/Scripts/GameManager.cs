//=================================================================================================
//ゲームシーン管理スクリプト
//制作：鈴木
//=================================================================================================

using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("プレイヤーのプレハブ")]
    [SerializeField] private GameObject playerPrefab = null;

    [Header("カウントダウンタイマー")]
    [SerializeField] private TextMeshProUGUI timerText = null;

    //カウントダウンタイマー
    public float timerMinutes = 3.0f;
    public float timerSeconds = 0.0f;

    [Header("ゲーム終了判定用bool")]
    public bool gameEndFlag = false;

    [Header("ゲーム開始カウントダウンテキスト")]
    [SerializeField] private TextMeshProUGUI startCountDownText = null;

    //カウントダウン
    private float startCountDownTime = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 4; i++)
        {
            //プレイヤーを生成
            GameObject player = Instantiate(playerPrefab);
            player.name = $"Player{i + 1}P";

            PlayerController controller = player.GetComponent<PlayerController>();
            if (controller != null)
            {
                controller.playerNum = i;
            }

            //カメラを生成
            GameObject cameraObj = new GameObject($"Camera{i + 1}P");
            Camera camera = cameraObj.AddComponent<Camera>();
            CameraManager cameraManager = cameraObj.AddComponent<CameraManager>();
            cameraManager.SetPlayer(player.transform);

            //カメラを各プレイヤーの子オブジェクトにする
            //cameraObj.transform.SetParent(player.transform);
            //cameraObj.transform.localPosition = new Vector3(0, 3, -10);
            //cameraObj.transform.localRotation = Quaternion.identity;

            //画面を４分割し割り当て
            switch (i)
            {
                case 0:
                    camera.rect = new Rect(0.0f, 0.5f, 0.5f, 0.5f);
                    break;
                case 1:
                    camera.rect = new Rect(0.5f, 0.5f, 0.5f, 0.5f);
                    break;
                case 2:
                    camera.rect = new Rect(0.0f, 0.0f, 0.5f, 0.5f);
                    
                    break;
                case 3:
                    camera.rect = new Rect(0.5f, 0.0f, 0.5f, 0.5f);
                    break;
            }
        }

        gameEndFlag = true;
        //カウントダウンコルーチン開始
        StartCoroutine(StartCountDown());
    }

    // Update is called once per frame
    void Update()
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
        }
        timerText.text = timerMinutes + ":" + Mathf.FloorToInt(timerSeconds);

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
