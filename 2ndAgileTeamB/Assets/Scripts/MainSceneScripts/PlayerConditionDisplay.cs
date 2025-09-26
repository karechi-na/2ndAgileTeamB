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
        myText.text = playerController.playerIndex.ToString();
        if (playerController.playerIndex == 0)
        {
            myText.color = Color.blue;
        }
        else
        {
            myText.color = Color.red;
        }
    }
}
