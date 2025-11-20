using POPBlocks.Scripts;
using POPBlocks.Scripts.GameGUI.Popups;
using Spine.Unity;
using UnityEngine;

public class PreStartLevel : Popup
{
    [SerializeField] SkeletonGraphic skeletonGraphic;

    private void Start()
    {
        skeletonGraphic.AnimationState.Complete += OnAnimationComplete;
    }

    public void OnAnimationComplete(Spine.TrackEntry trackEntry)
    {
        SoundBase.Instance.PlayMusic(SoundBase.Instance.musicInGame);
        HideWithoutMask();
    }
}
