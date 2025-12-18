//===============================================================================================================
//機体の旋回機能を回復するアイテムのクラス
//制作者 : 鈴木
//===============================================================================================================

using UnityEngine;

public class RotationFunctionRecoveryItem : ItemBase
{
    // ロール値をリセット
    private float rollReset = 45.0f;

    // ピッチ値をリセット
    private float pitchReset = 30.0f;

    // アイテムを取得したか
    public bool itemActive = false;

    [Header("リスポーン管理クラス")]
    [SerializeField] private ItemGenerator itemGenerator = null;

    //このメソッドに機能を追加
    public override void ItemEffect()
    {
        gameObject.SetActive(itemActive);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player" && itemActive)
        {
            PlayerController otherController = other.GetComponent<PlayerController>();

            otherController.maxRoll = rollReset;
            otherController.maxPitch = pitchReset;

            itemActive = false;

            StartCoroutine(itemGenerator.RotationRecoveryItemRespawn(this));
            
            ItemEffect();
        }
    }
}
