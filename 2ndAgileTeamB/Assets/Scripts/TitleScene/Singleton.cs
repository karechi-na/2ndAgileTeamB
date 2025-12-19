//=================================================================================================
//コントローラー等シーンを跨いで使いたいものの管理用Singleton
//制作：鈴木
//=================================================================================================


using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Singetonクラス
/// </summary>
public class Singleton : MonoBehaviour
{
    public static Singleton instance;

    // コントローラー4つを管理するGamePad型配列
    public Gamepad[] gamePads = new Gamepad[4];

    //スタート時の逃げ側のプレイヤー決定用スクリプト
    public int playerCondition = 0;

    // 最後に逃げ側だった人を保持する変数
    public int winnerNum = 0;

    // 勝利者がいないときに立つフラグ
    public bool notWinner = false;

    //生成したオブジェクトのゴミ箱
    public GameObject dustBox = null;

    //ゴミ箱の中身の数
    public int dustIndex = 0;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;

            DontDestroyOnLoad(gameObject);

            // GamePadの再登録
            GamePadReRegistration();

            // イベント登録
            InputSystem.onDeviceChange += OnDeviceChange;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        // イベント解除(メモリーリーク防止)
        InputSystem.onDeviceChange -= OnDeviceChange;
    }

    /// <summary>
    /// ゲームパッドの接続・切断時に呼ばれるイベント
    /// </summary>
    private void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {
        // イベント発火原因をGamepadのみに指定
        if (device is Gamepad)
        {
            Debug.Log($"Gamepad change detected: {device.displayName},Type: {change}");
            // 再登録
            GamePadReRegistration();
        }
    }

    /// <summary>
    /// GamePad再登録用メソッド
    /// </summary>
    private void GamePadReRegistration()
    {
        for (int i = 0; i < gamePads.Length; i++)
        {
            if (Gamepad.all.Count > i)
            {
                gamePads[i] = Gamepad.all[i];
            }
            else
            {
                gamePads[i] = null;
            }
        }
    }
}