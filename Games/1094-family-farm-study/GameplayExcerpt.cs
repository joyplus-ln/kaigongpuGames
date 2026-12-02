// Family Farm · 家庭农场 · CharactersAI.WorkOnFarm
// 推车已有材料时优先寻找匹配且无人占用的空田，否则缺料的空田会触发补料。
private void WorkOnFarm()
{
    if (_isWorking) return; 
    if (_workingFarms.Count>0&&!_isHarvesting&&!_isTakingMaterial)
    {
        int rnd = Random.Range(0, _workingFarms.Count);
        FarmSlot farmSlot= _workingFarms[rnd];
        if (farmSlot.workingFarmer != null) return;

        if (Cart.cart.Count > 0)
        {
            foreach (FarmSlot farm in _farmSlots)
            {
                if (farm.materialsNeeded.Length > 0 && farm.farmStatus == 0 && farm.workingFarmer == null)
                {

                    if (farm.materialsNeeded[0]/*tam*/ == Cart.cart[0].GetComponent<Product>().Goods.Id)
                    {
                        farmSlot = farm;
                        destination = farmSlot.AIWorkingSpot;

                        _isWorking = true;
                        _currentFarmWorkingOn = farmSlot;
                        return;
                    }

                }

            }
            Cart.Clear();
        }

        if (farmSlot.materialsNeeded.Length > 0 && farmSlot.farmStatus == 0)
        {
            if (Cart.cart.Count == 0)
            {
                GetMaterials();

                return;
            }

        }

        destination = farmSlot.AIWorkingSpot;
        _isWorking = true;
        _currentFarmWorkingOn = farmSlot;


    }
}
