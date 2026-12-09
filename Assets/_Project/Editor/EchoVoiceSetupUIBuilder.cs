using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
public static class EchoVoiceSetupUIBuilder {
 static Color bg=new Color32(11,20,28,255), panel=new Color32(20,35,45,255), gold=new Color32(232,205,150,255), cyan=new Color32(114,223,245,255);
 static RectTransform Rect(string name,Transform parent,float x,float y,float w,float h){var g=new GameObject(name,typeof(RectTransform));Undo.RegisterCreatedObjectUndo(g,"Voice Setup UI");var r=(RectTransform)g.transform;r.SetParent(parent,false);r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=new Vector2(x,y);r.sizeDelta=new Vector2(w,h);return r;}
 static Image Img(RectTransform r,Color c){var i=r.gameObject.AddComponent<Image>();i.color=c;return i;}
 static TMP_Text Text(string name,Transform p,string s,float x,float y,float w,float h,int size,Color c){var t=Rect(name,p,x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();t.text=s;t.fontSize=size;t.color=c;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;return t;}
 static Button Btn(Transform p,string s,float x,float y,float w){var r=Rect(s,p,x,y,w,54);var b=r.gameObject.AddComponent<Button>();b.targetGraphic=Img(r,panel);Text("Label",r,s,0,0,w,54,24,gold);return b;}
 [MenuItem("ECHO Tools/Voice Recognition/Preview Voice Setup UI")]
 static void Build(){
 var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
 if(EditorApplication.isPlayingOrWillChangePlaymode||UnityEngine.SceneManagement.SceneManager.sceneCount!=1||scene.name!="EchoVoiceSetupTest"||scene.isDirty){EditorUtility.DisplayDialog("ECHO","Open only saved EchoVoiceSetupTest in Edit Mode.","OK");return;}
 var core=Object.FindFirstObjectByType<EchoVoiceSetupCore>();var old=Object.FindFirstObjectByType<EchoVoiceSetupPreview>();
 if(!core||!core.recognizer||!old||Object.FindFirstObjectByType<EchoVoiceSetupUI>()||!TMP_Settings.defaultFontAsset){EditorUtility.DisplayDialog("ECHO","Missing core, preview, TMP font or UI already exists.","OK");return;}
 if(!EditorUtility.DisplayDialog("Preview Voice Setup UI","Create Canvas and UI, disable temporary OnGUI preview, add EventSystem if missing. No save or deletion. Save As a NEW scene manually.","Apply","Cancel"))return;
 Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("ECHO Voice Setup UI");
 try{
 var root=Rect("EchoVoiceSetupCanvas",null,0,0,1920,1080);var canvas=root.gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;var scale=root.gameObject.AddComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new Vector2(1920,1080);scale.matchWidthOrHeight=.5f;root.gameObject.AddComponent<GraphicRaycaster>();
 var background=Rect("Background",root,0,0,1920,1080);background.anchorMin=Vector2.zero;background.anchorMax=Vector2.one;background.offsetMin=background.offsetMax=Vector2.zero;Img(background,bg);
 var card=Rect("Card",root,0,0,1000,1000);Img(card,panel);var ui=root.gameObject.AddComponent<EchoVoiceSetupUI>();ui.core=core;
 Text("Title",card,"E C H O  /  VOICE SETUP",0,450,900,60,40,gold);
 Text("MicLabel",card,"MICROPHONE",0,380,900,35,24,gold);
 var dr=Rect("Microphone",card,0,325,850,55);var dd=dr.gameObject.AddComponent<TMP_Dropdown>();dd.targetGraphic=Img(dr,bg);dd.captionText=Text("Caption",dr,"Select microphone",-20,0,780,55,24,Color.white);Text("Arrow",dr,"▼",395,0,45,55,24,gold);
 var template=Rect("Template",dr,0,-110,850,160);Img(template,bg);var scroll=template.gameObject.AddComponent<ScrollRect>();scroll.horizontal=false;
 var viewport=Rect("Viewport",template,0,0,850,160);Img(viewport,bg);viewport.gameObject.AddComponent<RectMask2D>();scroll.viewport=viewport;
 var content=Rect("Content",viewport,0,0,850,48);content.anchorMin=new Vector2(0,1);content.anchorMax=new Vector2(1,1);content.pivot=new Vector2(.5f,1);content.sizeDelta=new Vector2(0,48);content.anchoredPosition=Vector2.zero;scroll.content=content;
 var item=Rect("Item",content,0,0,850,48);var toggle=item.gameObject.AddComponent<Toggle>();toggle.targetGraphic=Img(item,panel);var check=Rect("Check",item,-400,0,20,20);toggle.graphic=Img(check,cyan);dd.itemText=Text("Item Label",item,"Microphone",20,0,780,48,22,Color.white);dd.template=template;template.gameObject.SetActive(false);ui.devices=dd;
 ui.status=Text("Status",card,"IDLE",0,255,850,35,22,cyan);
 var mr=Rect("Meter",card,0,215,850,20);Img(mr,bg);var slider=mr.gameObject.AddComponent<Slider>();slider.interactable=false;var fill=Rect("Fill",mr,0,0,850,20);fill.anchorMin=Vector2.zero;fill.anchorMax=Vector2.one;fill.offsetMin=fill.offsetMax=Vector2.zero;Img(fill,cyan);slider.fillRect=fill;ui.meter=slider;
 ui.progress=Text("Progress",card,"0 / 5",0,155,850,45,28,gold);ui.results=new TMP_Text[5];
 for(int i=0;i<5;i++){float y=95-i*65;Text("Word",card,EchoVoiceSetupCore.Words[i].ToUpperInvariant(),-240,y,350,55,28,gold);ui.results[i]=Text("Result",card,"WAITING",240,y,350,55,24,Color.white);}
 ui.transcript=Text("Transcript",card,"Last recognized:",0,-235,850,45,24,cyan);ui.start=Btn(card,"SAVE DEVICE",0,-310,850);ui.reset=Btn(card,"RESET TEST",220,-390,410);ui.back=Btn(card,"BACK",-220,-390,410);
 if(!Object.FindFirstObjectByType<EventSystem>()){var e=new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));Undo.RegisterCreatedObjectUndo(e,"Voice Setup UI");}
 Undo.RecordObject(old,"Disable preview");old.enabled=false;Undo.CollapseUndoOperations(group);EditorSceneManager.MarkSceneDirty(scene);Selection.activeGameObject=root.gameObject;
 }catch(System.Exception e){Undo.RevertAllDownToGroup(group);Debug.LogException(e);}
 }
}
