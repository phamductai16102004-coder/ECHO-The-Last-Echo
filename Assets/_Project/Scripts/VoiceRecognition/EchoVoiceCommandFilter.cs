using System;
using System.Collections.Generic;
using UnityEngine;
public sealed class EchoVoiceCommandFilter : MonoBehaviour {
    [Range(0,1)] public float minimumConfidence = .65f;
    public float cooldown = .8f;
    readonly Dictionary<string,float> last = new Dictionary<string,float>();
    public bool Accept(string word, float confidence) {
        if (word != "attack" && word != "push" && word != "stop" && word != "open" && word != "help") return false;
        if (float.IsNaN(confidence) || confidence < minimumConfidence) return false;
        float now = Time.realtimeSinceStartup;
        if (last.TryGetValue(word,out float previous) && now-previous < cooldown) return false;
        last[word]=now; return true;
    }
    public void ResetFilter() { last.Clear(); }
}
