using DG.Tweening;
using POPBlocks.Scripts.LevelHandle;
using UnityEngine;

namespace POPBlocks.Scripts
{
    public class CameraHandler : MonoBehaviour
    {
        public Field field;
        [SerializeField] private RectTransform rect;
        public Transform pivot;
        private Vector3 savepos;
        private bool shake;
        private bool isSetup = false;

        private void Start()
        {
            SetupCamera();
        }
        
        private void LateUpdate()
        {
            if (!isSetup && field.worldRect != Rect.zero)
            {
                SetupCamera();
                isSetup = true;
            }
        }

        private void SetupCamera()
        {

            if (field.worldRect == Rect.zero) return;
            var camera = GetComponent<Camera>();

            var fieldRect = field.worldRect;
            var centerRect = GetWorldRect(rect, rect.lossyScale);

            float widthRatio = fieldRect.width / centerRect.width;
            float heightRatio = fieldRect.height / centerRect.height;

            float targetRatio = Mathf.Max(widthRatio, heightRatio);

            camera.orthographicSize *= targetRatio;

            var rectPosition = (Vector3)((Vector2)rect.position - field.GetCenter());
            var targetPos = camera.transform.position - rectPosition;
            transform.position = new Vector3(targetPos.x, targetPos.y, -10);
            DOVirtual.DelayedCall(1.5f, BeginGame).SetLink(gameObject);
        }
        
        private void BeginGame()
        {
            savepos = transform.position;
            LevelManager.Instance.GameState = GameState.PrepareTutorial;
        }

        public void Shake()
        {
            if (shake) return;
            shake = true;
            transform.DOShakePosition(0.2f, Vector3.one, 10, 180).OnComplete(() =>
            {
                transform.position = savepos;
                shake = false;
            }).SetLink(gameObject);
        }

        private Rect GetWorldRect(RectTransform rt, Vector2 scale)
        {
            // Convert the rectangle to world corners and grab the top left
            Vector3[] corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            Vector3 topLeft = corners[0];

            // Rescale the size appropriately based on the current Canvas scale
            Vector2 scaledSize = new Vector2(scale.x * rt.rect.size.x, scale.y * rt.rect.size.y);

            return new Rect(topLeft, scaledSize);
        }
    }
}