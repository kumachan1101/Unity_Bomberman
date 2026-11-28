using UnityEditor;
using UnityEngine;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public class PrefabByScript : EditorWindow
{
    [MenuItem("Tools/PrefabByScript")]
    public static void ShowWindow()
    {
        GetWindow<PrefabByScript>("PrefabByScript");
    }

    private void OnGUI()
    {
        if (GUILayout.Button("Save CSV"))
        {
            FindScriptsAndSave();
        }
    }

    private static void FindScriptsAndSave()
    {
        string[] prefabPaths = Directory.GetFiles("Assets/Resources", "*.prefab", SearchOption.AllDirectories);
        Dictionary<string, HashSet<string>> scriptUsage = new Dictionary<string, HashSet<string>>();

        foreach (string path in prefabPaths)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null)
            {
                MonoBehaviour[] scripts = prefab.GetComponentsInChildren<MonoBehaviour>(true);
                foreach (var script in scripts)
                {
                    if (script == null) continue;
                    string scriptName = script.GetType().Name;
                    if (!scriptUsage.ContainsKey(scriptName))
                    {
                        scriptUsage[scriptName] = new HashSet<string>();
                    }
                    scriptUsage[scriptName].Add(path);
                }
            }
        }

        string savePath = "Assets/PrefabByScript.csv";
        using (StreamWriter writer = new StreamWriter(savePath, false))
        {
            writer.WriteLine("Script Name,Prefab Path");
            foreach (var entry in scriptUsage)
            {
                foreach (var prefab in entry.Value)
                {
                    writer.WriteLine($"{entry.Key},{prefab}");
                }
            }
        }

        AssetDatabase.Refresh();
        Debug.Log($"Script usage list saved to: {savePath}");
    }
}