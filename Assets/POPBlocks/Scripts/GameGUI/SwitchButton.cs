

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace POPBlocks.Scripts.GameGUI
{
    public class SwitchButton : MonoBehaviour
    {
        private bool sw;
        public UnityEvent switchOn;
        public UnityEvent switchOff;

        private void Start()
        {
            GetComponent<Toggle>().onValueChanged.AddListener(OnSwitch);
        }

        public void OnSwitch(bool arg0)
        {
            sw = arg0;
            if(sw) switchOn.Invoke();
            else
                switchOff.Invoke();
        }
    }
}