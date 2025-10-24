//=================================================================================================
//プレイヤーの動作
//制作：鈴木
//=================================================================================================


using DG.Tweening.Core.Easing;
using JetBrains.Annotations;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    //ゲームマネージャー
    private GameManager gameManager;

    //GamePad
    private Gamepad gamePad = null;

    //ゲームパッドの入力変数
    private Vector3 input = Vector3.zero;

    [Header("プレイヤーのスピード"), Range(1, 60)]
    public float speed = 0;

    [Header("プレイヤーのマックススピード"), Range(5, 60)]
    public float maxSpeed = 0.0f;

    [Header("プレイヤーの最小スピード"), Range(1, 10)]
    public float minSpeed = 0.0f;

    [Header("旋回スピード"), Range(1, 50)]
    public float rotationSpeed = 0.0f;

    [Header("傾きの角度(ロール最大値)"), Range(0, 90)]
    public float maxRoll = 0.0f;

    [Header("傾きの角度(ピッチ最大値)"), Range(1, 90)]
    public float maxPitch = 0.0f;

    [Header("傾きの補間スピード"), Range(1, 5)]
    public float tiltSmooth = 0.0f;

    [Header("取得したキャンバスのCanvasMangerを取得")]
    public CanvasManager canvasManager = null;

    private float currentYaw = 0.0f;

    //ボタンの長押し判定用
    private float holdThreshold = 0.2f;

    //各ボタンを押し続けている間の長押し判定用変数
    private float holdTimeY = 0.0f;
    private float holdTimeB = 0.0f;

    //加減速の１フレームごとの変化量
    private float accelRate = 3.0f;

    public int playerNum = 0;

    //プレイヤーの状態
    public int playerIndex = 0;

    [Header("銃武装オブジェクト１")]
    [SerializeField] private NormalGun minigun1 = null;

    [Header("銃武装オブジェクト２")]
    [SerializeField] private NormalGun minigun2 = null;

    [Header("フレア")]
    [SerializeField] private Flare flare1 = null;

    [Header("フレア")]
    [SerializeField] private Flare flare2 = null;

    [Header("ミサイル")]
    [SerializeField] private Misairu misairus = null;

    [Header("ミサイルの残弾数")]
    [SerializeField] public int misairuCount = 0;

    [Header("プレイヤーのロックオン範囲")]
    [SerializeField] private LookOnControlle lookOn = null;

    [Header("ミサイルの格納庫")]
    [SerializeField] private WeaponHuch huch = null;

    [Header("ミサイルを発射したかのトリガー")]
    [SerializeField] private bool isFire = false;

    public enum PlayerState
    {
        Runner,
        Hunter
    }
    public PlayerState state; //{ get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //ゲームパッド割り当て
        gamePad = Singleton.instance.gamePads[playerNum];
        gameManager = Object.FindAnyObjectByType<GameManager>();

        if (gamePad == null)
        {
            Debug.LogWarning($"Player{playerNum}のGamePadが未割当です。");
        }

        //プレイヤーの状態を割り振り
        if (playerNum == Singleton.instance.playerCondition)
        {
            state = PlayerState.Runner;
        }
        else
        {
            state = PlayerState.Hunter;
        }


    }

    // Update is called once per frame
    void Update()
    {
        if (gamePad == null) return;

        if (!gameManager.gameEndFlag)
        {
            //加速
            if (gamePad.yButton.isPressed)
                HoldHandle(ref holdTimeY, +accelRate);
            else
                holdTimeY = 0.0f;

            //減速
            if (gamePad.bButton.isPressed)
                HoldHandle(ref holdTimeB, -accelRate);
            else
                holdTimeB = 0.0f;

            //機関銃操作
            if (gamePad.rightTrigger.isPressed)
            {
                minigun1.isFire = true;
                minigun2.isFire = true;
            }
            else
            {
                minigun1.isFire = false;
                minigun2.isFire = false;
            }

            //フレア操作
            if (gamePad.xButton.isPressed)
            {
                flare1.FlareSet();
                flare2.FlareSet();
            }

            //ミサイル操作
            if (gamePad.leftTrigger.isPressed)
            {
                lookOn.targetSearch = true;
            }
            else
            {
                lookOn.targetSearch = false;
            }

            if (gamePad.leftTrigger.isPressed && gamePad.rightTrigger.wasPressedThisFrame)
            {
                lookOn.targetSearch = true;

                if (!isFire)
                {
                    if (lookOn.lookOnTargetPos == null)
                    {
                        StartCoroutine(MisaillFire(false));
                    }
                    else
                    {
                        Debug.Log("LookOn");
                        StartCoroutine(MisaillFire(true));
                    }
                }

            }

        }


    }

    private void FixedUpdate()
    {
        if (gamePad == null) return;

        if (!gameManager.gameEndFlag)
        {
            //上下左右の入力を受け取る
            input = new Vector3(gamePad.leftStick.ReadValue().x,
                                gamePad.leftStick.ReadValue().y,
                                0);


        }
        //入力の値分移動
        this.gameObject.transform.position += input * Time.deltaTime * speed;

        //前進移動
        this.gameObject.transform.position += transform.forward * Time.deltaTime * speed;

        //上下角度
        float pitch = -input.y * maxPitch;

        //左右角度
        float roll = -input.x * maxRoll;

        //傾きに応じて旋回
        currentYaw += input.x * rotationSpeed * Time.deltaTime;

        //入力がないときは自動で水平に戻る
        Quaternion targetrotation = Quaternion.Euler(pitch, currentYaw, roll);

        //スムーズに補間
        transform.localRotation = Quaternion.Lerp(transform.localRotation,
                                                  targetrotation,
                                                  Time.deltaTime * tiltSmooth);
    }

    /// <summary>
    /// 加減速用メソッド
    /// </summary>
    private void HoldHandle(ref float holdTime, float accel)
    {
        holdTime += Time.deltaTime;
        //長押しされたら速度変化
        if (holdTime > holdThreshold)
        {
            //最低速度から最高速度までの間で変化
            speed = Mathf.Clamp(speed + accel * Time.deltaTime, minSpeed, maxSpeed);
        }
    }

    /// <summary>
    /// ミサイル発射コルーチン
    /// </summary>
    /// <param name="isTarget">ロックオン対象の有無</param>
    /// <returns></returns>
    private IEnumerator MisaillFire(bool isTarget)
    {
        if (misairuCount > 0)
        {
            isFire = true;
            misairuCount -= 1;
            canvasManager.remainingMissiles = misairuCount;
            Misairu nowFireMisaill = Instantiate(misairus);
            nowFireMisaill.transform.position = huch.transform.position;
            nowFireMisaill.InstanMisaill(this, transform.eulerAngles);
            if (isTarget)
            {
                nowFireMisaill.TargetSetting(lookOn.lookOnTargetPos.transform);
            }
            nowFireMisaill.MisairuFire();
            yield return new WaitForSeconds(7.0f);
            isFire = false;
        }

    }

    
}
