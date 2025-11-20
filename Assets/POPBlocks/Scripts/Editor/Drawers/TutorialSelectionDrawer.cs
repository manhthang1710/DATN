

using POPBlocks.Scripts.GameGUI.Popups.Tutorials;
using POPBlocks.Scripts.Items;
using POPBlocks.Scripts.Utils;
using UnityEditor;
using UnityEngine;

namespace POPBlocks.Scripts.Popups.Tutorials.Editor
{
    [CustomPropertyDrawer(typeof(TutorialSelection))]
    public class TutorialSelectionDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            position.height = EditorGUIUtility.singleLineHeight;
            Rect r1 = new Rect(position.x, position.y, 150, position.height);
            Rect r2 = new Rect(position.x + 170, position.y, 60, position.height);
            Rect r3 = new Rect(position.x + 200, position.y, 150, position.height);
            Rect r4 = new Rect(position.x + 360, position.y, position.width - 360, position.height);

            EditorGUI.BeginProperty(position, label, property);
            var tutorialSelection = PropertyUtils.GetObject(property) as TutorialSelection;
            EditorGUI.PropertyField(r1, property.FindPropertyRelative("selectionTypes"), GUIContent.none);
            switch (tutorialSelection.selectionTypes)
            {
                case SelectionTypes.SelectMatch:
                    var serializedProperty = property.FindPropertyRelative("condition");
                    serializedProperty.enumValueIndex = EditorGUI.Popup(r2, serializedProperty.enumValueIndex , GetConditionList());
                    // EditorGUI.PropertyField(r2, serializedProperty, GUIContent.none);
                    EditorGUI.PropertyField(r3, property.FindPropertyRelative("selectMatch"), GUIContent.none);
                    break;
                case SelectionTypes.SelectBonus:
                    EditorGUI.PropertyField(r3, property.FindPropertyRelative("selectBonusItemType"), GUIContent.none);
                    if (tutorialSelection.selectBonusItemType == BonusItemTypes.Merge)
                    {
                        EditorGUI.PropertyField(r4, property.FindPropertyRelative("selectBonusMerge"), GUIContent.none);
                    }
                    break;
                case SelectionTypes.SelectBlock:
                    EditorGUI.PropertyField(r3, property.FindPropertyRelative("selectBlock"), GUIContent.none);
                    break;
                case SelectionTypes.SelectRow:
                    EditorGUI.PropertyField(r3, property.FindPropertyRelative("selectRowColumn"), GUIContent.none);
                    break;
                case SelectionTypes.SelectColumn:
                    EditorGUI.PropertyField(r3, property.FindPropertyRelative("selectRowColumn"), GUIContent.none);
                    break;
            }

            // Set indent back to what it was
            EditorGUI.EndProperty();
        }

        string[] GetConditionList()
        {
            string[] l = new[]
            {
                "==", ">=", ">", "<", "<="
            };
            return l;
        }
    }
}