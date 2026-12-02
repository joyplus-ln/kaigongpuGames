// My Mini Mart · 我的小小超市 · Player.OnTriggerStay
// 未满货架每次接收一件品类匹配的携带货物，收银区则一次取走当前柜台钱堆。
private void OnTriggerStay(Collider other)
{
    if (other.GetComponent<FoodPlaceManager>())
    {
        FoodPlaceManager shelf = other.GetComponent<FoodPlaceManager>();

        if (shelf.collectedFoods.Count < shelf.collectFoodCapacity)
        {
            int collectedFoodCount = _PlayerManager.collectedFood.Count - 1;

            if (collectedFoodCount >= 0)
            {
                for (int i = _PlayerManager.collectedFood.Count - 1; i >= 0; i--)
                {
                    if (_PlayerManager.collectedFood[i].foodName == shelf.shelfFoodName)
                    {
                        removedAnyFood = true;
                        _PlayerManager.collectedFood[i].PlaceFood(shelf.shelfTopTransform);
                        AudioManager.Instance.Play("FoodPlace");

                        shelf.collectedFoods.Add(_PlayerManager.collectedFood[i]);
                        _PlayerManager.collectedFood[i].transform.parent = shelf.transform;
                        shelf.MoveShelfTopTransform();

                        _PlayerManager.collectedFood[i].goToCustomer = true;
                        _PlayerManager.collectedFood.Remove(_PlayerManager.collectedFood[i]);
                        break;
                    }
                }

                if (removedAnyFood)
                {
                    Transform foodCollectPos = _PlayerManager.foodCollectPos;

                    foodCollectPos.localPosition = _PlayerManager.initialFoodCollectPos;

                    foreach (Food food in _PlayerManager.collectedFood)
                    {
                        food.transform.localPosition = foodCollectPos.localPosition;
                        foodCollectPos.localPosition = new Vector3(foodCollectPos.transform.localPosition.x, foodCollectPos.transform.localPosition.y + 1, foodCollectPos.transform.localPosition.z);
                    }

                    removedAnyFood = false;
                }
            }
        }
    }

    if (other.CompareTag("BillingDeskCollider"))
    {
        if (_BillingDesk.money.Count > 0)
        {
            foreach (GameObject money in _BillingDesk.money)
            {
                money.transform.DOJump(transform.position, 4, 1, .4f)
                .OnComplete(delegate ()
                {
                    _GameManager.AddMoney(5);
                    AudioManager.Instance.Play("MoneyCollect");
                    Destroy(money);
                });
            }

            _BillingDesk.money = new List<GameObject>();
            _BillingDesk.moneyPosCount = 0;

            Vector3 vec = _BillingDesk.moneyPosParent.position;
            vec.y = 2;

            _BillingDesk.moneyPosParent.position = vec;
        }
    }
}
