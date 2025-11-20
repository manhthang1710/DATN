

using UnityEngine;

namespace POPBlocks.Scripts.Gameplay.Items
{
    public class RocketPositionAdjust : MonoBehaviour
    {
        private void Update()
        {
            if(Vector2.Dot(Vector2.right, transform.right) == 1)
                transform.localPosition = new Vector3(-0.121f, 0, 0);
            else
                transform.localPosition = Vector3.zero;
        }
    }
}