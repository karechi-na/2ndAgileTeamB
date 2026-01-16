using System.Collections;
using UnityEngine;
using DG.Tweening;

public class FlareController : MonoBehaviour
{
    [Header("フレアのリジッドボディ")]
    [SerializeField] private Rigidbody flareRigidbody = null;

    [Header("消去までの時間")]
    [SerializeField] private float destroyTime = 0.0f;

    [Header("移動速度")]
    [SerializeField] private float moveSpeed = 0.0f;

    [SerializeField] private Vector3 moveVecter = Vector3.zero;

  
    public void FlareFire(float bodySpeed)
    {
        moveVecter.z = bodySpeed/2;
        flareRigidbody.linearVelocity = moveVecter;
        Destroy(gameObject, destroyTime);
    }
}
