using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("プレイヤーのプレハブ")]
    [SerializeField] private GameObject playerPrefab = null;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 4; i++)
        {
            //プレイヤーを生成
            GameObject player = Instantiate(playerPrefab);
            player.name = $"Player{i + 1}P";

            PlayerController controller = player.GetComponent<PlayerController>();
            if (controller != null)
            {
                controller.playerNum = i;
            }

            //カメラを生成
            GameObject cameraObj = new GameObject($"Camera{i + 1}P");
            Camera camera = cameraObj.AddComponent<Camera>();
            camera.AddComponent<CameraManager>();

            //カメラを各プレイヤーの子オブジェクトにする
            cameraObj.transform.SetParent(player.transform);
            cameraObj.transform.localPosition = new Vector3(0, 3, -10);
            cameraObj.transform.localRotation = Quaternion.identity;

            //画面を４分割し割り当て
            switch (i)
            {
                case 0:
                    camera.rect = new Rect(0.0f, 0.0f, 0.5f, 0.5f);
                    break;
                case 1:
                    camera.rect = new Rect(0.5f, 0.0f, 0.5f, 0.5f);
                    break;
                case 2:
                    camera.rect = new Rect(0.0f, 0.5f, 0.5f, 0.5f);
                    break;
                case 3:
                    camera.rect = new Rect(0.5f, 0.5f, 0.5f, 0.5f);
                    break;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
