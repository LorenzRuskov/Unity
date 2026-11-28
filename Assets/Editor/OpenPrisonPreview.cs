using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PrisonMobile
{
    [InitializeOnLoad]
    public static class OpenPrisonPreview
    {
        private const string ScenePath = "Assets/PrisonPreview.unity";
        private const string PendingLaunch = "PrisonMobile.PendingPreviewLaunch";

        static OpenPrisonPreview()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        [MenuItem("Prison mobile/Jouer à l’aperçu")]
        public static void Launch()
        {
            if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                SessionState.SetBool(PendingLaunch, true);
                EditorApplication.isPlaying = false;
                EditorApplication.delayCall += RunPendingLaunch;
                return;
            }

            OpenPreview();
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredEditMode)
                EditorApplication.delayCall += RunPendingLaunch;
        }

        private static void RunPendingLaunch()
        {
            if (!SessionState.GetBool(PendingLaunch, false) ||
                EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            SessionState.EraseBool(PendingLaunch);
            OpenPreview();
        }

        private static void OpenPreview()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                new GameObject("Prison mobile").AddComponent<PrisonPreview>();
                if (!EditorSceneManager.SaveScene(scene, ScenePath))
                    return;
            }
            else
            {
                if (!EditorSceneManager.OpenScene(ScenePath).IsValid())
                    return;
            }

            EditorApplication.isPlaying = true;
        }
    }
}
