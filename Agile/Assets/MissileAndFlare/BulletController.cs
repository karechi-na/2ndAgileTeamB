using Unity.VisualScripting;
using UnityEngine;

public class BulletController : MonoBehaviour
{
    [SerializeField] private Rigidbody bulletRigidbody = null;

    [SerializeField] private float moveSpeed = 0.0f;

    [SerializeField] private Rigidbody[] bulletCellObject = null;

    [SerializeField] private MeshRenderer[] bulletCellRenderer = null;

    [Header("加える力の強さ")]
    [SerializeField] private float forcePower = 0.0f;

    [Header("上方向に持ち上げる力")]
    [SerializeField] private float upwardBonus = 0.0f;

    [SerializeField] private MeshRenderer bulletBodyMesh = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i = 0; i < bulletCellObject.Length; i++)
        {
            bulletCellRenderer[i] = bulletCellObject[i].GetComponent<MeshRenderer>();
            bulletCellRenderer[i].enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Explode()
    {
        for (int i = 0;i < bulletCellRenderer.Length; i++)
        {
            bulletCellRenderer[(i)].enabled = true;
        }
        //破片をランダム方向に飛ばすためのループ
        foreach (var rb in bulletCellObject)
        {
            if (rb == null) continue;　//nullでもエラーで止まらないようにする

            rb.isKinematic = false;
            // ランダムな方向（正規化）
            Vector3 dir = Random.onUnitSphere + Vector3.up * upwardBonus;

            // 力を加える
            rb.AddForce(dir.normalized * forcePower, ForceMode.Impulse);

            // ランダムな回転力も加える（より自然）
            rb.AddTorque(Random.insideUnitSphere * forcePower, ForceMode.Impulse);

            rb.AddComponent<SphereCollider>();

            
        }
        Destroy(gameObject, 15f);
    }

    public void BulletFire()
    {
        bulletRigidbody.AddForce(transform.forward * moveSpeed, ForceMode.Acceleration);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground"))
        {
            bulletBodyMesh.enabled = false;
            Explode();
        }
    }
}
