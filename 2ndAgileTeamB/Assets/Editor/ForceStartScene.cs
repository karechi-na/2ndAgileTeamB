#if UNITY_EDITOR

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class ForceStartScene
{
    static ForceStartScene()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode)
        {
            var scenes = EditorBuildSettings.scenes;

            if (scenes.Length == 0)
            {
                Debug.LogWarning("Build Settings Ç…ÉVÅ[ÉìÇ™ìoò^Ç≥ÇÍÇƒÇ¢Ç‹ÇπÇÒ");
                return;
            }

            string firstScenePath = scenes[0].path;

            if (SceneManager.GetActiveScene().path == firstScenePath)
            {
                EditorApplication.isPlaying = false;
                return;
            }

            EditorSceneManager.OpenScene(firstScenePath);
        }
    }
}
#endif