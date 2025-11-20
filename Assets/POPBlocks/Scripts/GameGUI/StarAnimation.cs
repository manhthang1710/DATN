

using POPBlocks.Timeline.Playable.TransformMove;
using UnityEngine;

namespace POPBlocks.Scripts.GameGUI
{
    public class StarAnimation : MonoBehaviour, ITransformMove
    {
        private AnimationCurve curveX;
        private AnimationCurve curveY;
        public Vector2 targetPos;
        public void OnPrecessFrame(float normalisedTime)
        {
            transform.position = new Vector2(curveX.Evaluate(normalisedTime), curveY.Evaluate(normalisedTime));
        }

        public void OnStartClip()
        {
            curveX = new AnimationCurve(new Keyframe(0, transform.position.x), new Keyframe(1, targetPos.x));
            curveY = new AnimationCurve(new Keyframe(0, transform.position.y), new Keyframe(1, targetPos.y));
        }
    }
}
