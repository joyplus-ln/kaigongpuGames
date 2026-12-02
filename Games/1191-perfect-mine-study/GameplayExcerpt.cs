// My Perfect Mine · Block.CheckAllSide
// 射线只查矿块层，任意一侧没有命中，就把对应侧标记成未被堵住。
public bool CheckAllSide()
{
    int Index = LayerMask.NameToLayer("Block");
    int layerMask = 1 << Index;
    RaycastHit hit;

    bool results = false;

    //Check forward
    Ray ray = new Ray(RayPointForward.position, -transform.forward);
    if (!Physics.Raycast(ray, out hit, RayDistance, layerMask))
    {
        haveBlockForward = false;
        results = true;
    }
    else
    {
        haveBlockForward = true;
    }
    //Check left
    ray = new Ray(RayPointLeft.position, -transform.right);
    if (!Physics.Raycast(ray, out hit, RayDistance, layerMask))
    {
        haveBlockLeft = false;
        results = true;
    }
    else
    {
        haveBlockLeft = true;
    }
    //Check right
    ray = new Ray(RayPointRight.position, transform.right);
    if (!Physics.Raycast(ray, out hit, RayDistance, layerMask))
    {
        haveBlockRight = false;
        results = true;
    }
    else
    {
        haveBlockRight = true;
    }
    //Check back
    ray = new Ray(RayPointBack.position, transform.forward);
    if (!Physics.Raycast(ray, out hit, RayDistance, layerMask))
    {
        haveBlockBack = false;
        results = true;
    }
    else
    {
        haveBlockBack = true;
    }

    return results;
}
