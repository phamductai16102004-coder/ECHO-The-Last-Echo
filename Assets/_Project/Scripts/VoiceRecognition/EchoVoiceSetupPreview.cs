using UnityEngine;
public sealed class EchoVoiceSetupPreview : MonoBehaviour {
    public EchoVoiceSetupCore core;
    Vector2 scroll;
    string feedback="";
    void Start() { if(!GameModeManager.IsVoiceMode) { feedback="Voice mode required"; return; } var devices=core.Devices; if(devices.Length>0) { string saved=PlayerPrefs.GetString(EchoVoiceSetupCore.DeviceKey,devices[0]); core.SelectDevice(System.Array.IndexOf(devices,saved)>=0?saved:devices[0]); } }
    void OnGUI() {
        if(!core || !core.recognizer) return;
        float w=Mathf.Min(700,Screen.width-20), h=Mathf.Min(650,Screen.height-20);
        GUILayout.BeginArea(new Rect((Screen.width-w)/2,(Screen.height-h)/2,w,h),GUI.skin.box);
        scroll=GUILayout.BeginScrollView(scroll);
        GUILayout.Label("ECHO / VOICE SETUP - CORE TEST");
        foreach(string d in core.Devices) if(GUILayout.Button((d==core.SelectedDevice?"[SELECTED] ":"")+d)) core.SelectDevice(d);
        GUILayout.Label(core.Message); GUILayout.Label(core.recognizer.Status);
        Rect meter=GUILayoutUtility.GetRect(10,20,GUILayout.ExpandWidth(true)); GUI.Box(meter,""); var fill=meter; fill.width*=core.recognizer.Volume; GUI.Box(fill,"");
        GUILayout.Label("Last: "+core.recognizer.LastTranscript);
        foreach(string word in EchoVoiceSetupCore.Words) GUILayout.Label(word.ToUpperInvariant()+ (core.Passed(word)?"  PASSED":"  WAITING"));
        GUILayout.Label(core.Count+" / 5");
        if(GUILayout.Button("RESET TEST")) { core.ResetTest(); feedback=""; }
        GUI.enabled=core.Complete;
        if(GUILayout.Button("SAVE DEVICE")) feedback=core.SaveDevice()?"Saved":"Save failed";
        GUI.enabled=true; GUILayout.Label(feedback);
        GUILayout.EndScrollView(); GUILayout.EndArea();
    }
}
