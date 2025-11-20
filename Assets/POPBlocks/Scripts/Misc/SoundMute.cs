

using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace POPBlocks.Scripts
{
    public class SoundMute : MonoBehaviour
    {
        [SerializeField] private AudioMixer audioMixer;
        [SerializeField] private GameObject soundOff;
        [SerializeField] private GameObject soundOn;
        public string volumeVariable = "soundVolume";


        void Start()
        {
            //Fetch the Toggle GameObject
            var m_Toggle = GetComponent<Toggle>();
            //Add listener for when the state of the Toggle changes, to take action
            m_Toggle.onValueChanged.AddListener(delegate {
                Mute(m_Toggle);
            });

        }
        private void OnEnable()
        {
            SetSound(PlayerPrefs.GetInt(volumeVariable));
        }

        public void Mute(Toggle change)
        {
            if(!change.isOn) PlayerPrefs.SetInt(volumeVariable,-80);
            else PlayerPrefs.SetInt(volumeVariable,0);
            PlayerPrefs.Save();
            SetSound(PlayerPrefs.GetInt(volumeVariable));
        }

        private void SetSound(int getInt)
        {
            audioMixer.SetFloat(volumeVariable, getInt);
            if (getInt == -80)
            {
                soundOff.SetActive(true);
                soundOn.SetActive(false);
            }
            else
            {
                soundOff.SetActive(false);
                soundOn.SetActive(true);
            }
        }
    }
}