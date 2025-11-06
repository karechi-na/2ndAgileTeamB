using UnityEngine;
using DG.Tweening;
using System.Collections;

/// <summary>
/// 機関銃挙動
/// </summary>
public class NormalGun : MonoBehaviour
{
    //ゼロ(Float)
    private static readonly float zeroFloat = 0.0f;

    //ゼロ(Int)
    private static readonly float zeroInt = 0;

    [Header("銃の土台")]
    [SerializeField] private GameObject rotationBarrelBase = null;

    [Header("銃口オブジェクトの配列")]
    [SerializeField] private GameObject[] barrelArray = null;

    [Header("発射する弾丸")]
    [SerializeField] private Bullet bullet = null;

    [Header("戦闘機のTransform")]
    [SerializeField] private Transform bodyTransform = null;

    [Header("弾丸の発射位置")]
    [SerializeField] private Transform firePosition = null;

    [Header("発射までの経過時間")]
    [SerializeField] private float fireDelta = 0.0f;

    [Header("発射時のパーティクル")]
    [SerializeField] private ParticleSystem fireExplosion = null;

    [Header("オーバーヒート時のパーティクル")]
    [SerializeField] private ParticleSystem overHeatSmoke = null;

    /// <summary>
    /// 機関銃の状態enum
    /// </summary>
    public enum GunStatus 
    {
        STAY = 0, 
        FIRE,
        OVERHEAT 
    }

    //機関銃の状態をさす変数
    public GunStatus status = GunStatus.STAY;

    [Header("機関銃の耐久度")]
    [SerializeField] private int gunDefence = 0;

    [Header("発射回数")]
    [SerializeField] private int fireCount = 0;

    [Header("発射時の銃口の角度")]
    [SerializeField] private float barrelAngle = 0.0f;

    [Header("発射しているかのトリガー")]
    [SerializeField] public bool isFire = false;

    [Header("発射しているときの銃口の角度")]
    [SerializeField] private float fireBarrelAngleValue = 0.0f;

    [Header("発射していないときの銃口の角度")]
    [SerializeField] private float notFireBarrelAngleValue = 0.0f;

    [Header("発射までの時間")]
    [SerializeField] private float fireTime = 0.0f; //0.05f

    [Header("使用するプレイヤー")]
    [SerializeField] private PlayerController playerController = null;
   
    /// <summary>
    /// 更新
    /// </summary>
    private void Update()
    {
        //発射トリガーがオンの間は発射回数が耐久値を超えない間は発射した分回転、オフまたはオーバーヒート時は回転した分角度を戻す
        if(isFire)
        {
            //発射回数が耐久値を超えていないかつ機関銃がオーバーヒートしていないときだけ発射状態にする
            if(gunDefence > fireCount && status != GunStatus.OVERHEAT)
            {
                status = GunStatus.FIRE;
                if (barrelAngle <= 50)
                {
                    barrelAngle += fireBarrelAngleValue;
                }
            }

            
        }
        else
        {
            //機関銃がオーバーヒートしていなかったら待機状態にする
            if(status != GunStatus.OVERHEAT)
            {
                status = GunStatus.STAY;
            }
            
            //銃口の角度が0ではないときは0に戻す
            if(barrelAngle > zeroFloat)
            {
                barrelAngle -= notFireBarrelAngleValue;
            }
            else
            {
                barrelAngle = zeroFloat;
            }
        }
        rotationBarrelBase.transform.DOLocalRotate(new Vector3(zeroFloat, barrelAngle, zeroFloat), 0.01f, RotateMode.LocalAxisAdd);

        //機関銃の状態が発射状態だったら弾丸を生成して発射
        if (status == GunStatus.FIRE) //発射中の処理
        {
            //発射までの時間計測
            fireDelta += Time.deltaTime;

            //発射までの時間になったら処理開始
            if (fireDelta >= fireTime)
            {
                //弾丸を生成
                Bullet bulletObject = Instantiate(bullet);

                //弾丸の位置を発射位置に補正
                bulletObject.transform.position = firePosition.position;

                //弾丸の発射メソッドに戦闘機のTransformを引数として渡して呼び出す
                bulletObject.BulletFire(bodyTransform,playerController.playerNum);

                //発射回数をプラス
                fireCount++;

                //発射パーティクル再生
                fireExplosion.Play();

                //発射経過時間初期化
                fireDelta = zeroFloat;
            }
        }
        else if(status == GunStatus.OVERHEAT) //オーバーヒート中の処理
        {
            //発射回数が初期値になるまで時間計測
            if (fireCount > zeroFloat)
            {
                fireDelta += Time.deltaTime;
                
            }
           
            //設定時間まで経過したら発射回数を減らす
            if (fireDelta >= fireTime)
            {
                fireCount--;

                //経過時間を初期化
                fireDelta = zeroFloat;
            }

            //発射回数が初期値になったら待機状態になる
            if (fireCount == zeroInt)
            {
                status = GunStatus.STAY;
            }

            

        }
        else if(status == GunStatus.STAY) //待機中の処理
        {
            //待機中に発射回数が0回出ない場合発射回数を減らす時間を計測
            if(fireCount > zeroInt)
            {
                fireDelta += Time.deltaTime;
               
            }
           
            //発射時間に達したら発射回数を減らす
            if (fireDelta >= fireTime)
            {
                fireCount--;

                //計測した時間を初期化
                fireDelta = zeroFloat;
            }

            //待機中は必ず発射パーティクルを停止
            fireExplosion.Stop();
        }

        //発射回数が耐久値を超えたらオーバーヒート状態になる
        if(fireCount > gunDefence)
        {
            status = GunStatus.OVERHEAT;
        }

        //発射回数が初期化されないうちは煙パーティクルを再生　0になったら止める
        if(fireCount > zeroInt)
        {
            overHeatSmoke.Play();
        }
        else
        {
            overHeatSmoke.Stop();
        }
    }
}
