// Stack Loom · 积木管列分类 · Core.CheckTubeCompletion
// 仓储型列不计入完成判定。普通列连续同类数必须等于槽位数。
private bool CheckTubeCompletion(TubeView tube)
{
    if (tube == null)
    {
        return false;
    }

    if (tube.Type.IsContainerTubeType())
    {
        return false;
    }

    var itemsInTube = _tubeItems[tube];

    if (itemsInTube.IsEmpty())
    {
        return false;
    }

    var itemsType = itemsInTube[0].Type;
    var counter = 0;
    var tubeSize = tube.Container.PointsAmount;

    for (int i = 0; i < itemsInTube.Count; i++)
    {
        var item = itemsInTube[i];
        if (itemsType == item.Type)
        {
            counter++;
        }
        else
        {
            break;
        }
    }

    return counter == tubeSize;
}
