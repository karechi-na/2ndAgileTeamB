#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

public class ScriptReverceDetection : EditorWindow
{
    [MenuItem("Tools/Script Reverce Detection")]
    static void Open()
    {
        GetWindow<ScriptReverceDetection>("Script Reverce Detection");
    }

    private void OnGUI()
    {
        if (GUILayout.Button("スクリプトを検索"))
        {
            // Object Picker を「スクリプト専用」で開く
            EditorGUIUtility.ShowObjectPicker<MonoScript>(
                null,
                false,
                "",
                0
            );
        }

        // Object Picker で選択が変わった瞬間
        if (Event.current.commandName == "ObjectSelectorUpdated")
        {
            var script = EditorGUIUtility.GetObjectPickerObject() as MonoScript;
            if (script == null) return;

            System.Type type = script.GetClass();

            if (type == null) return;
            if (!type.IsSubclassOf(typeof(MonoBehaviour))) return;
            if (type.IsAbstract) return;

            // シーン内から逆探知（非アクティブ含む）
            var found = Object.FindObjectsOfType(type, true);

            if (found.Length == 0)
            {
                Debug.Log("このスクリプトはシーン内で使われていません");
                return;
            }

            GameObject[] gos = new GameObject[found.Length];
            for (int i = 0; i < found.Length; i++)
            {
                gos[i] = ((Component)found[i]).gameObject;
            }

            // Hierarchyでハイライト
            Selection.objects = gos;

            // Inspector を前面に
            EditorApplication.ExecuteMenuItem("Window/General/Inspector");
        }
    }
}
#endif