

using System;
using Malee.List;
using UnityEngine;

namespace POPBlocks.Scripts.GameGUI.Popups.Tutorials
{
    public class TutorialSettings : ScriptableObject
    {
        [Reorderable(elementNameProperty = "level", expandByDefault = true, elementNameOverride = "Level")]
        public TutorialList tutorials;
    }
    
    [Serializable]
    public class TutorialList : ReorderableArray<TutorialLevel>{}
}