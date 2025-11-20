

using DG.Tweening;
using TMPro;
using UnityEngine;

namespace POPBlocks.Scripts.GameGUI
{
    public class ScoreAnimation : MonoBehaviour
    {
        private TextMeshProUGUI textmesh;
        public float time = 1;
        public Vector3 animTarget = Vector2.up;
        private void Awake()
        {
            textmesh = GetComponent<TextMeshProUGUI>();
        }

        private void OnEnable()
        {
            textmesh.color = Color.white;
            transform.DOMove(transform.position + animTarget, time).OnComplete(()=>gameObject.SetActive(false));
            textmesh.DOColor(new Color(1, 1, 1, 0), time);
        }
    }
}