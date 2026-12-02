// 考古专家 · Dino Museum · PlayerSc.CollectBone
// 每块化石先进入总收集清单，再按是否仍为脏污状态进入待清洁或已清洁清单。
public void CollectBone(BoneSc bone)
{
    bone.Collect(backPack.transform);

    collectedBones.Add(bone);

    if (bone.currentState==BoneSc.BoneState.dirty)
    {
        dirtyBones.Add(bone);
    }
    else
    {
        cleanedBones.Add(bone);
    }

    Invoke("UpdateBackPackSize", .5f);


}
