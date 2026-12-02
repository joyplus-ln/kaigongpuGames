// Zoo Bubble Rescue · 动物泡泡龙 · GameController.ComputingPopBubble
// 同色连通组至少有三颗才加入消除列表，命中即消道具则按自身规则单独收集。
void ComputingPopBubble()
{
    m_popLatticesList.Clear();
    if (hitLatticeData != null)
    {
        Lattice.LatticeLayer standarLayer = hitLatticeData.addLattice.GetStandardItemLayer();
        GameItem standarGameItem = standarLayer == null ? null : standarLayer.layerObject.GetComponent<GameItem>();
        Item standarItem = standarGameItem == null ? null : standarGameItem.item;
        if (hitLatticeData.hitLattice.y >= computingY)
        {
            //================Match Item======================
            PopBubbleLattices newPopLattices = new PopBubbleLattices();
            List<Lattice> thisLattices = latticeMatrix.GetAroundSameLattices(hitLatticeData.addLattice);

            if (thisLattices.Count >= 3)
            {
                newPopLattices.AddRangeLattice(thisLattices);
                newPopLattices.isMatch = true;
                newPopLattices.popItem = standarItem;
                for (int i = 0; i < thisLattices.Count; i++)
                {
                    thisLattices[i].isInPopCompose = true;
                }
                m_popLatticesList.Add(newPopLattices);
            }

            //================Hit Item======================
            List<Lattice> aroundLattice = latticeMatrix.GetAroundLattices(hitLatticeData.addLattice);
            PopBubbleLattices hitPopItems = new PopBubbleLattices();
            for (int i = 0; i < aroundLattice.Count; i++)
            {
                Lattice thisLattice = aroundLattice[i];
                if (thisLattice.IsHitPopLattice())
                {
                    hitPopItems.AddLattice(thisLattice);
                    thisLattice.isInPopCompose = true;
                }
            }

            if (hitLatticeData.addLattice.IsHitPopLattice())
            {
                hitPopItems.AddLattice(hitLatticeData.addLattice);
                hitLatticeData.addLattice.isInPopCompose = true;
            }

            if (hitPopItems.latticeCount > 0)
            {
                hitPopItems.popItem = standarItem;
                m_popLatticesList.Add(hitPopItems);
            }
        }
    }

    if (m_popLatticesList.Count > 0)
        SetGamingStatus(GamingStatus.PopBubble);
    else
    {
        SetGamingStatus(GamingStatus.MoveItemRoot);

        if(hitLatticeData != null)
            AddForceToLattice(hitLatticeData.addLattice, 0, 0.5f);
    }
}
