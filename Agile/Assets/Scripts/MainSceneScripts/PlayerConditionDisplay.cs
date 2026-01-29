//======================================================================================================
//プレイヤーの状態を表示するUIを管理するスクリプト
//制作者：鈴木
//======================================================================================================

using UnityEngine;
using TMPro;

public class PlayerConditionDisplay : MonoBehaviour
{
    [Header("プレイヤー")]
    public GameObject player = null;

    [Header("自分の状態を表示するテキスト")]
    private TextMeshProUGUI myText = null;

    [Header("各プレイヤーにアタッチされているPlayerController")]
    private PlayerController playerController = null;


    private void Awake()
    {
        myText = GetComponent<TextMeshProUGUI>();
        playerController = player.GetComponent<PlayerController>();

        playerController.OnStateChanged += UpdateUI;
    }

    public void UIInitialize()
    {

    }

    public void UpdateUI(PlayerController.PlayerState state)
    {
        myText.text = state.ToString();

        switch (state)
        {
            case PlayerController.PlayerState.Runner:
                myText.color = Color.blue;
                break;
            case PlayerController.PlayerState.Hunter:
                myText.color = Color.red;
                break;
        }
    }
}
