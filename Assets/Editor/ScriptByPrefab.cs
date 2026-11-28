using UnityEditor;
using UnityEngine;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public class ScriptByPrefab : EditorWindow
{
    [MenuItem("Tools/ScriptByPrefab")]
    public static void ShowWindow()
    {
        GetWindow<ScriptByPrefab>("ScriptByPrefab");
    }

    private void OnGUI()
    {
        if (GUILayout.Button("Save CSV"))
        {
            FindAndSaveScriptsByPrefab();
        }
    }

    private static void FindAndSaveScriptsByPrefab()
    {
        string[] prefabPaths = Directory.GetFiles("Assets/Resources", "*.prefab", SearchOption.AllDirectories);
        Dictionary<string, List<string>> prefabToScripts = new Dictionary<string, List<string>>();

        foreach (string path in prefabPaths)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null)
            {
                MonoBehaviour[] scripts = prefab.GetComponentsInChildren<MonoBehaviour>(true);
                List<string> scriptNames = new List<string>();

                foreach (var script in scripts)
                {
                    if (script != null)
                    {
                        string scriptName = script.GetType().Name;
                        if (!scriptNames.Contains(scriptName))
                        {
                            scriptNames.Add(scriptName);
                        }
                    }
                }

                scriptNames.Sort();
                prefabToScripts[path] = scriptNames;
            }
        }

        string savePath = "Assets/ScriptByPrefab.csv";
        using (StreamWriter writer = new StreamWriter(savePath, false))
        {
            writer.WriteLine("Prefab Path,Attached Scripts");
            foreach (var entry in prefabToScripts.OrderBy(e => e.Key))
            {
                string scripts = string.Join(", ", entry.Value);
                writer.WriteLine($"{entry.Key},{scripts}");
            }
        }

        AssetDatabase.Refresh();
        Debug.Log($"Prefab script list saved to: {savePath}");
    }
}