// 汉堡店 · Burger Workshop · LevelGenerator.SideMealOrder
// 每次抽取后都移除该配菜候选项，保证同一订单内不重复抽配菜。
	void SideMealOrder(int numberOfSideFoodOrders)
	{
		for(int i=0;i<numberOfSideFoodOrders;i++)
		{
			int sideFoodNumber = UnityEngine.Random.Range(0,allPosiblleSideFoodOrders.Count);
//			Debug.Log("SideFoodNumber "+allPosiblleSideFoodOrders[sideFoodNumber]);
			sideFoodOrders.Add(allPosiblleSideFoodOrders[sideFoodNumber]);
			allPosiblleSideFoodOrders.RemoveAt(sideFoodNumber);


//			Debug.Log("SIDE FOOD ORDER ".Colored(Colors.green)+sideFoodOrders[i]);
//			sideFoodOrders.Add(sideFoodNumber);
			SideFoodOrder.transform.GetChild(sideFoodOrders[i]-1).GetComponent<Image>().sprite = SideFoodSprites[sideFoodOrders[i]-1];
		}
		sideFoodOrdersBackUp = new List<int> (sideFoodOrders);

//		for(int i=0;i<numberOfSideFoodOrders;i++)
//		{
//			Debug.Log("SIDE FOOD ORDER ".Colored(Colors.green)+sideFoodOrders[i]);
//			Debug.Log("SIDE FOOD ORDER BACK UP ".Colored(Colors.green)+sideFoodOrdersBackUp[i]);
//		}

		if(numberOfSideFoodOrders>0)
		{
			if(hintsPowerActive)
			{
				sideFoodHintsHolder.transform.GetChild(sideFoodOrders[0]-1).GetChild(0).GetChild(0).gameObject.SetActive(true);
			}
			else if(tutorial)
			{
				sideFoodHintsHolder.transform.GetChild(sideFoodOrders[0]-1).GetChild(0).GetChild(0).gameObject.SetActive(true);
			}
		}
	}
