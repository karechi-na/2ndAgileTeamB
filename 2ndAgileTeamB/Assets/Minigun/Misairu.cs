using UnityEngine;
using DG.Tweening;
using System.Collections;

/// <summary>
/// ミサイル挙動
/// </summary>
public class Misairu : MonoBehaviour
{
    [Header("起動済みかどうか")]
    [SerializeField] public bool isEngineOn = false;

    [Header("ジェットのパーティクル")]
    [SerializeField] private ParticleSystem jetParticle = null;

    [Header("目標地点のTransform")]
    [SerializeField] private Transform target = null;

    [Header("戦闘機のオブジェクト")]
    [SerializeField] private GameObject f22 = null;

    [Header("ミサイル格納庫のTransform")]
    [SerializeField] private Transform huchPosition = null;

    [Header("RigidBody")]
    [SerializeField] private Rigidbody rigidBody = null;

    [Header("移動速度")]
    [SerializeField] private float moveSpeed = 0.0f;

    [Header("移動時間(目標)")]
    [SerializeField] private float moveTime = 0.0f;

    [Header("移動時間(現在)")]
    [SerializeField] private float moveDelta = 0.0f;

    [Header("爆発パーティクル")]
    [SerializeField] private ParticleSystem explosion = null;

    [Header("発射できるかどうか")]
    [SerializeField] private bool canFire = false;

    [Header("ターゲット追跡トリガー")]
    [SerializeField] private bool targetChaseMood = false;

    [Header("発射元のプレイヤー")]
    [SerializeField] private PlayerController myPlayer = null;

    [Header("ミサイルの発射元番号")]
    [SerializeField] private UserID userNum = UserID.None;

    [Header("ミサイルが影響を受ける重力の変更時間")]
    [SerializeField] private float gravityChangeTime = 0.0f; //1.0f

    [Header("追跡終了時間")]
    [SerializeField] private float chaseCompleteTime = 0.0f;//10.0f

    [Header("ミサイルの自壊時間")]
    [SerializeField] private float missillDestroyTime = 0.0f;//20.0f

    [Header("当たったプレイヤーの旋回性能を下げる値")]
    [SerializeField] private float debuffRotateSpeed = 0.0f;

    /// <summary>
    /// 更新
    /// </summary>
    private void Update()
    {
        //エンジンがかかっていて追跡対象がアタッチされている場合常に追跡対象を向くようにする
        if (isEngineOn && target != null)
        {
            transform.LookAt(target.position);
        }

        //追跡処理
        if (targetChaseMood)
        {
            //追跡対象の位置に自身の位置を移動させる処理
            Vector3 move = target.position - transform.position;
            Vector3 chaseVec = move.normalized;
            rigidBody.linearVelocity = chaseVec * moveSpeed;
        }
    }

    /// <summary>
    /// 追跡対象を動的にアタッチするメソッド
    /// </summary>
    /// <param name="targetPos"></param>
    public void TargetSetting(Transform targetPos)
    {
        //引数を追跡対象のTransforに代入
        target = targetPos;
    }

    /// <summary>
    /// ミサイル生成時に呼び出すメソッド　
    /// </summary>
    /// <param name="player">呼び出したプレイヤーの情報</param>
    /// <param name="eulerAngle">呼び出したプレイヤーの現在角度</param>
    public void InstanMisaill(PlayerController player, Vector3 eulerAngle)
    {
        //エンジンがオフの時は自身の角度を呼び出したプレイヤーの角度に補正
        if (!isEngineOn)
        {
            //角度補正
            transform.eulerAngles = eulerAngle;

            //呼び出したプレイヤー情報の引数を保持
            myPlayer = player;

            //呼び出したプレイヤーのIDを取得
            userNum = myPlayer.userId;
        }
    }

    /// <summary>
    /// ミサイル発射メソッド
    /// </summary>
    public void MissillFire()
    {
        //追跡対象が登録されているならミサイル追跡発射コルーチンを呼び出す
        if (target != null)
        {
            StartCoroutine(TargetChase());
        }
        else
        {
            //追跡対象が登録されていないならミサイル普通発射コルーチンを呼び出す
            StartCoroutine(NotTargetMissill());
        }
    }

    /// <summary>
    /// 追跡対象がいない場合のミサイル発射コルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator NotTargetMissill()
    {
        //エンジン点火
        isEngineOn = true;

        //重力落下ON
        rigidBody.useGravity = true;

        //物理演算ON
        rigidBody.isKinematic = false;

        //指定した秒数たったら重力影響をOFFにして発射
        yield return new WaitForSeconds(gravityChangeTime);
        rigidBody.useGravity = false;

        //移動処理
        rigidBody.linearVelocity = transform.rotation * new Vector3(0.0f, 0.0f, moveSpeed);

        //ジェットのパーティクルを再生
        jetParticle.Play();

        //エンジンがオンの状態で指定した秒数たったら強制的にミサイルの動きを止めて消す
        if (isEngineOn)
        {
            yield return new WaitForSeconds(missillDestroyTime);

            //動かないようにRigidbodyに掛けられた力を初期化
            rigidBody.linearVelocity = Vector3.zero;

            //爆破パーティクルを再生
            explosion.Play();

            //消す
            gameObject.SetActive(false);
        }
        else
        {
            //何らかの原因でエンジンがオフになった場合もミサイルの動きを止め消す
            rigidBody.linearVelocity = Vector3.zero;

            //爆破パーティクル再生
            explosion.Play();

            //消す
            gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// 追跡発散コルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator TargetChase()
    {
        //エンジン点火
        isEngineOn = true;

        //何かの子オブジェクトだったらそれを解消する
        gameObject.transform.parent = null;

        //重力落下ON
        rigidBody.useGravity = true;

        //物理演算ON
        rigidBody.isKinematic = false;

        //指定した秒数たったら重力影響をOFFにして発射
        yield return new WaitForSeconds(gravityChangeTime);

        //追跡トリガーON
        targetChaseMood = true;

        //重力落下解除
        rigidBody.useGravity = false;

        //ジェットのパーティクルを再生
        jetParticle.Play();

        //指定した秒数経過してもまだミサイルが追跡していた場合通常発射に切り替えて追跡解除
        yield return new WaitForSeconds(chaseCompleteTime);
        if (targetChaseMood)
        {
            StartCoroutine(NotTargetMissill());
        }
    }

    /// <summary>
    /// 発射済みのミサイルを初期化するメソッド
    /// </summary>
    /// <returns></returns>
    private IEnumerator MissillReset()
    {
        //ジェットのパーティクルを停止
        jetParticle.Stop();

        //Rigidbodyに掛けられた力を初期化
        rigidBody.linearVelocity = Vector3.zero;
        yield return new WaitForSeconds(gravityChangeTime);
        explosion.Stop();
        rigidBody.isKinematic = false;
        rigidBody.useGravity = false;
        isEngineOn = false;
        yield return new WaitForSeconds(0.5f);
        gameObject.SetActive(false);
    }

    /// <summary>
    /// 当たり判定処理
    /// </summary>
    /// <param name="other">接触コライダー</param>
    private void OnTriggerEnter(Collider other)
    {
        //接触したオブジェクトがステージの場外物もしくはフレアだった場合追跡を即座に停止しリセット
        if (other.gameObject.CompareTag("Ground") || other.CompareTag("Flare"))
        {
            //追跡解除
            targetChaseMood = false;

            //追跡対象の情報を初期化
            target = null;

            //爆破パーティクル再生
            explosion.Play();

            //リセットコルーチンを呼び出す
            StartCoroutine(MissillReset());
            
        }

        //プレイヤーに接触した場合
        if (other.CompareTag("Player"))
        {
            //接触したプレイヤーの情報をローカル変数として保持
            var collisionPlayer = other.GetComponent<PlayerController>();

            //取得したプレイヤー情報のIDが自身を発射したプレイヤーのIDと異なっていたら処理
            if(collisionPlayer != null && collisionPlayer.userId != userNum)
            {
                //接触したプレイヤーが逃走者だった場合逃走者を即座に鬼に変更し発射元のプレイヤーを逃走者に変更しミサイルを初期化
                if(collisionPlayer.state == PlayerController.PlayerState.Runner)
                {
                    targetChaseMood = false;
                    target = null;
                    explosion.Play();
                    collisionPlayer.isWarningFlag = false;
                    collisionPlayer.state = PlayerController.PlayerState.Hunter;
                    myPlayer.state = PlayerController.PlayerState.Runner;
                    StartCoroutine(MissillReset());
                }
                else
                {
                    //接触したプレイヤーが鬼だった場合そのプレイヤーの旋回性能を下げてミサイルを初期化

                    collisionPlayer.rotationSpeed -= debuffRotateSpeed;
                    collisionPlayer.isWarningFlag = false;
                    targetChaseMood = false;
                    target = null;
                    explosion.Play();
                    StartCoroutine(MissillReset());
                }
                
            }
        }
    }
}
