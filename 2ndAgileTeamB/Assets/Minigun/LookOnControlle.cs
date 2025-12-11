using UnityEngine;

/// <summary>
/// プレイヤーをロックオンするためのスクリプト
/// </summary>
public class LookOnControlle : MonoBehaviour
{
    [Header("ロックオン対象のメンバ変数")]
    [SerializeField] public PlayerController lookOnTarget = null;

    [Header("プレイヤー番号")]
    [SerializeField] public UserID playerNum = UserID.None;

    [Header("検知中か否か")]
    [SerializeField] public bool isTargetSearch = false;

    [Header("検知範囲のCollider")]
    [SerializeField] public BoxCollider eyeCollider = null;

    [Header("自身のプレイヤーのTransform")]
    [SerializeField] private Transform myPlayerTransform = null;

    /// <summary>
    /// 更新
    /// </summary>
    private void Update()
    {

        //Transformをプレイヤーと同期
        transform.position = myPlayerTransform.position;
       // transform.rotation = myPlayerTransform.rotation;
        transform.eulerAngles = myPlayerTransform.eulerAngles;

        if (isTargetSearch && lookOnTarget != null)
        {
            lookOnTarget.isWarningFlag = true;
        }
    }
    /// <summary>
    /// 検知範囲にほかのプレイヤーが入っている場合のみの処理
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerStay(Collider other)
    {
        //検知中に他のプレイヤーが範囲内に入った時の処理
        if (other.CompareTag("Player")  && isTargetSearch)
        {
            //範囲内にいるプレイヤー情報を保持
            lookOnTarget = other.gameObject.GetComponent<PlayerController>();

            
            //検知元のプレイヤーは除外
            if(lookOnTarget.userId == playerNum)
            {
                lookOnTarget = null;
            }
        }
    }

    /// <summary>
    /// 検知範囲から他のプレイヤーが抜けた場合の処理
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerExit(Collider other)
    {
        //検知範囲からロックオン中のプレイヤーが抜けた場合保持していたプレイヤー情報を空にする
        if (other.CompareTag("Player") )
        {
            if(lookOnTarget != null)
            {
                lookOnTarget.isWarningFlag = false;
                lookOnTarget = null;
            }
        }
    }
}
