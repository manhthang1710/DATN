

using System.Collections.Generic;
using POPBlocks.Scripts.Items;
using UnityEngine;

namespace POPBlocks.Scripts
{
    public class Icon : MonoBehaviour
    {
        public List<SpriteIcon> sprites = new List<SpriteIcon>();
        public SpriteRenderer spriteRenderer;
        public ColorComponent colorComponent;
        private int iconNum;
        private int color;
        private Item item;
        private void Awake()
        {
            item = GetComponentInParent<Item>();
            colorComponent.OnColorChanged += OnColorChanged;
            item.OnSetLayer += SetLayer;
            item.OnMatch += SetIcon;
        }

        private void OnEnable()
        {
            colorComponent.OnColorChanged += OnColorChanged;
            item.OnSetLayer += SetLayer;
            item.OnMatch += SetIcon;
        }

        private void OnDisable()
        {
            colorComponent.OnColorChanged -= OnColorChanged;
            item.OnSetLayer -= SetLayer;
            item.OnMatch -= SetIcon;
        }

        public void SetLayer(int layer)
        {
            spriteRenderer.sortingOrder = layer;
        }

        private void OnColorChanged(int color)
        {
            this.color = color;
            UpdateIcon();
        }

        public void SetIcon(int i)
        {
            iconNum = i;
            UpdateIcon();
        }

        void UpdateIcon()
        {
            spriteRenderer.sprite = sprites[iconNum]._sprites[color];
        }
    }

    [System.Serializable]
    public class SpriteIcon
    {
        public Sprite[] _sprites;
    }
}