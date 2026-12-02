// My Gym Empire · 我的健身帝国 · StackController.CheckIfStackHasItem
// 只消耗一件与需求类型一致的物品，交付时清除顾客需求并重排携带堆叠。
public void CheckIfStackHasItem(Customer customer)
{
   foreach (var obj in stackObjects)
   {
      if (obj.itemType==customer.customerNeed)
      {
         var item = obj;
         item.transform.parent = null;
         stackObjects.Remove(obj);
         customer.customerNeed = CustomerNeed.Nothing;
         customer.CustomerDemandGiven(obj.income);
         ReArrangeStack();
         item.transform.DOJump(customer.transform.position, 2, 1, .5f).OnComplete(() =>
         { 
            Destroy(item.gameObject);
         });
         return;
      }
   }

}
