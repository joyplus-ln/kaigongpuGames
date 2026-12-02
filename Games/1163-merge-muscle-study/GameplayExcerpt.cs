// 肌肉合成健身模拟器 · Merge Muscle Tycoon · AutoMerge.CheckSameLevel
// 两个台都必须有未被拖拽的拳手，找到同级组合后保存台位等待移动合并。
void CheckSameLevel()
{
    if (reachDestination == false||!GameValues.values.draggable||!UIPlayground.activeInHierarchy||mergeTimer<=0) return;
    GameObject[] platforms = GameObject.FindGameObjectsWithTag("Platform");
    foreach (GameObject plat in platforms)//dyet tat ca platform
    {
        if (plat.transform.childCount > 0)
            if (!plat.transform.GetChild(0).GetComponent<Monster>().beingDragged)
                foreach (GameObject otherplat in platforms)
                {
                    if (otherplat.transform.childCount > 0)
                        if (!otherplat.transform.GetChild(0).GetComponent<Monster>().beingDragged)
                            if (plat.GetComponent<Platform>().index != otherplat.GetComponent<Platform>().index)//xem vi tri platform co trung nhau
                            {
                                if (plat.transform.GetChild(0).GetComponent<Monster>().level == otherplat.transform.GetChild(0).GetComponent<Monster>().level)
                                {
                                    reachDestination = false;
                                    platform1 = plat.GetComponent<Platform>();
                                    platform2 = otherplat.GetComponent<Platform>();

                                    return;
                                }
                            }
                }
    }

}
