

using System;
using POPBlocks.Scripts.LevelHandle;
using UnityEditor;
using UnityEngine;

namespace POPBlocks.Scripts.Editor
{
    [CustomEditor(typeof(Square))]
    public class SquareInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            Square myTarget = (Square) target;
            if (GUILayout.Button("Select item"))
            {
                int i = Array.FindIndex(Field.Instance.squares, x=>x==myTarget);
                Selection.activeObject = Field.Instance.items[i];
            }

        }
    }
}