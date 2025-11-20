using System;
using System.Linq;
using POPBlocks.Scripts.Boosts;
using POPBlocks.Scripts.GameGUI.Popups.Tutorials;
using UnityEngine;
#if EPSILON || PLAYFAB
using POPBlocks.Server.Network.Leadboard;
#endif

namespace POPBlocks.Scripts.GameGUI.Popups
{
    public class PlayMenu : Popup
    {
        #if EPSILON || PLAYFAB
        public LeadboardManager LeadboardManager;
        #endif

        [SerializeField] private GameObject BlurBackground;
        [SerializeField] private Popup TutorialBoosterPopup;
        [SerializeField] private Canvas TutorialBoosterCanvas;

        protected override void AfterShowAnimation()
        {
            base.AfterShowAnimation();
        }

        private void Start()
        {
            int instanceLevelNum = PlayerData.Instance.CurrentLevel;
            if (instanceLevelNum == 7)
            {
                ShowTutorialBoosterPopup();
            }
        }

        public void ShowTutorialBoosterPopup()
        {
            TutorialBoosterPopup.Show();
            BlurBackground.gameObject.SetActive(true);
            TutorialBoosterCanvas.overrideSorting = true;
        }
        
        public void CloseTutorialBoosterPopup()
        {
            TutorialBoosterPopup.gameObject.SetActive(false);
            BlurBackground.gameObject.SetActive(false);
            TutorialBoosterCanvas.overrideSorting = false;
        }

        public void StartLevel()
        {
            var boostButtons = FindObjectsOfType<BoostButton>().Where(i => i.selected);
            foreach (var boostButton in boostButtons)
            {
                boostButton.Count--;
                for (int i = 0; i < boostButton.parameters.countItems; i++)
                {
                    GameManager.Instance.boostTypes.Add(boostButton.boostType);
                }
            }
            PopupManager.Instance.ShowRandDomLoadingLevel(() =>
            {
                OpenScene("game");
            });
        }

        void ShowLeadboard()
        {
            #if EPSILON || PLAYFAB
            LeadboardManager.level = GameManager.Instance._mapProgressManager.CurrentLevel;
            LeadboardManager.gameObject.SetActive(true);
            #endif
        }
    }
}