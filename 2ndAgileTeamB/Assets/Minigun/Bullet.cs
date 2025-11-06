using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;

    [SerializeField] private GameObject target;

    [SerializeField] private float bulletSpeed = 0.0f;

    [SerializeField] private float lifeDelta = 0.0f;

    [SerializeField] private Transform bodyTransform = null;

    [SerializeField] public int playerID = 0;

    [SerializeField] private bool used = false;
    
    /// <summary>
    /// 更新
    /// </summary>
    void Update()
    {
        lifeDelta += Time.deltaTime;

        if(lifeDelta >= 7.0f && !used)
        {
            gameObject.transform.parent = Singleton.instance.dustBox.transform;
            Singleton.instance.dustIndex++;
            used = true;
        }
    }

    /// <summary>
    /// 弾丸生成メソッド
    /// </summary>
    /// <param name="transform"></param>
    public void BulletFire(Transform transform,int userID)
    {
        playerID = userID;
        bodyTransform = transform;
        transform.eulerAngles = bodyTransform.eulerAngles;
        rb.AddForce(bodyTransform.forward * bulletSpeed * bulletSpeed / 2);
    }
}
