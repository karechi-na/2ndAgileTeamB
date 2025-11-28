using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;

/// <summary>
/// ミサイルの動作スクリプト
/// </summary>
public class Missile : MonoBehaviour
{
    [Header("起動済みかどうか")]
    [SerializeField] public bool isEngineOnFlag = false;

    [Header("ジェットのパーティクル")]
    [SerializeField] private ParticleSystem jetParticle = null;

    [Header("目標地点のTransform")]
    [SerializeField] private Transform targetTransform = null;

    [Header("戦闘機のオブジェクト")]
    [SerializeField] private GameObject f22Object = null;

    [Header("ミサイル格納庫のTransform")]
    [SerializeField] private Transform huchTransform = null;

    [Header("ミサイルのRigidBody")]
    [SerializeField] private Rigidbody missileRigidBody = null;

    [Header("移動速度")]
    [SerializeField] private float moveSpeed = 0.0f;

    [Header("移動時間(この時間が0になったら破棄)")]
    [SerializeField] private float moveEndTime = 0.0f;

    [Header("移動時間(現在)")]
    [SerializeField] private float moveDelta = 0.0f;

    [Header("爆発パーティクル")]
    [SerializeField] private ParticleSystem explosionParticle = null;

    [Header("発射できるかどうか")]
    [SerializeField] private bool isCanFireFlag = false;

    [Header("ターゲット追跡トリガー")]
    [SerializeField] private bool isTargetChaseMood = false;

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

    
    /// <summary>
    /// 更新
    /// </summary>
    private void Update()
    {
        //エンジンがかかっていて追跡対象がアタッチされている場合常に追跡対象を向くようにする
        if (isEngineOnFlag && targetTransform != null)
        {
            transform.LookAt(targetTransform.position);
        }

        //追跡処理
        if (isTargetChaseMood)
        {
            //追跡対象の位置に自身の位置を移動させる処理
            Vector3 move = targetTransform.position - transform.position;
            Vector3 chaseVec = move.normalized;
            missileRigidBody.linearVelocity = chaseVec * moveSpeed;
        }

    }

    /// <summary>
    /// 追跡対象を動的にアタッチするメソッド
    /// </summary>
    /// <param name="targetPosition"></param>
    public void TargetSetting(Transform targetPosition)
    {
        //引数を追跡対象のTransforに代入
        targetTransform = targetPosition;
    }

    /// <summary>
    /// ミサイル生成時に呼び出すメソッド　
    /// </summary>
    /// <param name="player">呼び出したプレイヤーの情報</param>
    /// <param name="eulerAngle">呼び出したプレイヤーの現在角度</param>
    public void InstanMisaill(PlayerController player, Vector3 eulerAngle)
    {
        //エンジンがオフの時は自身の角度を呼び出したプレイヤーの角度に補正
        if (!isEngineOnFlag)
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
    public void MissileFire()
    {
        //追跡対象が登録されているならミサイル追跡発射コルーチンを呼び出す
        if (targetTransform != null)
        {
            StartCoroutine(TargetChase());
        }
        else
        {
            //追跡対象が登録されていないならミサイル普通発射コルーチンを呼び出す
            StartCoroutine(TargetNullMissileFire());
        }
    }

    /// <summary>
    /// 追跡対象がいない場合のミサイル発射コルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator TargetNullMissileFire()
    {
        //エンジン点火
        isEngineOnFlag = true;

        //重力落下ON
        missileRigidBody.useGravity = true;

        //物理演算ON
        missileRigidBody.isKinematic = false;

        //指定した秒数たったら重力影響をOFFにして発射
        yield return new WaitForSeconds(gravityChangeTime);
        missileRigidBody.useGravity = false;

        //移動処理
        missileRigidBody.linearVelocity = transform.rotation * new Vector3(0.0f, 0.0f, moveSpeed);

        //ジェットのパーティクルを再生
        jetParticle.Play();

        //エンジンがオンの状態で指定した秒数たったら強制的にミサイルの動きを止めて消す
        if (isEngineOnFlag)
        {
            yield return new WaitForSeconds(missillDestroyTime);

            //動かないようにRigidbodyに掛けられた力を初期化
            missileRigidBody.linearVelocity = Vector3.zero;

            //爆破パーティクルを再生
            explosionParticle.Play();

            //消す
            gameObject.SetActive(false);
        }
        else
        {
            //何らかの原因でエンジンがオフになった場合もミサイルの動きを止め消す
            missileRigidBody.linearVelocity = Vector3.zero;

            //爆破パーティクル再生
            explosionParticle.Play();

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
        isEngineOnFlag = true;

        //何かの子オブジェクトだったらそれを解消する
        gameObject.transform.parent = null;

        //重力落下ON
        missileRigidBody.useGravity = true;

        //物理演算ON
        missileRigidBody.isKinematic = false;

        //指定した秒数たったら重力影響をOFFにして発射
        yield return new WaitForSeconds(gravityChangeTime);

        //追跡トリガーON
        isTargetChaseMood = true;

        //重力落下解除
        missileRigidBody.useGravity = false;

        //ジェットのパーティクルを再生
        jetParticle.Play();

        //指定した秒数経過してもまだミサイルが追跡していた場合通常発射に切り替えて追跡解除
        yield return new WaitForSeconds(chaseCompleteTime);
        if (isTargetChaseMood)
        {
            StartCoroutine(TargetNullMissileFire());
        }
    }

    /// <summary>
    /// 発射済みのミサイルを初期化するメソッド
    /// </summary>
    /// <returns></returns>
    private IEnumerator MissileInitialization()
    {
        //ジェットのパーティクルを停止
        jetParticle.Stop();

        //Rigidbodyに掛けられた力を初期化
        missileRigidBody.linearVelocity = Vector3.zero;
        yield return new WaitForSeconds(gravityChangeTime);
        explosionParticle.Stop();
        missileRigidBody.isKinematic = false;
        missileRigidBody.useGravity = false;
        isEngineOnFlag = false;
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
            isTargetChaseMood = false;

            //追跡対象の情報を初期化
            targetTransform = null;

            //爆破パーティクル再生
            explosionParticle.Play();

            //リセットコルーチンを呼び出す
            StartCoroutine(MissileInitialization());

        }

        //プレイヤーに接触した場合
        if (other.CompareTag("Player"))
        {
            //接触したプレイヤーの情報をローカル変数として保持
            var collisionPlayer = other.GetComponent<PlayerController>();

            //取得したプレイヤー情報のIDが自身を発射したプレイヤーのIDと異なっていたら処理
            if (collisionPlayer != null && collisionPlayer.userId != userNum)
            {
                //接触したプレイヤーが逃走者だった場合逃走者を即座に鬼に変更し発射元のプレイヤーを逃走者に変更しミサイルを初期化
                if (collisionPlayer.state == PlayerController.PlayerState.Runner)
                {
                    isTargetChaseMood = false;
                    targetTransform = null;
                    explosionParticle.Play();
                    collisionPlayer.state = PlayerController.PlayerState.Hunter;
                    myPlayer.state = PlayerController.PlayerState.Runner;
                    StartCoroutine(MissileInitialization());
                }
                else
                {
                    //接触したプレイヤーが鬼だった場合そのプレイヤーの旋回性能を下げてミサイルを初期化

                    isTargetChaseMood = false;
                    targetTransform = null;
                    explosionParticle.Play();
                    StartCoroutine(MissileInitialization());
                }

            }
        }
    }
}
