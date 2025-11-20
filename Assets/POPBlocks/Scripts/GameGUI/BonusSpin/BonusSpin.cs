using System.Collections;
using System.Linq;
using DG.Tweening;
using POPBlocks.Scripts.Boosts;
using POPBlocks.Scripts.GameGUI.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace POPBlocks.Scripts.GameGUI.BonusSpin
{
    /// <summary>
    /// Bonus spin manager. 
    /// </summary>
    public class BonusSpin : Popup
    {
        public GameObject wheel;
        private bool spin;
        private bool stopspin;
        public Button buttonAds;
        public TextMeshProUGUI progressText;
        public Slider progressSlider;
        public Button buttonSpin;
        public Button buttonSpinFreeDaily;
        public RewardWheel[] boosts;
        Rigidbody2D rb;
        public float velocity = -3000;
        public float stoptime = 3;

        [Header("Prices range for first and seconds spins")]
        public int[] spinPrice;

        public GameObject closeButton;
        
        [Header("Reward claims")]
        public GameObject claimReward;
        public Transform targetTransform;
        
        private RewardWheel itemReward;
        
        private bool isFreeSpin;
        
        void OnEnable()
        {
            transform.Find("Image/BuyPlay").GetComponent<Button>().interactable = true;
            spin = false;
            stopspin = false;
            closeButton.GetComponent<Button>().interactable = true;
        }

        private void Start()
        {
            CheckSpinLevel();
        }

        public void CheckSpinLevel()
        {
            var spinLevelCount = PlayerData.Instance.SpinCount;
            if (spinLevelCount >= GameManager.Instance.gameSettings.spinLevelReach)
            {
                spinLevelCount = GameManager.Instance.gameSettings.spinLevelReach;
            }
            progressText.text = spinLevelCount + "/" + GameManager.Instance.gameSettings.spinLevelReach;
            progressSlider.value = spinLevelCount / (float)GameManager.Instance.gameSettings.spinLevelReach;
            var freeSpin = PlayerPrefs.GetInt("FreeSpin", 0);
            if (spinLevelCount < GameManager.Instance.gameSettings.spinLevelReach)
            {
                buttonSpin.interactable = false;
                buttonAds.gameObject.SetActive(false);
                buttonSpin.gameObject.SetActive(true);
            }
            else
            {
                buttonAds.gameObject.SetActive(false);
                buttonSpin.interactable = true;
                buttonSpin.gameObject.SetActive(true);
            }
            buttonSpinFreeDaily.gameObject.SetActive(freeSpin > 0);
            buttonSpinFreeDaily.interactable = freeSpin > 0;
        }

        public void SpinByAds()
        {
            StartSpin();
            isFreeSpin = false;
        }

        public void SpinBySpin()
        {
            StartSpin();
            isFreeSpin = true;
            PlayerData.Instance.SpinCount = 0;
        }

        public void SpinFreeDaily()
        {
            StartSpin();
        }
        
        public void StartSpin()
        {
            buttonAds.interactable = false;
            buttonSpin.interactable = false;
            buttonSpinFreeDaily.interactable = false;
            if (!spin && !stopspin)
                StartCoroutine(Spinning());
        }

        IEnumerator Spinning()
        {
            closeButton.GetComponent<Button>().interactable = false;
            spin = true;
            rb = wheel.GetComponent<Rigidbody2D>();
            rb.angularVelocity = velocity;
            yield return new WaitForSeconds(stoptime + Random.Range(0, 2f));
            spin = false;
            stopspin = true;
            yield return new WaitUntil(() => rb.angularVelocity != 0);
            yield return new WaitUntil(() => rb.angularVelocity != 0);
            yield return new WaitForSeconds(3);
            stopspin = false;

            CheckSpin();
        }

        void FixedUpdate()
        {
            if (spin)
                rb.angularVelocity = velocity;
            else if (stopspin && rb.angularVelocity < 0)
                rb.angularVelocity += Time.fixedDeltaTime;
        }

        /// <summary>
        /// Check getting bonus
        /// </summary>
        private void  CheckSpin()
        {
            var boost = boosts.OrderByDescending(i => i.transform.position.x).OrderByDescending(i => i.transform.position.y).First();
            boost.gameObject.SetActive(false);
            itemReward = Instantiate(boost, claimReward.transform);
            itemReward.transform.rotation = Quaternion.Euler(0, 0, 0);
            itemReward.transform.position = boost.transform.position;
            itemReward.gameObject.SetActive(true);
            itemReward.count = boost.count;
            itemReward.transform.DOMove(targetTransform.position, 0.5f).SetLink(itemReward.gameObject);
            itemReward.transform.DOScale(Vector3.one * 1.3f, 0.5f).SetLink(itemReward.gameObject);
            
            
            if (itemReward.type != BoostType.None)
            {
                PlayerData.Instance.AddBooster(itemReward.type, itemReward.count);
            }
            else
            {
                GameManager.Instance.coins.IncrementValue(itemReward.count);
            }

            claimReward.SetActive(true);
            PlayerPrefs.SetInt("FreeSpin", 0);
            PlayerData.Instance.DateSpin = ServerTime.THIS.serverTime.ToString();
            PlayerPrefs.Save();
            CheckSpinLevel();
        }

        public void OnClaimItem()
        {
            if (itemReward != null)
            {
                var itemBonus = UIObjectPooler.Instance.SpawnFromPool("UIBonusItem", Vector3.zero, Quaternion.identity);
                itemBonus.GetComponent<UiBonusItem>().SetItem(itemReward.iconSprite.sprite, itemReward.count);
                itemBonus.GetComponent<UiBonusItem>().PlayAnimation();
            }
            if (isFreeSpin)
            {
                // Reset();
                // buttonSpin.gameObject.SetActive(false);
                // buttonSpinFreeDaily.gameObject.SetActive(false);
                // buttonAds.gameObject.SetActive(true);
                // closeButton.GetComponent<Button>().interactable = true;
                // buttonAds.interactable = true;
                // claimReward.gameObject.SetActive(false);
                // if(itemReward != null)
                //     Destroy(itemReward.gameObject);
                Hide();
            }
            else
            {
                Hide();
            }
        }

        private void Reset()
        {
            boosts.ToList().ForEach(i => i.gameObject.SetActive(true));
        }
    }
}