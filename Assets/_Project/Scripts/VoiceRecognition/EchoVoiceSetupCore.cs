using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class EchoVoiceSetupCore : MonoBehaviour
{
    public const string DeviceKey = "ECHO.Voice.Device";
    public EchoGameplayRecognizer recognizer;
    public static readonly string[] Words = {"attack","push","stop","open","help"};
    readonly HashSet<string> passed = new HashSet<string>();
    public int Count => passed.Count;
    public bool Complete => Count == Words.Length && recognizer && recognizer.Status == "LISTENING";
    public bool Passed(string word) => passed.Contains(word);
    public string SelectedDevice {get; private set;} = "";
    public string Message {get; private set;} = "Select a microphone";
    public string[] Devices => Microphone.devices;
    void OnEnable() { if(recognizer) recognizer.Command += OnCommand; }
    void OnDisable() { if(recognizer) { recognizer.Command -= OnCommand; recognizer.enabled=false; } }
    public void SelectDevice(string device) {
        if(!recognizer) return;
        recognizer.enabled=false; passed.Clear(); SelectedDevice="";
        if(!GameModeManager.IsVoiceMode) { Message="Voice mode required"; return; }
        if(Array.IndexOf(Microphone.devices,device)<0) { Message="Microphone unavailable"; return; }
        foreach(var other in FindObjectsByType<EchoGameplayRecognizer>(FindObjectsInactive.Exclude,FindObjectsSortMode.None))
            if(other!=recognizer && other.isActiveAndEnabled) { Message="Another recognizer is active"; return; }
        if(Microphone.IsRecording(device)) { Message="Microphone already recording"; return; }
        SelectedDevice=device; recognizer.microphoneDevice=device; recognizer.enabled=true; Message="Say each command once";
    }
    void OnCommand(string word,float confidence) { if(Array.IndexOf(Words,word)>=0) passed.Add(word); }
    public void ResetTest() { SelectDevice(SelectedDevice); }
    public bool SaveDevice() {
        if(!Complete || Array.IndexOf(Microphone.devices,SelectedDevice)<0) return false;
        PlayerPrefs.SetString(DeviceKey,SelectedDevice); PlayerPrefs.Save(); return true;
    }
    public void StopListening() { if(recognizer) recognizer.enabled=false; }
}
