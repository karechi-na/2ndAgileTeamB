//==================================================================================================
//シーンの遷移先を設定するスクリプタブルオブジェクト
//制作者：鈴木
//==================================================================================================

using UnityEngine;

[CreateAssetMenu(fileName = "SceneReference", menuName = "Scriptable Objects/SceneReference")]
public class SceneReference : ScriptableObject
{
    [Header("ロードシーン")]
    [SerializeField] private string loadSceneName;

    public string LoadSceneName => loadSceneName;

    [Header("メインシーン")]
    [SerializeField] private string mainSceneName;

    public string SceneName => mainSceneName;

    [Header("クリアシーン")]
    [SerializeField] private string endSceneName;

    public string EndSceneName => endSceneName;

    [Header("タイトルシーン")]
    [SerializeField] private string titleSceneName;

    public string TitleSceneName => titleSceneName; 
}
