using UnityEngine;

/// <summary>
/// 弾丸挙動スクリプト
/// </summary>
public class Bullet : MonoBehaviour
{
    [Header("弾丸のRigidBody")]
    [SerializeField] private Rigidbody bulletRigidBody = null;

    [Header("弾丸の移動速度")]
    [SerializeField] private float bulletSpeed = 0.0f;

    [Header("弾丸破棄の設定時間")]
    [SerializeField] private float bulletDestroyTime = 0.0f;

    [Header("弾丸が生成されてからの時間")]
    [SerializeField] private float bulletSpwanDelta = 0.0f;

    [Header("呼び出し元のTransform")]
    [SerializeField] private Transform bodyTransform = null;

    [Header("呼び出し元のIDを保持していく変数")]
    [SerializeField] public UserID playerID = UserID.None;

   
    
    /// <summary>
    /// 更新
    /// </summary>
    void Update()
    {
        //生成されてからの時間を計測
        bulletSpwanDelta += Time.deltaTime;

        //破棄時間になったら弾丸自体を破棄
        if(bulletSpwanDelta >= bulletDestroyTime)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 弾丸生成メソッド
    /// </summary>
    /// <param name="transform">発射元のTransform</param>
    public void BulletFire(Transform transform,UserID userID)
    {
        //引数として渡されたプレイヤー番号を保持
        playerID = userID;

        //発射元のTransformを保持
        bodyTransform = transform;

        //
        transform.eulerAngles = bodyTransform.localEulerAngles;
        bulletRigidBody.AddForce(bodyTransform.forward * bulletSpeed * bulletSpeed / 2);
    }
}
