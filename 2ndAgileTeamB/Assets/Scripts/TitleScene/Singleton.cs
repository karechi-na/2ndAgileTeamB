//=================================================================================================
//コントローラー等シーンを跨いで使いたいものの管理用Singleton
//制作：鈴木
//=================================================================================================


using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.iOS;

public class Singleton : MonoBehaviour
{
    public static Singleton instance;

    public Gamepad[] gamePads = new Gamepad[4];

    //スタート時の逃げ側のプレイヤー決定用スクリプト
    public int playerCondition = 0;

    public int winnerNum = 0;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;

            DontDestroyOnLoad(gameObject);

            for (int i = 0; i < gamePads.Length; i++)
            {
                if (Gamepad.all.Count > i)
                {
                    gamePads[i] = Gamepad.all[i];
                }
                else
                {
                    gamePads[i] = null;
                }
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        for (int i = 0; i < gamePads.Length; i++)
        {
            if (Gamepad.all.Count > i)
            {
                gamePads[i] = Gamepad.all[i];
            }
            else
            {
                gamePads[i] = null;
            }
        }
    }
}