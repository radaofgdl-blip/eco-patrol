using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
[InitializeOnLoad]
public static class ReleaseSetup {
 static ReleaseSetup(){EditorApplication.delayCall+=Configure;}
 static void Configure(){if(EditorApplication.isPlayingOrWillChangePlaymode)return;PlayerSettings.productName="Экологический патруль";PlayerSettings.bundleVersion="1.0.0";PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;const string p="Assets/Scenes/Main.unity";if(!System.IO.File.Exists(p)){var s=EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects,NewSceneMode.Single);EditorSceneManager.SaveScene(s,p);}EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(p,true)};}
}
