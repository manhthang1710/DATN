

using UnityEngine;
using UnityEngine.SceneManagement;

namespace POPBlocks.Scripts.GameGUI
{
    public class SceneOpener: MonoBehaviour
    {
        public void OpenScene(string scene)
        {
            SceneManager.LoadScene(scene);
        }
    }
}