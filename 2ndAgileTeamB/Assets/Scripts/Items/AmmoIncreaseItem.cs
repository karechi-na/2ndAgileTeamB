//===============================================================================================================
//残弾増加アイテムのクラス
//制作者 : 鈴木
//===============================================================================================================

using UnityEngine;

public class AmmoIncreaseItem : ItemBase
{
    [Header("自身のメッシュ")]
    [SerializeField] private GameObject itemMesh = null;

    [Header("アイテムがアクティブかどうかのトリガー")]
    [SerializeField] public bool itemActive = false;

    [Header("アイテム管理オブジェクト")]
    [SerializeField] private ItemGenerator itemGenerator = null;
    //ここに機能追加
    public override void ItemEffect()
    {       
        itemMesh.SetActive(itemActive);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && itemActive)
        {
            var playerObject = other.GetComponent<PlayerController>();
            if (playerObject != null)
            {
                playerObject.misairuCount++;
                itemActive = false;
                StartCoroutine(itemGenerator.ItemRespawn(this));
                ItemEffect();
            }
            
        }
    }
}
