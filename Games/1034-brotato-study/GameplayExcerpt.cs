// Brotato · 土豆兄弟本地研究工程 · w1.FindClosestEnemy
// 用距离平方同时比较射程和远近，扫描结束仍无目标时返回空值。
Transform FindClosestEnemy()
{
    Transform closestEnemy = null;
    float closestDistance = Mathf.Infinity;
    float detectionRangeSquared = detectionRange * detectionRange;

    // Get all enemy objects in the scene
    GameObject[] enemyObjects = GameObject.FindGameObjectsWithTag("AI");

    // Iterate through each enemy object
    foreach (GameObject enemyObject in enemyObjects)
    {
        // Calculate the distance squared between the current enemy and the target enemy
        float distanceSquared = (enemyObject.transform.position - transform.position).sqrMagnitude;

        // Check if the enemy is within the detection range
        if (distanceSquared <= detectionRangeSquared)
        {
            // Update the closest enemy if it is closer than the previous closest enemy
            if (distanceSquared < closestDistance)
            {
                closestEnemy = enemyObject.transform;
                closestDistance = distanceSquared;
            }
        }
    }

    return closestEnemy;
}
