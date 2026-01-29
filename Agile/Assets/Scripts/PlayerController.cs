//=================================================================================================
//プレイヤーの動作
//制作：鈴木
//=================================================================================================


using DG.Tweening;
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

/// <summary>
/// プレイヤー番号のenum
/// </summary>
public enum UserID : int
{
    [Tooltip("何も設定されていない状態")] None = -1,
    [Tooltip("右上")] UserID_1 = 0,
    [Tooltip("左上")] UserID_2,
    [Tooltip("右下")] UserID_3,
    [Tooltip("左下")] UserID_4
}

/// <summary>
/// フラッグオブザーバー
/// </summary>
public interface IFlagObserver
{
    // プレイヤー死亡時呼び出し
    void OnFlagDropped(UserID id, Vector3 dropPosition);

    // 旗を拾ったときに呼び出し
    void OnFlagPicked(UserID id);
}

/// <summary>
/// プレイヤーの動作にまつわるクラス
/// </summary>
public class PlayerController : MonoBehaviour
{
    // フラグを未所持状態にするメソッドを呼び出すオブザーバー
    private List<IFlagObserver> flagObserver = new List<IFlagObserver>();

    // プレイヤーのStateが変わったときに呼び出されるイベント
    public event Action<PlayerState> OnStateChanged;

    //ゲームマネージャー
    private GameManager gameManager;

    [Header("取得したキャンバスのCanvasMangerを取得")]
    public CanvasManager canvasManager = null;

    [Header("ユーザー判定用enum")]
    public UserID userId = UserID.None;

    // プレイヤーのHP
    private int hp = 0;

    // 勝利判定をするときに使うbool値
    // 全員がfalseのときは勝者なし
    public bool winnerJudgeFlag = false;

    #region プレイヤーの移動にかかわる変数群
    [Header("プレイヤーのリジッドボディ")]
    [SerializeField] private Rigidbody rb = null;

    [Header("プレイヤーのスピード")]
    public float speed = 0;

    [Header("プレイヤーのマックススピード")]
    public float maxSpeed = 0.0f;

    [Header("プレイヤーの最小スピード")]
    public float minSpeed = 0.0f;

    [Header("旋回スピード")]
    public float rotationSpeed = 0.0f;

    [Header("傾きの角度(ロール最大値)")]
    public float maxRoll = 0.0f;

    [Header("傾きの角度(ピッチ最大値)")]
    public float maxPitch = 0.0f;

    [Header("傾きの補間スピード")]
    public float tiltSmooth = 0.0f;

    //加減速の１フレームごとの変化量
    private float accelRate = 30.0f;

    private Quaternion yawQuat = Quaternion.identity;

    [Header("上下回転、左右回転計算に使うTransform")]
    [Header("最上階層")]
    public Transform yawPivot = null;
    [Header("一つ下の空オブジェクトの子階層")]
    public Transform tiltPivot = null;

    public float autoLevelSpeed = 2.0f;

    private float rollValue = 0.0f;
    private float pitchAngle = 0.0f;

    [Header("戦闘機のエンジン")]
    [SerializeField] private JetEngine[] engins = null;

    [Header("ソニックブームのパーティクル")]
    [SerializeField] private ParticleSystem sonicBoomParticle = null;
    #endregion

    #region ボタン判定用変数群
    //GamePad
    private Gamepad gamePad = null;

    //ゲームパッドの入力変数
    private Vector3 input = Vector3.zero;

    //ボタンの長押し判定用
    private float holdThreshold = 0.2f;

    //各ボタンを押し続けている間の長押し判定用変数
    private float holdTimeY = 0.0f;
    private float holdTimeB = 0.0f;
    #endregion

    #region 装備の変数群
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

    [Header("発射する弾のプレハブ")]
    [SerializeField] private BulletController useBullets = null;

    [Header("機関銃を発射しているかのフラグ")]
    [SerializeField] private bool isBulletFire = false;

    [Header("弾の発射位置のTransform")]
    [SerializeField] private Transform[] bulletFireTransform = null;

    [Header("弾の発射間隔")]
    [SerializeField] private float bulletFireDIstanceTime = 0.0f;

    [Header("弾が再発射可能になるまでの時間")]
    [SerializeField] private float bulletReFireTime = 0.0f;

    [Header("フレア(修正版)")]
    [SerializeField] private FlareController useFlare = null;

    [SerializeField] private bool isFlare = false;

    #endregion

    #region 索敵にかかわる変数群
    [Header("スキャンを受けた際に発光するオブジェクト")]
    [SerializeField] private GameObject scanLightObject = null;

    [Header("スキャン可能回数")]
    [SerializeField] private int scanCount = 0;

    [Header("スキャンオブジェクト")]
    [SerializeField] private ScanController scanController = null;

    [Header("索敵範囲")]
    [SerializeField] private Vector3 searchSize = Vector3.zero;

    [Header("ロックオンされている時のトリガー")]
    [SerializeField] public bool isWarningFlag = false;

    [Header("ワーニングフラグが経ってから解除するまでの時間")]
    [SerializeField] private float warningOffTime = 0.0f;

    [Header("ワーニングフラグが経ってからの秒数")]
    [SerializeField] private float warningOffDelta = 0.0f;
    #endregion

    #region 死亡時に使う変数
    [Header("死亡判定フラグ")]
    public bool deathFlag = false;

    [Header("死亡時に使うプレハブ")]
    [SerializeField] private GameObject playerExplosionPrefab = null;
    [SerializeField] private GameObject playerExplosionEffect = null;

    [Header("リスポーンする際に使うTransform")]
    [SerializeField] private Transform[] respawnPosition = null;
    #endregion

    /// <summary>
    /// プレイヤーの状態(鬼か逃走者か)
    /// </summary>
    public enum PlayerState
    {
        Runner,
        Hunter
    }
    public PlayerState state;   // 現在の状態

    private void Awake()
    {
        //ゲームパッド割り当て
        gamePad = Singleton.instance.gamePads[(int)userId];
        gameManager = FindAnyObjectByType<GameManager>();

        if (gamePad == null)
            Debug.LogWarning($"Player{userId}のGamePadが未割当です。");
    }

    /// <summary>
    /// 初期設定処理
    /// </summary>
    private void Start()
    {
        
        // Rigidbody取得
        rb = GetComponent<Rigidbody>();

        // hp初期化
        hp = 100;

        // 各プレイヤーの生成位置を指定
        int startPositionArrayNumber = (int)userId;

        // スタートポジションに移動
        RespawnPositionSet(startPositionArrayNumber);
        OnStateChanged?.Invoke(state);
    }

    /// <summary>
    /// 更新(ミサイルなどの武器にかかわる処理を実行)
    /// </summary>
    private void Update()
    {
        if (gamePad == null || deathFlag) return;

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
            if (gamePad.rightTrigger.isPressed && !isBulletFire)
            {
                StartCoroutine(BulletFire());
            }
            

            //フレア操作
            if (gamePad.xButton.isPressed)
            {
                //flare1.FlareSet();
                //flare2.FlareSet();
                StartCoroutine(FlareStart());
            }

            //ミサイル操作
            if (gamePad.leftTrigger.isPressed)
            {
                lookOn.isTargetSearch = true;
                //lookOn.eyeCollider.size = searchSize;
                //lookOn.eyeCollider.center = new Vector3(0.0f, 0.0f, 125.0f);
            }
            else
            {
                lookOn.isTargetSearch = false;
                //lookOn.eyeCollider.center = Vector3.zero;
                //lookOn.eyeCollider.size = Vector3.one;
            }

            //ロックオン処理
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

            //ロックオンのUI処理
            if (lookOn.isTargetSearch)
            {
                if (lookOn.lookOnTarget == null)
                {
                    canvasManager.cursorDisplay = CursorState.TargetSerach;
                    canvasManager.lockOnImage.enabled = false;
                }
                else
                {
                    canvasManager.cursorDisplay = CursorState.TargetLookOn;
                    canvasManager.lockOnImage.enabled = true;
                }
            }
            else
            {
                canvasManager.cursorDisplay = CursorState.Normal;
                canvasManager.lockOnImage.enabled = false;
            }

            //スキャン処理
            if (gamePad.aButton.wasPressedThisFrame && scanCount > 0)
            {
                ScanController scanObject = Instantiate(scanController);
                scanObject.transform.position = transform.position;
                scanObject.ScanObjectSpwan(this);
                scanCount--;
            }


            engins[0].nowSpeed = speed;
            engins[1].nowSpeed = speed;

            if (speed >= 120.0f)
            {
                sonicBoomParticle.Play();
            }
            else
            {
                sonicBoomParticle.Stop();
            }

            if (isWarningFlag)
            {
                canvasManager.warningImage.enabled = true;
                warningOffDelta += Time.deltaTime;
                if (warningOffTime <= warningOffDelta)
                {
                    isWarningFlag = false;
                    warningOffDelta = 0.0f;
                }
            }
            else
            {
                canvasManager.warningImage.enabled = false;
            }
        }

        if (hp <= 0)
        {
            StartCoroutine(DeathAnimation());
        }
    }

    /// <summary>
    /// 更新(機体の操作にまつわる処理)
    /// </summary>
    private void FixedUpdate()
    {
        if (deathFlag) return;

        #region プレイヤー操作処理
        // スティック入力取得
        Vector2 stick = gamePad.leftStick.ReadValue();

        // ---- Yaw（左右旋回）----
        float yawDelta = stick.x * rotationSpeed * Time.deltaTime;
        yawQuat = Quaternion.AngleAxis(yawDelta, Vector3.up) * yawQuat;
        yawPivot.localRotation = yawQuat;


        // ---- Pitch（上下・360°回転可能）----
        pitchAngle += -stick.y * rotationSpeed * Time.deltaTime;


        // ---- Roll（左右傾き）----
        if (Mathf.Abs(stick.x) > 0.01f)
        {
            float rollTarget = -stick.x * maxRoll;
            rollValue = Mathf.Lerp(rollValue, rollTarget, Time.deltaTime * 5f);
        }
        else
        {
            rollValue = Mathf.Lerp(rollValue, 0f, Time.deltaTime * autoLevelSpeed);
        }


        // ---- tiltPivot の回転（Yaw は親なので触らない）----
        tiltPivot.localRotation = Quaternion.Euler(pitchAngle, 0f, rollValue);


        // ---- 移動 ----
        //yawPivot.position += tiltPivot.forward * (speed * Time.deltaTime);
        rb.MovePosition(rb.position + tiltPivot.forward * (speed * Time.fixedDeltaTime));
        #endregion

        if (stick.x != 0.0f)
        {
            if (stick.x > 0.0f)
            {
                huch.WingSlatMove(1, true);
                huch.WingSlatMove(2, false);
                huch.WingSlatMove(3, true);
                huch.WingSlatMove(4, false);
            }
            else
            {
                huch.WingSlatMove(1, false);
                huch.WingSlatMove(2, true);
                huch.WingSlatMove(3, false);
                huch.WingSlatMove(4, true);
            }
        }
        else
        {
            huch.WingSlatMove(0, false);
        }


    }

    /// <summary>
    /// 通過判定
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(TagSettings.TAG_NAME_SCAN))
        {
            var scanObject = other.GetComponent<ScanController>();
            if (scanObject != null && scanObject.playerID != userId)
            {
                StartCoroutine(ThisScand());
            }
        }

        if (other.CompareTag(TagSettings.TAG_NAME_HEAL))
        {
            if (rotationSpeed < 50)
            {
                rotationSpeed += 10.0f;
            }
        }

        if (other.CompareTag(TagSettings.TAG_NAME_BULLET))
        {
            var collisionBullet = other.GetComponent<Bullet>();

            if (collisionBullet != null && collisionBullet.playerID != userId)
            {
                rotationSpeed--;
                collisionBullet.gameObject.transform.parent = Singleton.instance.dustBox.transform;
                Singleton.instance.dustIndex++;

                // hpを2減らす
                hp -= 2;
            }
        }

        if (other.CompareTag(TagSettings.TAG_NAME_SCAN_ITEM))
        {
            scanCount++;
            other.gameObject.SetActive(false);
        }

        // 旗を取得時勝利判定用フラグを立てる
        if (other.CompareTag(TagSettings.TAG_NAME_FLAG_ITEM))
        {
            foreach (var observer in flagObserver)
            {
                observer.OnFlagPicked(userId);
            }
        }
    }

    /// <summary>
    /// 衝突判定
    /// </summary>
    private void OnCollisionEnter(Collision collision)
    {
        // ステージ衝突時
        if (collision.gameObject.CompareTag(TagSettings.TAG_NAME_STAGELAYER))
        {
            // 爆破演出
            StartCoroutine(DeathAnimation());
        }
    }

    /// <summary>
    /// プレイヤーの状態を設定
    /// </summary>
    public void SetState(PlayerState newState)
    {
        state = newState;
        OnStateChanged?.Invoke(state);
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

    /// <summary>
    /// 機関銃発射コルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator BulletFire()
    {
        isBulletFire = true;
        for(int i = 0;i < 5; i++)
        {
            for(int j = 0;j < 2; j++)
            {
                BulletController nowFireBullet = Instantiate(useBullets);
                if(j % 2 == 0)
                {
                    nowFireBullet.transform.position = bulletFireTransform[0].position;
                }
                else
                {
                    nowFireBullet.transform.position = bulletFireTransform[1].position;
                }
                nowFireBullet.transform.eulerAngles = transform.eulerAngles;
                nowFireBullet.BulletFire();
            }
            yield return new WaitForSeconds(bulletFireDIstanceTime);
        }
        yield return new WaitForSeconds(bulletReFireTime);
        isBulletFire = false;
    }
    private IEnumerator ThisScand()
    {
        scanLightObject.SetActive(true);
        yield return new WaitForSeconds(10.0f);
        scanLightObject.SetActive(false);
    }

    /// <summary>
    /// フレア発射コルーチン　
    /// </summary>
    /// <returns></returns>
    private IEnumerator FlareStart()
    {
        isFlare = true;
        for (int i = 0; i < 12; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                FlareController flare = Instantiate(useFlare, transform.position, transform.rotation);
                if (j % 2 == 0)
                {
                    flare.transform.position = minigun1.transform.position;
                }
                else
                {
                    flare.transform.position = minigun2.transform.position;
                }
                flare.FlareFire(rb.linearVelocity.magnitude);
            }
            yield return new WaitForSeconds(0.15f);
        }


        yield return new WaitForSeconds(3f);

        isFlare = false;
    }

    /// <summary>
    /// 死亡時に使う演出用コルーチン
    /// </summary>
    private IEnumerator DeathAnimation()
    {
        // Renderを非表示にし見た目だけキル
        PlayerRendererSwitch(deathFlag);
        // 死亡フラグを立てる
        deathFlag = true;
        // カメラ等のプレイヤーを参照しているクラスでのnullを防ぐためSetActiveのfalseはしない

        // 勝利者ではなくする
        foreach (var observer in flagObserver)
        {
            observer.OnFlagDropped(userId, transform.position);
            // OnFlagDropped内でplayerのstateが変わっているので引数として渡すだけでおk
            OnStateChanged?.Invoke(state);
        }

        // 爆発演出用プレハブ(機体)を生成
        // 生成した機体プレハブのクラスを取得
        GameObject deathPrefab = Instantiate(playerExplosionPrefab, transform.position, Quaternion.identity);
        FragmentMove fragmentMove = deathPrefab.GetComponent<FragmentMove>();

        // 爆発演出用プレハブ(爆破エフェクト)を生成
        // 生成した爆破エフェクトプレハブのクラスを取得
        GameObject deathEffect = Instantiate(playerExplosionEffect, transform.position, Quaternion.identity);
        DestroyExplosionParticle destroyExplosionParticle = deathEffect.GetComponent<DestroyExplosionParticle>();

        // 各プレハブの爆破処理を実行
        fragmentMove.Explode(); // 機体爆散処理呼び出し
        StartCoroutine(destroyExplosionParticle.ExplosionStart()); // 爆破エフェクトコルーチン呼び出し

        // 計5秒待機
        yield return new WaitForSeconds(4.3f);
        yield return canvasManager.blackOutImage.DOFade(1, 0.7f).WaitForCompletion();

        // 復活位置をランダムに抽選
        int randomSet = Random.Range(0, respawnPosition.Length);

        // ポジション変更
        RespawnPositionSet(randomSet);

        PlayerRendererSwitch(deathFlag); // 再表示

        yield return canvasManager.blackOutImage.DOFade(0, 0.2f).WaitForCompletion();

        // 死亡判定をおろす
        deathFlag = false;

        // 5秒後破棄
        Destroy(deathPrefab, 5.0f);
        Destroy(deathEffect, 5.0f);

    }

    /// <summary>
    /// プレイヤー表示切り替えメソッド
    /// 見た目のみを切り替えるときに使用
    /// </summary>
    private void PlayerRendererSwitch(bool switching)
    {
        // プレイヤーのパーツすべてのRenderをオフにする
        foreach (Renderer renderer in GetComponentsInChildren<Renderer>())
        {
            renderer.enabled = switching;
        }
    }

    /// <summary>
    /// リスポーン位置をランダムに抽選するメソッド
    /// </summary>
    private void RespawnPositionSet(int randomSet)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // 位置を変更
        rb.position = respawnPosition[randomSet].position;
        rb.rotation = respawnPosition[randomSet].rotation;

        rb.MovePosition(rb.position);
    }

    /// <summary>
    /// フラグオブザーバーの追加
    /// </summary>
    public void AddFlagObserver(IFlagObserver iFlag)
    {
        if (!flagObserver.Contains(iFlag))
            flagObserver.Add(iFlag);
    }

    /// <summary>
    /// フラグオブザーバーの登録解除
    /// </summary>
    public void RemoveFlagObserver(IFlagObserver iFlag)
    {
        flagObserver.Remove(iFlag);
    }
}
