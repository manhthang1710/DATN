

using UnityEngine;

namespace POPBlocks.Scripts.GameGUI
{
    public class URLOpen : MonoBehaviour
    {
        public void Click(string url)
        {
            Application.OpenURL(url);
        }
    }
}