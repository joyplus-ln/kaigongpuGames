// Keybound Rooms（寻钥密室） · CraftSystem.deleteItems
// 数量刚好足够时移除材料记录和关联物件，数量更多时只扣除配方用量。
public void deleteItems(Item item)
{
    for (int i = 0; i < blueprintDatabase.blueprints.Count; i++)
    {
        if (blueprintDatabase.blueprints[i].finalItem.Equals(item))
        {
            for (int k = 0; k < blueprintDatabase.blueprints[i].ingredients.Count; k++)
            {
                for (int z = 0; z < itemInCraftSystem.Count; z++)
                {
                    if (itemInCraftSystem[z].itemID == blueprintDatabase.blueprints[i].ingredients[k])
                    {
                        if (itemInCraftSystem[z].itemValue == blueprintDatabase.blueprints[i].amount[k])
                        {
                            itemInCraftSystem.RemoveAt(z);
                            Destroy(itemInCraftSystemGameObject[z]);
                            itemInCraftSystemGameObject.RemoveAt(z);
                            ListWithItem();
                            break;
                        }
                        else if (itemInCraftSystem[z].itemValue >= blueprintDatabase.blueprints[i].amount[k])
                        {
                            itemInCraftSystem[z].itemValue = itemInCraftSystem[z].itemValue - blueprintDatabase.blueprints[i].amount[k];
                            ListWithItem();
                            break;
                        }
                    }
                }
            }
        }
    }
}
