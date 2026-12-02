// Brookwork · 水流解密 · BlockController.OnRotateSetData
// 按旋转方向更新旧水道的端点，匹配端点对时忽略顺序，再替换对应的水流对象。
public void OnRotateSetData(Mesh mesh, List<WaterWay> waterWays, string rotateBlock)
{
    GetComponent<MeshFilter>().mesh = mesh;
    _waterWays = waterWays;

    foreach (var item in _waterControllers)
    {
        item.Key.FirstPoint = GamePlayManager.Instance.OnRotateSetWaterWay(item.Key.FirstPoint);
        item.Key.SecondPoint = GamePlayManager.Instance.OnRotateSetWaterWay(item.Key.SecondPoint);
    }

    var listShowWater = new List<WaterWay>();
    foreach (var item in waterWays)
    {
        foreach (var item1 in _waterControllers)
        {
            if((item1.Key.FirstPoint == item.FirstPoint && item1.Key.SecondPoint == item.SecondPoint) ||
               (item1.Key.FirstPoint == item.SecondPoint && item1.Key.SecondPoint == item.FirstPoint))
            {
                listShowWater.Add(item);
            }
        } 
    }

    var oldWater = new List<WaterWay>(_waterControllers.Keys.ToList());
    foreach (var item in listShowWater)
    {
        var waterController = Instantiate(item.waterObject,transform.position, Quaternion.Euler(transform.eulerAngles), this.transform)
            .GetComponent<WaterController>();

        waterController.transform.localPosition = Vector3.zero;
        waterController.ShowMaterial(true,WaterWayPoint.None, _blockType);
        _waterControllers.Add(item, waterController);
    }

    foreach (var item in oldWater)
    {
        Destroy(_waterControllers[item].gameObject);
        _waterControllers.Remove(item);
    }

    rotateBlockName = rotateBlock;
}
