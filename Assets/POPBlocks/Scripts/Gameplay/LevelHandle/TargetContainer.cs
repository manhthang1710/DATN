using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace POPBlocks.Scripts.LevelHandle
{
    public class TargetContainer : MonoBehaviour
    {
        public GameObject targetPrefab;
        public bool tempGUI;

        private void OnEnable()
        {
            StartCoroutine(PrepareTargets());
        }
        
        private int LoopLevel(int curLevel)
        {
            if (curLevel <= 90)
            {
                return curLevel;
            }
            else
            {
                var loopStart = 40;
                var loopEnd = 90;
                
                var loopRange = loopEnd - loopStart + 1;
                var loopOffset = (curLevel - 91) % loopRange;
                return loopStart + loopOffset;
            }
        }

        private IEnumerator PrepareTargets()
        {
            List<TargetSprite> targets = new List<TargetSprite>();

            if (LevelManager.Instance == null)
            {
                var level = Resources.Load<Level>("Levels/Level_" + LoopLevel(PlayerData.Instance.CurrentLevel));
                
                foreach (var target in level.targets)
                {
                    var targetSprite = new TargetSprite();
                    for (var i = 0; i < target.target.targetSprites.Count; i++)
                    {
                        if (target.count.values[i] == 0 && !target.target.countFromField) continue;
                        var spr = target.target.targetSprites[i];
                        targetSprite.sprites.Add(spr.icon);
                        if (spr.uiSprite)
                        {
                            targetSprite.count = target.count.values[i];
                            targetSprite.countFromField = target.target.countFromField;
                            targetSprite.sprites.AddRange(target.target.targetSprites.Where(x => !x.uiSprite).Select(x => x.icon).ToList());
                            targetSprite.prefab = target.target.prefab;
                            targets.Add(targetSprite);
                            targetSprite = new TargetSprite();
                        }
                    }
                }
                AddTargets(targets);
            }
            else
            {
                yield return new WaitUntil(() => Field.Instance);
                yield return new WaitUntil(() => Field.Instance.targets.Any());
                AddTargets(Field.Instance.targets);
            }
        }

        private void AddTargets(List<TargetSprite> instanceTargets)
        {
            foreach (var target in instanceTargets)
            {
                var g = Instantiate(targetPrefab, transform, true);
                g.transform.localPosition = Vector3.zero;
                g.transform.localScale = Vector3.one;
                var targetObject = g.GetComponent<TargetObject>();
                if (targetObject != null)
                {
                    targetObject.TargetBind = target;
                    targetObject.image.sprite = target.sprites[0];
                    if (targetObject.sprites.Count > 0)
                    {
                        var hash = target.sprites[0].GetHashCode();
                        var indexOf = targetObject.sprites.FindIndex(x => x.GetHashCode() == hash);
                        targetObject.Type = indexOf;
                    }
                    // targetObject.image.SetNativeSize();
                    if (!tempGUI)
                    {
                        LevelManager.Instance?.targetObjects.Add(targetObject);
                        if (target.prefab != null)
                        {
                            // targetObject.image.transform.localPosition += Vector3.up * 20;
                            targetObject.image.transform.localScale = Vector3.one * 1.0f;
                        }
                    }
                }
            }
        }
    }
}