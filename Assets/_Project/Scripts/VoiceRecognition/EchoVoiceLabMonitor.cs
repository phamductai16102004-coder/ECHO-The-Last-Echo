using UnityEngine;
[RequireComponent(typeof(EchoVoiceRecognizer))]
public sealed class EchoVoiceLabMonitor : MonoBehaviour {
    EchoVoiceRecognizer recognizer; string last="--"; float confidence; bool push;
    readonly string[] words={"attack","push","stop","open","help"}; readonly int[] counts=new int[5];
    void OnEnable(){ recognizer=GetComponent<EchoVoiceRecognizer>(); recognizer.Command+=OnCommand; }
    void OnDisable(){ if(recognizer) recognizer.Command-=OnCommand; push=false; }
    void OnCommand(string word,float conf){ last=word; confidence=conf; int i=System.Array.IndexOf(words,word); if(i>=0) counts[i]++; if(word=="push") push=true; if(word=="stop") push=false; Debug.Log($"[ECHO LAB] {word} {conf:P0} PUSH={push}"); }
    void OnGUI(){ if(!recognizer) return; float scale=Mathf.Min(Screen.width/600f,Screen.height/650f); Matrix4x4 old=GUI.matrix; GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-560*scale)/2,20*scale,0),Quaternion.identity,new Vector3(scale,scale,1)); GUILayout.BeginArea(new Rect(0,0,560,610),GUI.skin.box); GUILayout.Label("ECHO - OFFLINE VOICE LAB"); GUILayout.Label(recognizer.Status); GUILayout.Label("Microphone volume"); Rect r=GUILayoutUtility.GetRect(500,20); GUI.Box(r,""); GUI.Box(new Rect(r.x,r.y,r.width*recognizer.Volume,r.height),""); GUILayout.Label("Transcript: "+recognizer.LastTranscript); GUILayout.Label("Command: "+last.ToUpperInvariant()+" | Confidence: "+confidence.ToString("P0")); for(int i=0;i<words.Length;i++) GUILayout.Label(words[i].ToUpperInvariant()+": "+counts[i]); GUILayout.Label(push?"PUSH MODE ACTIVE":"PUSH MODE OFF"); GUILayout.EndArea(); GUI.matrix=old; }
}
