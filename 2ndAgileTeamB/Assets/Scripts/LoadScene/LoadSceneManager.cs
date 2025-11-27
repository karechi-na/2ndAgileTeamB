using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using System.Collections;

public class LoadSceneManager : MonoBehaviour
{
    [SerializeField] private Slider progressBar = null;

    public void Start()
    {
        StartCoroutine(LoadSceneAsync(LoadingData.NextScene));
    }

    private IEnumerator LoadSceneAsync(string address)
    {
        var handle = Addressables.LoadSceneAsync(address, LoadSceneMode.Single, false);

        while (!handle.IsDone)
        {
            progressBar.value = Mathf.Clamp01(handle.PercentComplete);
            yield return null;
        }

        // シーン読み込み完了(自動アクティベーションをfalseにしている場合はActivateAsyncを呼ぶ)
        handle.Result.ActivateAsync();

    }
}
