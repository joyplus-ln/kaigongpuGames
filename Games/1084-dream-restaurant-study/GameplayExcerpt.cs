// Dream Restaurant 3D · 梦幻餐厅经营店 · PlayerManager.OnTriggerStay
// 从背包末尾倒序检查，只给尚未出餐的满员桌交付同名食物，随后下移剩余堆叠。
private void OnTriggerStay(Collider other)
{
    if (other.gameObject.CompareTag("Table"))
    {
        Table table = other.GetComponent<Table>();
        print("Check");
        if (table.isFull)
        {
            int i = -1;
            for (int k = collectedFood.Count - 1; k >= 0; k--)
            {
                if (!table.isFoodDelivered)
                {
                    i++;
                    if (collectedFood[k].foodName == table.orderedFoodName)
                    {
                        collectedFood[k].PayCash(table.tableTopTramsform);
                        FindObjectOfType<AudioManager>().Play("FoodServe");

                        table.isFoodDelivered = true;

                        collectedFood.Remove(collectedFood[k]);

                        for (int j = k; j < collectedFood.Count; j++)
                        {
                            collectedFood[j].DownYPose();
                        }
                        break;
                    }
                }
            }
        }         
    }
}
