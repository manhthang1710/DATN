

namespace POPBlocks.Scripts.LevelHandle
{
    public class TargetObjectFail : TargetObject
    {
        public void Update()
        {
            if(Count <= 0) gameObject.SetActive(false);
        }
    }
}