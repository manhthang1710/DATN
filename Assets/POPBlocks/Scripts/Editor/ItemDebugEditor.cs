

using POPBlocks.Scripts.Items;
using UnityEditor;
using UnityEngine;

namespace POPBlocks.Scripts.Editor
{
    [CustomEditor(typeof(ItemTypeChanger))]
    public class ItemDebugEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            ItemTypeChanger myTarget = (ItemTypeChanger) target;
            if (GUILayout.Button("Set rocket"))
            {
                myTarget.SetRocket();
            }

            if (GUILayout.Button("Set bomb"))
            {
                myTarget.SetBomb();
            }
            if (GUILayout.Button("Set pinwheel"))
            {
                myTarget.SetPinwheel();
            }
            if (GUILayout.Button("Set ingredient"))
            {
                myTarget.SetIngredient();
            }
            if (GUILayout.Button("Set ingredient big"))
            {
                myTarget.SetIngredientBig();
            }
        }
    }
}