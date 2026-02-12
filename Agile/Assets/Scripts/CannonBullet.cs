using UnityEngine;
using System.Collections;

/// <summary>
/// –C‘ä‚Ì’eŠÛƒNƒ‰ƒX
/// </summary>
public class CannonBullet : MonoBehaviour
{
    [Header("’e‚ÌÅ‘åˆÚ“®ŠÔ")]
    [SerializeField] private float bulletMoveTime = 0;

    [Header("’e‚Ì‹““®‚ª—LŒø‚É‚È‚é‚Ü‚Å‚ÌŠÔ")]
    [SerializeField] private float bulletActiveTime = 0;

    [Header("’e‚Ì‹““®‚Ìƒtƒ‰ƒO")]
    [SerializeField] public bool isBulletActiveFlag = false;

    [Header("’e‚ÌRigidbody")]
    [SerializeField] private Rigidbody bulletRigidbody = null;

    [Header("’e‚Ì‰Á‘¬—Í")]
    [SerializeField] private float bulletMovePower = 0.0f;

    [SerializeField] private CannonController cannon = null;
    /// <summary>
    /// ‰Šú‰»
    /// </summary>
    private void Start()
    {
        isBulletActiveFlag = true;
    }

    public IEnumerator BulletInitialize(bool isFire)
    {
        bulletRigidbody.useGravity = false;
        bulletRigidbody.linearVelocity = Vector3.zero;
        yield return new WaitForSeconds(bulletActiveTime);
        if (isFire)
        {
            StartCoroutine(CannonBulletFire());
        }
    }

    private IEnumerator CannonBulletFire()
    {
        bulletRigidbody.AddForce(transform.forward * bulletMovePower,ForceMode.Impulse);
        bulletRigidbody.useGravity = true;
        yield return new WaitForSeconds(bulletMoveTime);
        if(isBulletActiveFlag)
        {

        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && isBulletActiveFlag)
        {
            transform.position = cannon.transform.position;
            StartCoroutine(BulletInitialize(false));
        }
    }
}
