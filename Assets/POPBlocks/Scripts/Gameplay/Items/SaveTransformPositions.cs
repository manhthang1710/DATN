

using System.Collections.Generic;
using UnityEngine;

namespace POPBlocks.Scripts.Items
{
    public class SaveTransformPositions : MonoBehaviour
    {
        readonly List<Vector3> childTransforms = new List<Vector3>();

        public void Awake()
        {
            foreach (Transform tr in transform)
            {
                childTransforms.Add(tr.localPosition);
            }
        }

        public void OnEnable()
        {
            // _animator?.Reset("init");
            int i = 0;
            foreach (Transform tr in transform)
            {
                tr.localPosition = childTransforms[i];
                i++;
            }
        }
    }
}