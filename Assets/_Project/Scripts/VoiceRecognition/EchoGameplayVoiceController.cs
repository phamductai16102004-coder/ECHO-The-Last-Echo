using UnityEngine;
public sealed class EchoGameplayVoiceController : MonoBehaviour {
    public EchoGameplayRecognizer recognizer;
    public PlayerAttack attack;
    public PlayerEcho open;
    public PlayerClap help;
    public PlayerBreath breath;
    public PlayerMovement movement;
    public PlayerHealth health;
    public GameObject victoryPanel;
    PushableObject movingTarget;
    bool pushActive;
    public bool PushActive => pushActive;
    void OnEnable(){ recognizer.Command+=OnCommand; }
    bool Ready()=>GameModeManager.IsVoiceMode && Time.timeScale>0 && !health.isDead && movement.isActiveAndEnabled && !victoryPanel.activeInHierarchy;
    Vector2 Facing()=>breath.spriteRenderer && breath.spriteRenderer.flipX ? Vector2.left:Vector2.right;
    PushableObject FindTarget(Vector2 dir){ var hit=Physics2D.CircleCast(breath.transform.position,breath.pushRadius,dir,breath.pushRange,breath.pushableLayer); return hit.collider ? hit.collider.GetComponentInParent<PushableObject>():null; }
    void OnCommand(string word,float confidence){
        if(!Ready())return;
        switch(word){
            case "attack": if(attack.isActiveAndEnabled)attack.Attack(); break;
            case "open": if(open.isActiveAndEnabled)open.Echo(); break;
            case "help": if(help.isActiveAndEnabled)help.Clap(); break;
            case "push": pushActive=true; break;
            case "stop": ClearPush(); break;
        }
    }
    void Update(){
        bool ready=Ready();
        if(recognizer.enabled!=ready)recognizer.enabled=ready;
        if(!ready)ClearPush();
    }
    void FixedUpdate(){
        if(!Ready()){ClearPush();return;}
        if(!pushActive){ReleaseMoving();return;}
        Vector2 dir=Facing();
        PushableObject target=FindTarget(dir);
        if(target!=movingTarget){ReleaseMoving();movingTarget=target;}
        if(movingTarget) movingTarget.Push(dir,breath.pushForce);
    }
    void ReleaseMoving(){if(movingTarget)movingTarget.LockMovement();movingTarget=null;}
    void ClearPush(){ReleaseMoving();pushActive=false;}
    void OnDisable(){if(recognizer){recognizer.Command-=OnCommand;recognizer.enabled=false;}ClearPush();}
    //void OnGUI() { if (Ready() && PushActive) GUI.Label(new Rect(20, Screen.height - 50, 300, 30), "PUSH MODE ACTIVE"); }
}
