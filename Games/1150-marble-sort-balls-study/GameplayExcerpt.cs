// Marblewick Studio · 弹球分类 · ConveyorManager.CheckNoSpaceAvailable
// 全部孔位占满且连续两次找不到同色队首盒时触发重试，有空位或找到接收盒就清零计数。
public void CheckNoSpaceAvailable()
{        
    if (conveyorHoles.Count == 0) return;

    bool allFilled = true;
    for (int i = 0; i < conveyorHoles.Count; i++)
    {
        if (conveyorHoles[i] == null) continue;

        if (!conveyorHoles[i].isFilled) { allFilled = false; break; }
        if (!conveyorHoles[i].transform.GetComponentInChildren<Ball>()) { allFilled = false; break; }
    }

    if (!allFilled)
    {
        retryCount = 0;
        return;
    }

    HashSet<Material> holeBallMaterials = new HashSet<Material>();
    for (int i = 0; i < conveyorHoles.Count; i++)
    {
        if (conveyorHoles[i] == null) continue;

        Ball b = conveyorHoles[i].transform.GetComponentInChildren<Ball>();
        if (b)
        {

                holeBallMaterials.Add(b.GetComponent<MeshRenderer>().sharedMaterial);

        }
    }

    bool hasMatchingBox = false;

    // Find all active boxes dynamically to ensure list is up to date and includes all boxes
    Box[] allBoxes = FindObjectsByType<Box>(FindObjectsSortMode.None);

    if (ballBoxSpawner != null && ballBoxSpawner.queueStartPoints != null)
    {
        int queueCount = ballBoxSpawner.queueStartPoints.Count;
        for (int qi = 0; qi < queueCount; qi++)
        {
            Box frontBox = null;
            float maxY = float.NegativeInfinity;

            foreach (Box box in allBoxes)
            {
                if (box != null && box.queueIndex == qi)
                {
                     float y = box.transform.position.y;
                     if (y > maxY)
                     {
                         maxY = y;
                         frontBox = box;
                     }
                }
            }

            if (frontBox != null && frontBox.ballPoints.Count > 0 && frontBox.rend != null)
            {
                if (holeBallMaterials.Contains(frontBox.rend.sharedMaterial))
                {
                    hasMatchingBox = true;
                    break;
                }
            }
        }
    }


    if (!hasMatchingBox)
    {
        retryCount++;
        if (retryCount == 2)
        {
            Debug.Log("not enough space");
            FindFirstObjectByType<GameManager>().Retry();
        }
    }
    else
    {
        retryCount = 0;
    }
}  
