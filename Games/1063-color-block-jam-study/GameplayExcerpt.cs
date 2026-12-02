// 色块消除 ColorBlockJam · Color Gate Workshop · LevelController.TryToCollectBlock
// 只有出口方向有效且方块通过自身入门检查时，才标记为已收集并沿出口方向移除。
public static void TryToCollectBlock(LevelBlockBehavior levelBlockBehavior, MovementMatrix movementMatrix, SimpleCallback onCollected = null)
{
    if (levelBlockBehavior != null)
    {
        IEnumerable<(GateDirection.Type, GateBehavior)> nearGates = LevelRepresentation.EnvironmentSpawner.NearGates(levelBlockBehavior, movementMatrix);
        foreach (var gates in nearGates)
        {
            GateBehavior gateBehavior = gates.Item2;
            GateDirection.Type direction = gates.Item1;

            if (direction != GateDirection.Type.None && gateBehavior != null)
            {
                GateDirection gateDirection = GateDirection.DIRECTIONS[(int)direction];

                bool isAllowedToGoThrough = levelBlockBehavior.OnGateEntered(gateBehavior, gateDirection);
                if (isAllowedToGoThrough)
                {
                    BlockClip blockClip = new BlockClip(levelBlockBehavior.MeshRenderer, gateBehavior.transform.position + gateDirection.ClipOffset, gateDirection.DirectionNormal);
                    BlockDestructionParticle blockDestructionParticle = new BlockDestructionParticle(levelBlockBehavior, levelBlockBehavior.ColorData.Material, gateBehavior, gateDirection);

                    int elementsSize = gateDirection.GetAlignedSize(levelBlockBehavior.Figure);

                    levelBlockBehavior.OnBlockCollected();
                    levelBlockBehavior.transform.DOMove(levelBlockBehavior.transform.position + gateDirection.GetMoveOffset(levelBlockBehavior.Figure), LevelController.BLOCK_MOVE_DURATION * elementsSize).SetEasing(LevelController.BLOCK_MOVE_EASE_TYPE).OnComplete(() =>
                    {
                        // Disable object
                        levelBlockBehavior.gameObject.SetActive(false);
                        levelBlockBehavior.DisableEffects();

                        blockClip.Destroy();
                        blockDestructionParticle.Stop();

                        if (LevelRepresentation.AllBlocksCleared)
                        {
                            GameController.GameComplete();
                        }

                        onCollected?.Invoke();
                    });


                    OnBlockDestructed(levelBlockBehavior);
                    OnBlockCollected(levelBlockBehavior, gateBehavior);
                }
            }
        }
    }
}
