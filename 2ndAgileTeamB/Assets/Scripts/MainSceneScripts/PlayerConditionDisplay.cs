using UnityEngine;
using TMPro;

public class PlayerConditionDisplay : MonoBehaviour
{
    public GameObject player = null;

    private TextMeshProUGUI myText = null;
    private PlayerController playerController = null;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myText = GetComponent<TextMeshProUGUI>();
        playerController = player.GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        //intをenumにキャスト
        PlayerController.PlayerState playerState = (PlayerController.PlayerState)playerController.state;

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
