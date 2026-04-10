//===================================================================
// 担当：スズキ
//===================================================================

using System.Collections;
using UnityEngine;

public class ItemGenerator : MonoBehaviour
{
    [Header("アイテムのリスポーン時間")]
    [SerializeField] private float itemRespawnTime = 0.0f;
    
    /// <summary>
    /// ミサイルのアイテムのリスポーンコルーチン
    /// </summary>
    /// <param name="misaillItems"></param>
    /// <returns></returns>
    public IEnumerator ItemRespawn(AmmoIncreaseItem misaillItems)
    {
        yield return new WaitForSeconds(itemRespawnTime);
        misaillItems.itemActive = true;
        misaillItems.ItemEffect();
    }

    public IEnumerator RotationRecoveryItemRespawn(RotationFunctionRecoveryItem rotationFunctionRecoveryItem)
    {
        yield return new WaitForSeconds(itemRespawnTime);

        rotationFunctionRecoveryItem.itemActive = true;
        rotationFunctionRecoveryItem.ItemEffect();
    }
}
