//===============================================================================================================
//アイテムの実装必須機能を指定する抽象クラス
//制作者 : 鈴木
//===============================================================================================================

using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// アイテムの実装必須機能を指定する抽象クラス
/// </summary>
public abstract class ItemBase : MonoBehaviour
{
    [Header("上下の振れ幅"),Range(0.0f, 100.0f)]
    [SerializeField] private float swingWidth = 0.0f;

    [Header("上下に動く速さ"), Range(0.0f, 10.0f)]
    [SerializeField] private float speed = 0.0f;

    //初期位置
    private Vector3 startPos = Vector3.zero;

    /// <summary>
    /// 各種アイテムの効果を継承先で追加
    /// </summary>
    public abstract void ItemEffect();

    protected virtual void Start()
    {
        startPos = transform.position;
    }

    protected virtual void Update()
    {
        //アイテムの上下動
        float newY = Mathf.PingPong(Time.time * speed, swingWidth) - (swingWidth / 2.0f);

        transform.position = new Vector3(startPos.x,
                                         startPos.y + newY,
                                         startPos.z);
    }

}
