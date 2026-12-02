// Pizza Ready · 披萨小店 · Customer.PayMoney
// 当前层放到第十个位置后，从第一格开始堆下一层并抬高钱堆基准。
public void PayMoney()
{
    int val = buyFoodCapacity * foodPrice;
    billingDesk.GetComponent<AudioSource>().Play();

    for (int i = 0; i < val; i++) 
    {
        int index = billingDesk.moneyPosCount;

        GameObject money = Instantiate(moneyPrefab, transform.position, moneyPrefab.transform.rotation);

        money.transform.DOJump(billingDesk.moneyPos[index].position, 4, 1, .4f)
        .OnComplete(delegate ()
        {
            billingDesk.money.Add(money);
        });

        if (billingDesk.moneyPosCount == 9) 
        {
            billingDesk.moneyPosCount = 0;

            Vector3 vec = billingDesk.moneyPosParent.position;
            vec.y += .2f;

            billingDesk.moneyPosParent.position = vec;
        }
        else
            billingDesk.moneyPosCount++;
    }
}
