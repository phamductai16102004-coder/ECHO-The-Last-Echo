using System;
using System.Text;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class EchoProjectScanner : EditorWindow
{
    private string report = "Click SCAN PROJECT to begin.";
    private Vector2 scroll;
    [MenuItem("ECHO Tools/Safe Builder/Project Scanner")]
    private static void Open() => GetWindow<EchoProjectScanner>("ECHO Safe Builder");

    private void OnGUI()
    {
        GUILayout.Label("ECHO SAFE BUILDER - V1.0", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("READ-ONLY: scans the asset index and currently loaded scenes. No asset or scene editing.", MessageType.Info);
        using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling))
        {
            if (GUILayout.Button("SCAN PROJECT", GUILayout.Height(36)))
            {
                try { report = Scan(); }
                catch (Exception ex) { report = "SCAN FAILED: " + ex.Message; }
            }
        }
        if (GUILayout.Button("COPY REPORT")) EditorGUIUtility.systemCopyBuffer = report;
        scroll = EditorGUILayout.BeginScrollView(scroll);
        EditorGUILayout.SelectableLabel(report, EditorStyles.textArea,
            GUILayout.Height(Mathf.Max(400, (report.Count(c => c == '\n') + 2) * 17)));
        EditorGUILayout.EndScrollView();
    }

    private static string Scan()
    {
        var b = new StringBuilder();
        b.AppendLine("=== ECHO PROJECT SCAN V1.0 ===");
        b.AppendLine("Unity: " + Application.unityVersion);
        b.AppendLine("Project: " + Application.productName);
        b.AppendLine("\n=== ASSET INDEX (Assets only) ===");
        foreach (string type in new[] { "Scene", "Script", "Prefab", "AudioClip", "Sprite", "AudioMixerController", "Tile" })
        {
            var paths = AssetDatabase.FindAssets("t:" + type, new[] { "Assets" })
                .Select(AssetDatabase.GUIDToAssetPath).Distinct().OrderBy(p => p).ToArray();
            b.AppendLine(type + " asset paths: " + paths.Length);
            if (type == "Scene" || type == "Script" || type == "Prefab" || type == "AudioMixerController")
                foreach (var path in paths) b.AppendLine("  " + path);
        }
        b.AppendLine("\n=== EDITOR BUILD SETTINGS SCENES ===");
        foreach (var scene in EditorBuildSettings.scenes)
            b.AppendLine((scene.enabled ? "[Enabled] " : "[Disabled] ") + scene.path);
        b.AppendLine("Note: active Build Profile overrides may differ.");
        int objects = 0, missing = 0, broken = 0;
        b.AppendLine("\n=== LOADED SCENES (including inactive objects) ===");
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            var scene = SceneManager.GetSceneAt(i);
            if (!scene.isLoaded) continue;
            b.AppendLine("\nSCENE: " + scene.name + " | " + scene.path + " | Dirty: " + scene.isDirty);
            foreach (var root in scene.GetRootGameObjects())
                Visit(root.transform, 0, b, ref objects, ref missing, ref broken);
        }
        b.AppendLine("\n=== SUMMARY ===");
        b.AppendLine("Objects scanned: " + objects);
        b.AppendLine("Missing component slots: " + missing);
        b.AppendLine("Detected broken serialized object references: " + broken);
        b.AppendLine("Unassigned references are listed separately; they may be intentional.");
        b.AppendLine("Unopened scenes and prefab contents were not inspected.");
        b.AppendLine("No scene or asset editing APIs were invoked by this scanner.");
        return b.ToString();
    }

    private static void Visit(Transform t, int depth, StringBuilder b, ref int objects, ref int missing, ref int broken)
    {
        objects++;
        string pad = new string(' ', depth * 2);
        var go = t.gameObject;
        b.AppendLine(pad + go.name + " | ActiveSelf=" + go.activeSelf + " | ActiveInHierarchy=" + go.activeInHierarchy);
        foreach (var component in go.GetComponents<Component>())
        {
            if (component == null) { missing++; b.AppendLine(pad + "  [MISSING COMPONENT]"); continue; }
            b.AppendLine(pad + "  + " + component.GetType().Name + (component is Behaviour behaviour ? " | Enabled=" + behaviour.enabled : ""));
            if (component is Button button)
            {
                for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
                {
                    var target = button.onClick.GetPersistentTarget(i);
                    b.AppendLine(pad + "    OnClick: " + (target != null ? target.name : "NULL") + "." + button.onClick.GetPersistentMethodName(i));
                }
            }
            if (component is AudioSource audio)
                b.AppendLine(pad + "    Output: " + (audio.outputAudioMixerGroup != null ? audio.outputAudioMixerGroup.name : "None") + " | Volume: " + audio.volume);
            if (!(component is MonoBehaviour)) continue;
            try
            {
                using (var serialized = new SerializedObject(component))
                {
                    var p = serialized.GetIterator();
                    while (p.NextVisible(true))
                    {
                        if (p.propertyType != SerializedPropertyType.ObjectReference || p.propertyPath == "m_Script") continue;
                        var value = p.objectReferenceValue;
                        if (value != null) b.AppendLine(pad + "    " + p.propertyPath + " = " + value.name + " (" + value.GetType().Name + ")");
                        else if (p.objectReferenceEntityIdValue != default)
                        {
                            broken++;
                            b.AppendLine(pad + "    [BROKEN] " + p.propertyPath);
                        }
                        else b.AppendLine(pad + "    [UNASSIGNED] " + p.propertyPath);
                    }
                }
            }
            catch (Exception ex) { b.AppendLine(pad + "    [READ ERROR] " + ex.Message); }
        }
        for (int i = 0; i < t.childCount; i++) Visit(t.GetChild(i), depth + 1, b, ref objects, ref missing, ref broken);
    }
}
