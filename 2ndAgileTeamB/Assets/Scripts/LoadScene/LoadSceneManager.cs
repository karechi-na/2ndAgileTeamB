using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.AddressableAssets;
using System.Collections;

public class LoadSceneManager : MonoBehaviour
{
    [Header("ロード状況を表示するスライダー")]
    [SerializeField] private Slider progressBar = null;

    public void Start()
    {
        // シーン遷移
        StartCoroutine(LoadSceneAsync(LoadingData.NextScene));
    }

    /// <summary>
    /// Addressablesを使って非同期でシーンを読み込むコルーチン
    /// ・LoadSceneAsyncの自動アクティベーションをfalseにしているため
    ///   読み込み完了後に手動でActivateAsync()を呼ぶ必要がある
    /// ・進行度(PercentComplete)に応じてプログレスバーを更新する
    /// 
    /// ・address：Addressables Groupで設定したシーンのアドレス名
    /// </summary>
    private IEnumerator LoadSceneAsync(string address)
    {
        // Addressablesによるシーンの非同期読み込みを開始
        // 第3引数 activateOnLoad = falseにより、読み込み完了後も即ロードされない
        var handle = Addressables.LoadSceneAsync(address, LoadSceneMode.Single, false);

        // 読み込みが終了するまでループ
        // ここにアニメーションなどの演出追加もあり。
        // 戦闘機が離陸するシーンなど、メインシーンに至る動きが見えるとよさそう
        while (!handle.IsDone)
        {
            // PercentCompleteは0.0～1.0の進行度を返す
            // 値が極端な場合の安全対策としてClamp01を使用
            progressBar.value = Mathf.Clamp01(handle.PercentComplete);

            // 1フレーム待機して次へ
            yield return null;
        }

        // ロード完了後１秒待機
        yield return new WaitForSeconds(1.5f);

        // ここに来た時点でシーンの読み込みは完了しているが、
        // activateOnLoad = false のためシーンはまだアクティブになっていない
        // そのため手動でアクティベートする
        yield return handle.Result.ActivateAsync();

    }
}
