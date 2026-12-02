// Lumber Mill · 木材厂模拟器 · Taker.GetResource
// 进入堆放分支后，新增货物使数量达到上限时会标记收料台已满并检查游戏状态。
public void GetResource(GameObject _object)
{
    // if(isCollectionDone){
    //     UnityEditor.EditorApplication.isPaused = true;
    // }

    if(!isCollectionDone){
        TakedObjects.Add(_object);

        TakedObjectsCount = TakedObjects.Count;
        CounterText.text = TakedObjectsCount + "/" + MaxTakerCount;

        _object.transform.position = TakerPositions[TakedObjectsCount - 1].position;

    }else{

        TakedObjects.Add(_object);

        if(TakedObjectsCount == (MaxTakerCount-1)){
            isFull = true;
            GameManager.instance.checkStatusGame();
        }

        TakedObjectsCount = TakedObjects.Count;
        CounterText.text = TakedObjectsCount + "/" + MaxTakerCount;
        _object.transform.localPosition = stackPosition[TakedObjectsCount - 1];




    }
    // resource to resource action
    if (isTakerAndGiver && giver != null)
        StartConverting();

    OnTaked.Invoke();

    // if(isCollectionDone){

    // }
}
