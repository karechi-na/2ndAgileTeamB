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


    void Start()
    {
        //myTextを取得
        myText = GetComponent<TextMeshProUGUI>();

        //プレイヤーにアタッチされているPlayerControllerを取得
        playerController = player.GetComponent<PlayerController>();
    }

    void Update()
    {
        //intをenumにキャスト
        PlayerController.PlayerState playerState = (PlayerController.PlayerState)playerController.state;

        //プレイヤーの状態をUIに反映
        myText.text = playerState.ToString();

        //プレイヤーの状態に合わせてUIのカラーを変更
        switch (playerController.state)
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
