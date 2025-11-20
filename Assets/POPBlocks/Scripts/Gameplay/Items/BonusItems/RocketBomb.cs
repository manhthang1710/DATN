using System;
using System.Collections;
using POPBlocks.Scripts;
using POPBlocks.Scripts.Items;
using POPBlocks.Scripts.Items.BonusItems;
using POPBlocks.Scripts.LevelHandle;
using POPBlocks.Scripts.Pool;
using UnityEngine;
using UnityEngine.Events;

public class RocketBomb : MonoBehaviour
{
    public UnityEvent Exploded;
    public IEnumerator Explode(BonusItem item, float time, Vector3 position, Action callback)
    {
        yield return new WaitForSeconds(time);
        var effect = ObjectPooler.Instance.GetPooledObject("RocketAndBombExplode");
        var particlePoolHandler = effect.GetComponentInChildren<ParticlePoolHandler>();
        if (particlePoolHandler != null)
        {
            particlePoolHandler.Completed.AddListener(() =>
            {
                ObjectPooler.Instance.PutBack(effect);
            });
        }
        effect.transform.position = position;
        var list = Field.Instance.GetSquaresCross(item.pos);
        var rocketCenter = Field.Instance.CreateItem("Rocket", item.index, item.pos);
        for (int i = 0; i < list.Length; i++)
        {
            var square = list[i];
            if(square == null) continue;
            var rocket = ObjectPooler.Instance.GetPooledObject("Rocket");
            if (rocket)
            {
                rocket.GetComponent<Rocket>().SetHorizontal(i > 1);
                var targetPosition = Square.GetWorldPosition(square, rocket.GetComponent<Rocket>());
                rocket.GetComponent<Rocket>().pos = square.pos;
                rocket.transform.position = targetPosition;
                rocket.GetComponent<Rocket>().IgnoreTrigger = true;
                rocket.GetComponent<Rocket>().IsRefill = false;
                rocket.GetComponent<Rocket>().ActivateBonus(false, callback);
            }
        }
        rocketCenter.GetComponent<Rocket>().ActiveRocketTwoDirection(false, callback);
        rocketCenter.GetComponent<Rocket>().IgnoreTrigger = true;
        
        Exploded?.Invoke();
    }
}
