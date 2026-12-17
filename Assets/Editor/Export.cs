using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.Linq;
public class Export {
 [MenuItem("IT Magnate/Run game")]
 public static void Play(){
  EditorSceneManager.OpenScene("Assets/Scenes/Bootstrap.unity");
  double when=EditorApplication.timeSinceStartup+2;
  void Begin(){
   if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.timeSinceStartup<when)return;
   EditorApplication.update-=Begin;
   Debug.Log("Starting IT Magnate");
   EditorApplication.EnterPlaymode();
  }
  EditorApplication.update+=Begin;
 }
 public static void Game(){
  var sample=new Progress{total=419999,lifetime=419999};
  if(sample.Prestige()||sample.Stage!=3)throw new System.Exception("Early prestige");
  sample.Earn(1);
  if(!sample.Prestige()||sample.Stage!=0||sample.Goal(0)!=3600||sample.Goal(3)!=840000||sample.Tap!=2||sample.lifetime!=420000)throw new System.Exception("First prestige");
  sample.Earn(839999);
  if(sample.Prestige())throw new System.Exception("Second gate");
  sample.Earn(1);
  if(!sample.Prestige()||sample.Goal(3)!=1260000||sample.Tap!=3)throw new System.Exception("Second prestige");
  if(sample.today!=840001)throw new System.Exception("Lost daily income");
  sample=new Progress{taps=30};
  if(!sample.HasReward)throw new System.Exception("Missing alert");
  sample.quests=1;
  if(sample.HasReward)throw new System.Exception("Stale alert");
  sample.quests=7;
  if(!sample.HasReward)throw new System.Exception("Missing chest");
  sample.quests=15;
  if(sample.HasReward)throw new System.Exception("Stale chest");
  Debug.Log("Prestige and quest checks passed");
  var paths=new[]{"Bootstrap","MainMenu","Gameplay"}.Select(n=>"Assets/Scenes/"+n+".unity").ToArray();
  foreach(var path in paths){
   var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
   var cam=new GameObject("Camera").AddComponent<Camera>();cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.045f,.043f,.15f);
   if(path==paths[0]) new GameObject("Game").AddComponent<GameController>();
   EditorSceneManager.SaveScene(s,path);
  }
  EditorSceneManager.OpenScene(paths[0]);
  EditorBuildSettings.scenes=paths.Select(p=>new EditorBuildSettingsScene(p,true)).ToArray();
  PlayerSettings.productName="IT Magnate";
  PlayerSettings.companyName="NeonDesk";
  PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
  PlayerSettings.WebGL.decompressionFallback=false;
  PlayerSettings.runInBackground=true;
  PlayerSettings.SplashScreen.show=false;
  PlayerSettings.SetIl2CppCodeGeneration(UnityEditor.Build.NamedBuildTarget.WebGL,UnityEditor.Build.Il2CppCodeGeneration.OptimizeSize);
  var report=BuildPipeline.BuildPlayer(paths,"Web",BuildTarget.WebGL,BuildOptions.None);
  if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Build failed");
  System.IO.File.Copy("Design/index.html","Web/index.html",true);
 }
}






