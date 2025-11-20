using POPBlocks.Scripts.LevelHandle;
using POPBlocks.Scripts.Pool;
using UnityEngine;

namespace POPBlocks.Scripts.Items
{
    public class OverlapItem : Item
    {
        [HideInInspector] public Item itemUnder;
        // [HideInInspector] public SortingGroup sortingGroup;
        // [HideInInspector] public Vector2Int pos;
        // [HideInInspector] public SpriteRenderer sr;
        [Header("Item don't fall")] public bool fixedItem;
        [Header("Item under can be activated by touch")]
        public bool canBeTouch;
        [Header("Destroy along with item inside")]
        public bool destroyWithItem;
        public Item ItemUnder => Field.Instance.items[index];
        // set => itemUnder = value;
        // public override void Awake()
        // {
        //     sortingGroup = GetComponent<SortingGroup>();
        //     sr = GetComponentInChildren<SpriteRenderer>();
        //     base.Awake();
        // }

        public override void ActivateItem()
        {
            ItemUnder?.ActivateItem();
        }

        public override void DestroyItemStart(bool noScore = false, float delay = 0, bool noEffect = false, string effectName = "", bool destroyAround = false)
        {
            if(ItemUnder == null)
                DestroyObstacle(this);
            else
                ItemUnder.DestroyItemStart();
        }

        protected override void DestroyObstacle(Item item)
        {
            LevelManager.Instance.DestroySpriteEvent(sr[0].sprite, transform.position, this, null,
                canCreateSpriteTarget);
            Field.Instance.overlapItems[index] = null;
            if (ItemUnder != null) ItemUnder.touchable = true;
            base.DestroyObstacle(item);
            if (itemsParticles != null)
            {
                var overrideEffect = itemsParticles.name;
                var obj = ObjectPooler.Instance.GetPooledObject(overrideEffect);
                if (obj == null) obj = Instantiate(itemsParticles);
                obj.transform.position = transform.position;
                var particlePoolHandler = obj.GetComponentInChildren<ParticlePoolHandler>();
                if (particlePoolHandler != null)
                {
                    particlePoolHandler.Completed.AddListener(() =>
                    {
                        ObjectPooler.Instance.PutBack(obj);
                    });
                }
            }
            ObjectPooler.Instance.PutBack(gameObject);
        }
        
    }
}