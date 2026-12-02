// Farm Block · 动物滑动与配对 · AnimalManager.RemoveTwoAnimalsWithSameId
// 从随机起点向数组末尾扫描，任一编号累积到两个下标即提交移除并结束。
private void RemoveTwoAnimalsWithSameId() //If Slots are empty, UFO will remove Same Two Animals
{
    // Dictionary to track animal counts by their IDs
    Dictionary<int, List<int>> animalIdToIndexes = new Dictionary<int, List<int>>();

    // Collect the indexes of animals with the same IDs
    for (int i = Random.Range(0, spawnedAnimals.Length); i < spawnedAnimals.Length; i++)
    {
        AnimalController animalController = spawnedAnimals[i].GetComponent<AnimalController>();
        if (animalController != null)
        {
            int animalId = animalController._Animal_Id;

            // Add the index to the list corresponding to the animalId
            if (!animalIdToIndexes.ContainsKey(animalId))
            {
                animalIdToIndexes[animalId] = new List<int>();
            }
            animalIdToIndexes[animalId].Add(i);

            // If we found two animals with the same ID, proceed with removal
            if (animalIdToIndexes[animalId].Count == 2)
            {
                RemoveTwoAnimalsConsecutively(animalIdToIndexes[animalId][0], animalIdToIndexes[animalId][1]);
                return; // Exit once we've removed two animals
            }
        }
    }
}
