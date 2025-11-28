//=================================================================================================
//プレイヤーの動作
//制作：鈴木
//=================================================================================================


using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤー番号のenum
/// </summary>
public enum UserID:int 
{
    [Tooltip("何も設定されていない状態")]None = -1,
    [Tooltip("右上")] UserID_1 = 0,
    [Tooltip("左上")] UserID_2,
    [Tooltip("右下")] UserID_3,
    [Tooltip("左下")] UserID_4
}

public class PlayerController : MonoBehaviour
{
    //ゲームマネージャー
    private GameManager gameManager;

    //GamePad
    private Gamepad gamePad = null;

    //ゲームパッドの入力変数
    private Vector3 input = Vector3.zero;

    [Header("プレイヤーのスピード"), Range(60, 120)]
    public float speed = 0;

    [Header("プレイヤーのマックススピード"), Range(5, 120)]
    public float maxSpeed = 0.0f;

    [Header("プレイヤーの最小スピード"), Range(1, 60)]
    public float minSpeed = 0.0f;

    [Header("旋回スピード")]
    public float rotationSpeed = 0.0f;

    [Header("傾きの角度(ロール最大値)"), Range(0, 90)]
    public float maxRoll = 0.0f;

    [Header("傾きの角度(ピッチ最大値)"), Range(1, 90)]
    public float maxPitch = 0.0f;

    [Header("傾きの補間スピード")]
    public float tiltSmooth = 0.0f;

    [Header("取得したキャンバスのCanvasMangerを取得")]
    public CanvasManager canvasManager = null;

    private float currentYaw = 0.0f;

    private Quaternion yawQuat = Quaternion.identity;

    public Transform yawPivot = null;
    public Transform tiltPivot = null;

    //ボタンの長押し判定用
    private float holdThreshold = 0.2f;

    //各ボタンを押し続けている間の長押し判定用変数
    private float holdTimeY = 0.0f;
    private float holdTimeB = 0.0f;

    //加減速の１フレームごとの変化量
    private float accelRate = 30.0f;

    public UserID userId = UserID.None;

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

    [Header("スキャンを受けた際に発行するオブジェクト")]
    [SerializeField] private GameObject scanLightObject = null;

    [Header("スキャン可能回数")]
    [SerializeField] private int scanCount = 0;

    [Header("スキャンオブジェクト")]
    [SerializeField] private ScanController scanController = null;

    [Header("索敵範囲")]
    [SerializeField] private Vector3 searchSize = Vector3.zero;


    /// <summary>
    /// プレイヤーの状態(鬼か逃走者か)
    /// </summary>
    public enum PlayerState
    {
        Runner,
        Hunter
    }
    public PlayerState state;

    void Start()
    {
        //ゲームパッド割り当て
        gamePad = Singleton.instance.gamePads[(int)userId];
        gameManager = Object.FindAnyObjectByType<GameManager>();

        if (gamePad == null)
            Debug.LogWarning($"Player{userId}のGamePadが未割当です。");

        //プレイヤーの状態を割り振り
        if ((int)userId == Singleton.instance.playerCondition)
            state = PlayerState.Runner;
        else
            state = PlayerState.Hunter;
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
                lookOn.isTargetSearch = true;
                lookOn.eyeCollider.size = searchSize;
                lookOn.eyeCollider.center = new Vector3(0.0f, 0.0f, 125.0f);
            }
            else
            {
                lookOn.isTargetSearch = false;
                lookOn.eyeCollider.center = Vector3.zero;
                lookOn.eyeCollider.size = Vector3.one;
            }

            if (gamePad.leftTrigger.isPressed && gamePad.rightTrigger.wasPressedThisFrame)
            {
                lookOn.isTargetSearch = true;

                if (!isFire)
                {
                    if (lookOn.lookOnTarget == null)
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

            if (gamePad.aButton.wasPressedThisFrame && scanCount > 0)
            {
                ScanController scanObject = Instantiate(scanController);
                scanObject.transform.position = transform.position;
                scanObject.ScanObjectSpwan(this);
                scanCount--;
            }

        }


    }

    private void FixedUpdate()
    {
        if (gamePad == null) return;

        if (!gameManager.gameEndFlag)
            //上下左右の入力を受け取る
            input = new Vector3(gamePad.leftStick.ReadValue().x,
                                gamePad.leftStick.ReadValue().y,
                                0.0f);

        float yawDelta = input.x * rotationSpeed * Time.deltaTime;
        yawQuat = Quaternion.AngleAxis(yawDelta, Vector3.up) * yawQuat;

        yawPivot.localRotation = yawQuat;

        ////前進移動
        //this.gameObject.transform.position += (input + transform.forward) * Time.deltaTime * speed;

        //上下角度
        float pitch = -input.y * maxPitch;

        //左右角度
        float roll = -input.x * maxRoll;

        Quaternion tilt = Quaternion.Euler(pitch, 0.0f, roll);

        tiltPivot.localRotation = Quaternion.Slerp(
            tiltPivot.localRotation,
            tilt, Time.deltaTime * tiltSmooth
            );

        yawPivot.position += tiltPivot.forward * (speed * Time.deltaTime);

        //float yawDelta = input.x * rotationSpeed * Time.deltaTime;

        //yawQuat = Quaternion.AngleAxis(yawDelta, Vector3.up) * yawQuat;

        //Quaternion tilt = Quaternion.Euler(pitch, 0.0f, roll);

        //Quaternion target = yawQuat * tilt;


        ////スムーズに補間
        //transform.localRotation = Quaternion.Slerp(transform.localRotation,
        //                                           target,
        //                                           Time.deltaTime * tiltSmooth);

    }

    /// <summary>
    /// 加減速用メソッド
    /// </summary>
    private void HoldHandle(ref float holdTime, float accel)
    {
        holdTime += Time.deltaTime;
        //長押しされたら速度変化
        if (holdTime > holdThreshold)
            //最低速度から最高速度までの間で変化
            speed = Mathf.Clamp(speed + accel * Time.deltaTime, minSpeed, maxSpeed);
    }

    /// <summary>
    /// ミサイル発射コルーチン
    /// </summary>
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
                nowFireMisaill.TargetSetting(lookOn.lookOnTarget.transform);
            }
            nowFireMisaill.MissillFire();
            yield return new WaitForSeconds(7.0f);
            isFire = false;
        }

    }

    private IEnumerator ThisScand()
    {
        scanLightObject.SetActive(true);
        yield return new WaitForSeconds(10.0f);
        scanLightObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("scan"))
        {
            var scanObject = other.GetComponent<ScanController>();
            if (scanObject != null && scanObject.playerID != userId)
            {
                StartCoroutine(ThisScand());
            }
        }

        if (other.CompareTag("heal"))
        {
            if (rotationSpeed < 50)
            {
                rotationSpeed += 10.0f;
            }
        }

        if (other.CompareTag("Bullet"))
        {
            var collisionBullet = other.GetComponent<Bullet>();

            if (collisionBullet != null && collisionBullet.playerID != userId)
            {
                rotationSpeed--;
                collisionBullet.gameObject.transform.parent = Singleton.instance.dustBox.transform;
                Singleton.instance.dustIndex++;

            }
        }

        if (other.CompareTag("scanItem"))
        {
            scanCount++;
            other.gameObject.SetActive(false);
        }
    }
}
