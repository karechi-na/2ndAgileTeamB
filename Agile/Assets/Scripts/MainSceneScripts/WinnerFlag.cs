using UnityEngine;

public class WinnerFlag : MonoBehaviour, IFlagObserver
{
    [Header("PlayerControllerクラス")]
    [SerializeField] private PlayerController[] playerControllers = null;

    [Header("旗のRenderer")]
    [SerializeField] private MeshRenderer flagRenderer = null;

    [Header("旗のCollider")]
    [SerializeField] private SphereCollider flagCollider = null;

    public UserID currentHolder { get; private set; } = UserID.None;

    private void Start()
    {
        foreach (var pcs in playerControllers)
        {
            pcs.AddFlagObserver(this);
        }
    }

    private void OnDestroy()
    {
        foreach (var pcs in playerControllers)
        {
            pcs.RemoveFlagObserver(this);
        }
    }

    public void OnInitialize(UserID firstHolder)
    {
        currentHolder = firstHolder;

        flagRenderer.enabled = false; 
        flagCollider.enabled = false;
    }

    /// <summary>
    /// 旗持が死んだときに表示
    /// </summary>
    public void OnFlagDropped(UserID id, Vector3 dropPosition)
    {
        if (currentHolder != id) return;

        currentHolder = UserID.None;

        transform.position = dropPosition;

        flagRenderer.enabled = true;
        flagCollider.enabled = true;

        playerControllers[(int)id].state = 
            PlayerController.PlayerState.Runner;
    }

    /// <summary>
    /// フラグを拾ったときに実行
    /// </summary>
    public void OnFlagPicked(UserID id)
    {
        if (currentHolder != UserID.None) return;

        currentHolder = id;

        flagRenderer.enabled = false;
        flagCollider.enabled = false;

        playerControllers[(int)id].state = 
            PlayerController.PlayerState.Runner;
    }
}
