

using TMPro;
using UnityEngine;

namespace POPBlocks.Scripts.GameGUI
{
    public class Timer : MonoBehaviour
    {
        public TextMeshProUGUI textDest;

        private void Update()
        {
            var findObjectOfType = FindObjectOfType<LifeTimer>();
            textDest.text = "" + findObjectOfType?.value;
        }
    }
}