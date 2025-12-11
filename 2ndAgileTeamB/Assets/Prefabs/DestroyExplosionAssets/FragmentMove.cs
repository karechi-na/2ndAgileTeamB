using UnityEngine;

public class FragmentMove : MonoBehaviour
{
    [Header("破片オブジェクトのRigidbody")]
    [SerializeField] private Rigidbody[] cellObjectsRigidbody = null;

    [Header("加える力の強さ")]
    [SerializeField] private float forcePower = 0.0f;    

    [Header("上方向に持ち上げる力")]
    [SerializeField] private float upwardBonus = 0.0f;   


    /// <summary>
    /// 破片を飛ばすメソッド(爆破時に呼び出すもの)
    /// </summary>
    public void Explode()
    {
        //破片をランダム方向に飛ばすためのループ
        foreach (var rb in cellObjectsRigidbody)
        {
            if (rb == null) continue;　//nullでもエラーで止まらないようにする

            // ランダムな方向（正規化）
            Vector3 dir = Random.onUnitSphere + Vector3.up * upwardBonus;

            // 力を加える
            rb.AddForce(dir.normalized * forcePower, ForceMode.Impulse);

            // ランダムな回転力も加える（より自然）
            rb.AddTorque(Random.insideUnitSphere * forcePower, ForceMode.Impulse);
        }
    }
}
