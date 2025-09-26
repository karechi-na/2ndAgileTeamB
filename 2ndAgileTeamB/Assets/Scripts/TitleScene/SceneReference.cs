using UnityEngine;

[CreateAssetMenu(fileName = "SceneReference", menuName = "Scriptable Objects/SceneReference")]
public class SceneReference : ScriptableObject
{
    [SerializeField] private string mainSceneName;

    public string SceneName => mainSceneName;


    [SerializeField] private string endSceneName;

    public string EndSceneName => endSceneName;

    [SerializeField] private string titleSceneName;

    public string TitleSceneName => titleSceneName; 
}
