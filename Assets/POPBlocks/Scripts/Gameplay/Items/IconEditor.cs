

using UnityEngine;

namespace POPBlocks.Scripts.Items
{
    
    public class IconEditor : MonoBehaviour
    {
        public Texture2D[] icon;
        public BlocksTypes type;
        public EditorIconTypes secondClick;
        public int order;
    }

    public enum EditorIconTypes
    {
        None,
        Layered,
        Rotatable
    }
}
