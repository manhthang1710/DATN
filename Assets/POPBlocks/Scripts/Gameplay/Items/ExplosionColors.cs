

using System.Collections.Generic;
using UnityEngine;

namespace POPBlocks.Scripts.Items
{
    public class ExplosionColors : MonoBehaviour
    {
        public Color[] colors;
        public Color defaultColor = Color.gray;
        public Color jellyColor = Color.magenta;
        private ParticleSystem[] ps;

        private void Awake()
        {
            ps = GetComponentsInChildren<ParticleSystem>();
        }

        public void SetColor(int color)
        {
            foreach (var p in ps)
            {
                var mainModule = p.main;
                if (color == -1000)
                    mainModule.startColor = defaultColor;
                else if (color == -1001)
                    mainModule.startColor = jellyColor;
                else
                    mainModule.startColor = colors[color];
            }
        }
    }
}