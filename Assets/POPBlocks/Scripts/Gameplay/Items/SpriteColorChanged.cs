using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteColorChanged : MonoBehaviour
{
    public int color;

    public List<Color> Sprites = new List<Color>();

    public delegate void ColorChangeDel(int color);

    public event ColorChangeDel OnColorChanged;
    public SpriteRenderer spriteRenderer;

    public void SetColor(int _color)
    {
        spriteRenderer.color = Sprites[Mathf.Clamp(_color,0, Sprites.Count-1)];
        color = _color;
        OnColorChanged?.Invoke(_color);
    }
}
