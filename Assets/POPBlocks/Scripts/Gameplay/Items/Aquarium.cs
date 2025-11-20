using System.Linq;
using DG.Tweening;
using POPBlocks.Scripts.LevelHandle;
using POPBlocks.Scripts.Pool;
using UnityEngine;

namespace POPBlocks.Scripts.Items
{
    public class Aquarium : Item
    {
        [SerializeField] private Sprite fishSprite;
        public GameObject fishEffect;
        public AudioSource audioSource;

        public override void Awake()
        {
            canCreateSpriteTarget = true;
            audioSource = GetComponent<AudioSource>();
            base.Awake();
        }

        public override void DestroyItemStart(bool noScore, float delay = 0, bool noEffect = false, string effectName = "", bool destroyAround = false)
        {
            DestroyObstacle(this);
        }

        public void Deactive()
        {
            if (animator != null)
            {
                alwaysTouch = false;
                touchable = false;
                activated = true;
                fakeAnimationOnTouch = false;
                animator.SetTrigger("full");
            }
        }

        void CheckDone(TargetObject targetObject)
        {
            DOVirtual.DelayedCall(1f, () =>
            {
                if (targetObject.IsDone())
                {
                    var allFish = Field.Instance.items
                        .Where(i => i is Aquarium && i != this)
                        .ToList();

                    if (allFish.Count > 0)
                    {
                        foreach (var fish in allFish)
                        {
                            if (fish is Aquarium aquarium)
                            {
                                aquarium.Deactive();
                            }
                        }
                    }
                    Deactive();
                }
            }).SetLink(gameObject);
        }

        protected override void DestroyObstacle(Item itemDestroyed)
        {
            var targetObject = LevelManager.Instance.targetObjects.Where(i=>i.TargetBind.sprites.Any(x=>x==fishSprite));
            if(targetObject.Any())
            {
                if (!targetObject.First().IsDone())
                {
                    audioSource.Play();
                    LevelManager.Instance.DestroySpriteEvent(fishSprite, transform.position, this, null, canCreateSpriteTarget);
                    var obj = ObjectPooler.Instance.GetPooledObject(fishEffect.name);
                    if (obj == null)
                        obj = Instantiate(fishEffect);
                    obj.transform.position = transform.position + Vector3.up * 1;
                    var particlePoolHandler = obj.GetComponentInChildren<ParticlePoolHandler>();
                    if (particlePoolHandler != null)
                    {
                        particlePoolHandler.Completed.AddListener(() =>
                        {
                            ObjectPooler.Instance.PutBack(obj);
                        });
                    }
                }

                CheckDone(targetObject.First());
            }
        }
    }
}