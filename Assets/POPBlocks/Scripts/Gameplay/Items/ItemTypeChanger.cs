

using POPBlocks.Scripts.LevelHandle;
using UnityEngine;

namespace POPBlocks.Scripts.Items
{
    public class ItemTypeChanger : MonoBehaviour
    {
        private Item item;

        private void Awake()
        {
            item = GetComponent<Item>();
        }

        public void SetRocket( bool hideInstantly = false)
        {
            SetType("Rocket", hideInstantly);
        }


        public void SetBomb( bool hideInstantly = false)
        {
            SetType("Bomb", hideInstantly);
        }

        public void SetPinwheel( bool hideInstantly = false)
        {
            SetType("Pinwheel", hideInstantly);
        }

        public void SetIngredient( bool hideInstantly = false)
        {
            SetType("Ingredient", hideInstantly);
        }

        public void SetIngredientBig( bool hideInstantly = false)
        {
            SetType("IngredientBig", hideInstantly);
        }

        public void SetBallItem( bool hideInstantly = false)
        {
            SetType("BallItem", hideInstantly);
        }

        public Item SetType(string name, bool hideInstantly = false)
        {
            if (hideInstantly)
                item.PutBackIntoPool();
            else
                item.DestroyItemStart(true, 0, true,"",false);
            var item1 = Field.Instance.CreateItem(name, item.index, item.pos);
            if (item1.bonus != null && item1.bonus.type == BonusItemTypes.Disco) item1.Color = item.Color;
            return item1;
        }
    }
}