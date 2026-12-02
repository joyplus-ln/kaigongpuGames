// CedarCart Market（雪松超市） · MarketView.UpgradeShop
// 先保存部门的商品与研究进度，新对象接管顾客和员工后才删除旧对象并刷新寻路。
public void UpgradeShop(string _zone)
{
    _saveModel.zones[_zone].productIndex = generatorControllers[_zone].ProductIndex;
    _saveModel.zones[_zone].level = generatorControllers[_zone].level;
    _saveModel.zones[_zone].researchLevel = generatorControllers[_zone].researchLevel;

    GameObject _visual = (GameObject)Instantiate(Resources.Load("supermarket/" +
               GamePlaySytem.instance._generatorStaticModels[_zone]._visualLevelPrefab + "_" + (_saveModel.zones[_zone].productIndex + 1)));

    _visual.transform.position = GetTransformForZone(_zone).position;
    _visual.transform.parent = parkingPosition.parent;
    _visual.transform.rotation = marketPosition.rotation;
    GeneratorModel _model = _visual.GetComponent<GeneratorModel>();
    _model.Init(_saveModel.zones[_zone], GamePlaySytem.instance._generatorStaticModels[_zone]);
    GameObject lastFruit = generatorControllers[_zone].gameObject;
    generatorControllers[_zone].HideAllProgress();

    _model.RefreshPeopleInQueue(lastFruit.GetComponent<GeneratorModel>()._queueList);
    _model.RefreshEmployees(lastFruit.GetComponent<GeneratorModel>()._employeeList);


    Destroy(lastFruit);
    AstarPath.active.Scan();
    generatorControllers.Remove(_zone);
    generatorControllers.Add(_zone, _model);
}
