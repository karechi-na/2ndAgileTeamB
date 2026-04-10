//===================================================================
// 担当：スズキ
//===================================================================

using UnityEngine;

public class WinnerFlag : MonoBehaviour, IFlagObserver
{
    [Header("各プレイヤーのPlayerControllerクラス")]
    [SerializeField] private PlayerController[] playerControllers = null;

    [Header("旗のRenderer")]
    [SerializeField] private MeshRenderer flagRenderer = null;

    [Header("旗のCollider")]
    [SerializeField] private SphereCollider flagCollider = null;

    [Header("誰が逃げ側かを持つ読み取り専用変数")]
    public UserID currentHolder { get; private set; } = UserID.None;

    /// <summary>
    /// 初期化
    /// </summary>
    private void Start()
    {
        // 各プレイヤーにオブザーバー登録
        foreach (var pcs in playerControllers)
        {
            pcs.AddFlagObserver(this);
        }
    }

    /// <summary>
    /// Destroy時呼び出し
    /// </summary>
    private void OnDestroy()
    {
        // 登録解除
        foreach (var pcs in playerControllers)
        {
            pcs.RemoveFlagObserver(this);
        }
    }

    /// <summary>
    /// 初期化メソッド
    /// </summary>
    public void OnInitialize(UserID firstHolder)
    {
        currentHolder = firstHolder;

        // 見た目と当たり判定をなくする
        flagRenderer.enabled = false; 
        flagCollider.enabled = false;
    }

    /// <summary>
    /// 旗持が死んだときに表示
    /// </summary>
    public void OnFlagDropped(UserID id, Vector3 dropPosition)
    {
        // 逃げ側が死んだら続行
        if (currentHolder != id) return;

        // 勝者がいない状態にする
        currentHolder = UserID.None;

        // 旗のポジションを死んだプレイヤーのポジション
        transform.position = dropPosition;

        // 見た目、当たり判定を復活
        flagRenderer.enabled = true;
        flagCollider.enabled = true;

        // 逃げ側だったプレイヤーのStateをRunnerからHunterに
        playerControllers[(int)id].state = 
            PlayerController.PlayerState.Hunter;
    }

    /// <summary>
    /// フラグを拾ったときに実行
    /// </summary>
    public void OnFlagPicked(UserID id)
    {
        // 呼び出されたとき勝者がいなければ続行
        if (currentHolder != UserID.None) return;

        // 呼び出し側を勝者に登録
        currentHolder = id;

        // 旗の見た目、当たり判定をなくする
        flagRenderer.enabled = false;
        flagCollider.enabled = false;

        // 呼び出したプレイヤーのStateをRunnerに
        playerControllers[(int)id].state = 
            PlayerController.PlayerState.Runner;
    }
}
