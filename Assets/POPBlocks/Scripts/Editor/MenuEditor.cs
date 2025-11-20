

using POPBlocks.MapScripts;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace POPBlocks.Scripts.Editor
{
    public class MenuEditor
    {
        [MenuItem("POP Blocks/Scenes/Main scene _1")]
        public static void MainScene()
        {
            EditorSceneManager.OpenScene("Assets/POPBlocks/Scenes/main.unity");
        }

        [MenuItem("POP Blocks/Scenes/Game scene _2")]
        public static void GameScene()
        {
            EditorSceneManager.OpenScene("Assets/POPBlocks/Scenes/game.unity");
        }

        [MenuItem("POP Blocks/Scenes/Authen scene _3")]
        public static void AuthenScene()
        {
            EditorSceneManager.OpenScene("Assets/POPBlocks/Scenes/authenticator.unity");
        }

        [MenuItem("POP Blocks/Edit latest level %g")]
        public static void EditLatestLevel()
        {
            Selection.activeObject =
                AssetDatabase.LoadMainAssetAtPath("Assets/POPBlocks/Resources/Levels/Level_" + PlayerPrefs.GetInt("OpenLastLevelTest", 1).ToString() + ".asset");
        }

        [MenuItem("POP Blocks/Level editor")]
        public static void LevelEditor()
        {
            Selection.activeObject = AssetDatabase.LoadMainAssetAtPath("Assets/POPBlocks/Resources/Levels/Level_1.asset");
        }

        [MenuItem("POP Blocks/Settings/Ads settings")]
        public static void AdsSettings()
        {
            Selection.activeObject = AssetDatabase.LoadMainAssetAtPath("Assets/POPBlocks/Resources/Settings/AdsSettings.asset");
        }

        // [MenuItem("POP Blocks/Settings/Pool settings")]
        // public static void PoolSettings()
        // {
        //     Selection.activeObject = AssetDatabase.LoadMainAssetAtPath("Assets/POPBlocks/Resources/Settings/PoolSettings.asset");
        // }   
        [MenuItem("POP Blocks/Settings/Tutorials settings")]
        public static void TutorialSettings()
        {
            Selection.activeObject = AssetDatabase.LoadMainAssetAtPath("Assets/POPBlocks/Resources/Settings/TutorialSettings.asset");
        }

        [MenuItem("POP Blocks/Settings/Debug and shortcuts")]
        public static void DebugSettings()
        {
            Selection.activeObject = AssetDatabase.LoadMainAssetAtPath("Assets/POPBlocks/Resources/Settings/DebugSettings.asset");
        }

        [MenuItem("POP Blocks/Settings/Game settings")]
        public static void GameSettings()
        {
            Selection.activeObject = AssetDatabase.LoadMainAssetAtPath("Assets/POPBlocks/Resources/Settings/GameSettings.asset");
        }

        [MenuItem("POP Blocks/Settings/Bonus matches settings")]
        public static void BonusMatchSettings()
        {
            Selection.activeObject = AssetDatabase.LoadMainAssetAtPath("Assets/POPBlocks/Resources/Settings/BonusMatchesSettings.asset");
        }

        [MenuItem("POP Blocks/Settings/Boosters settings")]
        public static void BoostSettings()
        {
            Selection.activeObject = AssetDatabase.LoadMainAssetAtPath("Assets/POPBlocks/Resources/Settings/BoostSettings.asset");
        }

        [MenuItem("POP Blocks/Settings/Shop settings")]
        public static void ShopSettings()
        {
            Selection.activeObject = AssetDatabase.LoadMainAssetAtPath("Assets/POPBlocks/Resources/Settings/ShopSettings.asset");
        }

        [MenuItem("POP Blocks/Settings/Targets settings")]
        public static void TargetSettings()
        {
            Selection.activeObject = AssetDatabase.LoadMainAssetAtPath("Assets/POPBlocks/Resources/Targets/BallColored.asset");
        }

        [MenuItem("POP Blocks/Settings/Clear player prefs", false, 10)]
        public static void ClearPlayerPrefs()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }
    }
}