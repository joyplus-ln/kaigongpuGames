// Clue Corners · 角落线索 · GameControllers.Raycast2DWithOrder
// 优先取排序层 ID 更小的精灵，同层再比较排序值，取值更大的命中对象。
public static RaycastHit2D Raycast2DWithOrder(Vector2 origin, Vector2 direction, float distance = Mathf.Infinity, int layerMask = Physics2D.DefaultRaycastLayers) // Select the object with the highest order
{
    RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, distance, layerMask);

    if (hits.Length > 0) //Only function if we actually hit something
    {
        int closestItem = 0; //Set our top hit to a default of the first index in our "hits" array, in case there are no others
        int lowestLayerID = int.MaxValue;
        int highestSortingOrder = int.MaxValue;

        for (int i = 0; i < hits.Length; i++) //Loop for every extra item the raycast hit
        {
            SpriteRenderer myRenderer = hits[i].transform.GetComponent<SpriteRenderer>();
            if (myRenderer == null)
            {
                break; // if transform has no SpriteRenderer, we leave it out
            }

            int currentLayerID = myRenderer.sortingLayerID; //Store SortingLayerID of the current item in the array being accessed

            if (currentLayerID < lowestLayerID) //If the SortingLayerID of the current array item is lower than the previous lowest
            {
                lowestLayerID = currentLayerID; //Set the "Previous Value" to the current one since it's lower, as it will become the "Previous Lowest" on the next loop
                closestItem = i; //Set our topHit with the Array Index value of the current closest Array item, since it currently has the highest/closest SortingLayerID
                highestSortingOrder = myRenderer.sortingOrder; //Store SortingOrder value of the current closest object, for comparison next loop if we end up going to the "else if"
            }
            else if (currentLayerID == lowestLayerID)
            {
                if (myRenderer.sortingOrder > highestSortingOrder)
                { //If SortingLayerID are the same, then we need to compare SortingOrder. If the SortingOrder is lower than the one stored in the previous loop, then update values
                    closestItem = i;
                    highestSortingOrder = myRenderer.sortingOrder;
                }
            }
        }
        return hits[closestItem];
    }
    else
    {
        return Physics2D.Raycast(origin, direction, distance, layerMask);
    }
}
