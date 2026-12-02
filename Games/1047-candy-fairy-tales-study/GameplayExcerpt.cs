// 甜蜜童话冒险消除 · Candy Fairy Workshop · MatchThreeSwapRule.FindMoves
// 每格只向右和向上试换以避免重复记录，预设的炸弹组合单独赋予高优先级。
internal List<Move> FindMoves() {
    List<Move> moves = new List<Move>();

    Solution solution;
    int potential;

    Side[] asixes = new Side[] { Side.Right, Side.Top };

    Type chipType = typeof(IChip);
    BombMix mix;

    foreach (Side asix in asixes) {
        foreach (Slot slot in Slot.allActive.Values) {
            if (slot[asix] == null) continue;
            if (!chipType.IsAssignableFrom(slot.GetCurrentType()) || !chipType.IsAssignableFrom(slot[asix].GetCurrentType())) continue;

            if (!slot.chip || !slot[asix].chip || !slot[asix].isActiveSlot) continue;
            Move move = new Move();
            move.from = slot.position;
            move.to = slot[asix].position;

            Pair<string> pair = new Pair<string>(slot.chip.name, slot[asix].chip.name);

            mix = bombMixes.FirstOrDefault(x => x.pair == pair);
            if (mix != null) {
                move.potencial = 1000;
                move.solution = new Solution();
                move.solution.contents.Add(slot.chip);
                move.solution.contents.Add(slot[asix].chip);
                moves.Add(move);
                continue;
            }


            if (slot.chip is IColored && slot[asix].chip is IColored && (slot.chip as IColored).color == (slot[asix].chip as IColored).color)
                continue;

            AnalizSwap(move);

            Dictionary<Slot, Solution> solutions = new Dictionary<Slot, Solution>();

            Slot[] cslots = new Slot[2] { slot, slot[asix] };
            foreach (Slot cslot in cslots) {
                solutions.Add(cslot, null);

                potential = 0;
                solution = MatchAnaliz(cslot);
                if (solution != null) {
                    solutions[cslot] = solution;
                    potential = solution.potential;
                }

                move.potencial += potential;
            }

            if (solutions[cslots[0]] != null && solutions[cslots[1]] != null)
                move.solution = solutions[cslots[0]].potential > solutions[cslots[1]].potential ? solutions[cslots[0]] : solutions[cslots[1]];
            else
                move.solution = solutions[cslots[0]] ?? solutions[cslots[1]];

            AnalizSwap(move);

            if (move.potencial > 0) moves.Add(move);
        }
    }

    return moves;
}
