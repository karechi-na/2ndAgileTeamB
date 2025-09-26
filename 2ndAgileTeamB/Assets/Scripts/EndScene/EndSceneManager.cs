using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Linq;
using System.Collections;

public class EndSceneManager : MonoBehaviour
{
    [Header("シーン遷移先取得用変数")]
    [SerializeField] private SceneReference sceneReference = null;

    [Header("勝利者が誰か表示するTextMeshPro")]
    [SerializeField] private TextMeshProUGUI winnerText = null;

    private bool[] titleBackFlag = { false, false, false, false };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        winnerText.text = $"winner {Singleton.instance.winnerNum + 1}P!";
    }

    // Update is called once per frame
    void Update()
    {
        //Player1準備完了
        if (Singleton.instance.gamePads[0].aButton.isPressed)
        {
            titleBackFlag[0] = true ;
        }
        //Player2準備完了
        if (Singleton.instance.gamePads[1].aButton.isPressed)
        {
            titleBackFlag[1] = true ;
        }
        //Player3準備完了
        if (Singleton.instance.gamePads[2].aButton.isPressed)
        {
            titleBackFlag[2] = true ;
        }
        //Player4準備完了
        if (Singleton.instance.gamePads[3].aButton.isPressed)
        {
            titleBackFlag[3] = true ;
        }

        if (titleBackFlag.All(x => x))
        {
            StartCoroutine(LoadScene());
        }
    }

    private IEnumerator LoadScene()
    {
        yield return new WaitForSeconds(1.0f);

        SceneManager.LoadScene(sceneReference.TitleSceneName);
    }
}
