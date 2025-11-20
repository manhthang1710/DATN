

using System.Collections.Generic;
using UnityEngine;

// [ExecuteAlways]
namespace POPBlocks.Scripts.Items
{
    public class ColorComponent : MonoBehaviour
    {
        public int color;

        public List<Sprite> Sprites = new List<Sprite>();

        public delegate void ColorChangeDel(int color);

        public event ColorChangeDel OnColorChanged;
        public SpriteRenderer spriteRenderer;
        private ColorComponent[] colorComponents;
        public bool RandomColorOnAwake = true;
        public bool CanUseColor;

        private void Awake()
        {
            colorComponents = GetComponentsInChildren<ColorComponent>();
        }

        private void OnEnable()
        {
            if (RandomColorOnAwake)
                RandomizeColor(new int[0]);
        }


        public void SetColor(int _color)
        {
            spriteRenderer.sprite = Sprites[Mathf.Clamp(_color,0, Sprites.Count-1)];
            color = _color;
            OnColorChanged?.Invoke(_color);
        }

        public void RandomizeColor(int[] exceptColors)
        {
            color = ColorGenerator.GenColor(LevelManager.Instance.maxColors, exceptColors);
            SetColor(color);
            foreach (var i in colorComponents) i.SetColor(color);
        }
    }
}