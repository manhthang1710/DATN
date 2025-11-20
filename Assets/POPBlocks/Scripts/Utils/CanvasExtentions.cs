

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace POPBlocks.Scripts.Utils
{
    public static class CanvasExtensions
    {
        public static Vector2 WorldToCanvas(this Canvas canvas,
            Vector2 world_position,
            Camera camera = null)
        {
            var canvas_rect = canvas.GetComponent<RectTransform>();
            if (camera == null)
            {
                camera = Camera.main;
            }
 
            var viewport_position = camera.WorldToViewportPoint(world_position);
 
            return new Vector2((viewport_position.x * canvas_rect.sizeDelta.x) - (canvas_rect.sizeDelta.x * 0.5f),
                (viewport_position.y * canvas_rect.sizeDelta.y) - (canvas_rect.sizeDelta.y * 0.5f));
        }
        
        public static Rect GetWorldRect(this RectTransform rt) {
            // Convert the rectangle to world corners and grab the top left
            Vector2 scale = rt.lossyScale;
            Vector3[] corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            Vector3 topLeft = corners[0];
 
            // Rescale the size appropriately based on the current Canvas scale
            Vector2 scaledSize = new Vector2(scale.x * rt.rect.size.x, scale.y * rt.rect.size.y);
 
            return new Rect(topLeft, scaledSize);
        }

        public static bool IsPointerOverUIObject() {
            PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current);
            eventDataCurrentPosition.position = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventDataCurrentPosition, results);
            return results.Count > 0;
        }
    }
}