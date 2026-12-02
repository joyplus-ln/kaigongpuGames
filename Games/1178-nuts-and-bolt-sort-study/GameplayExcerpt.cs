// Nut And Bolt Sort · 螺母排序 · PoleScript.checkRings
// 顶端被挡住或柱子为空时无法取出，向下扫描碰到不同颜色或阻挡位置就停止。
public List<GameObject> checkRings()
{
    if(Blocked && Rings.Count-1 == blocked_index)
    {
        return null;
    }

   else if (FilledPoleCount == 0  )
    {
        //  Debug.Log("no rings to move -- checks");
        return null;
    }

    else
    {
        int k = 0;


        List<GameObject> RingMovingList = new List<GameObject>();

        RingMovingList.Add(Rings[FilledPoleCount - 1]);
        if (Rings.Count > 1)
        {
            Ring_Movement lastRingColor = Rings[Rings.Count - 1].GetComponent<Ring_Movement>();
            int index = 0;
            if (Blocked)
            {
                index = blocked_index+1;
            }

            for (int i = Rings.Count - 2; i >= index; i--)
            {
                GameObject NextRing = Rings[i];
                Ring_Movement NextRingColor = NextRing.GetComponent<Ring_Movement>();
                if (NextRingColor.Colour == lastRingColor.Colour)
                {
                    k++;
                    RingMovingList.Add(NextRing);

                }
                else
                {
                    break;
                }
            }
        }
        NumberOfRingMoving = RingMovingList.Count;

        GameManager.instance.NumberOfRingsAvailable = RingMovingList.Count;

        return RingMovingList;
    }
}
