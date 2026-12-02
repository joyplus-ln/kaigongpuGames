// Traffic Jam Escape · 拥堵突围计划 · Car.FixedUpdate
// 恢复通过倒序读取历史帧完成，回到起点后清掉上一轮轨迹。
void FixedUpdate()
{
    if (didHitSomeone)
        return;

    if (isrecording && isMoving)
    {
        positionHistory.Add(this.transform.position);
        rotationHistory.Add(this.transform.rotation);
    }

    if (isMoving)
    {
        if (isTurning)
        {
            // Calculate the rotation step
            step = overallSpeed * rotationSpeed * Time.deltaTime;

            // Rotate towards the target rotation using a linear interpolation
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, step);

            // Assuming targetRotation is the desired rotation and transform.rotation is the current rotation
            float angleDifference = Quaternion.Angle(transform.rotation, targetRotation);

            // Set a small threshold to consider the rotation as done
            float rotationThreshold = 0.1f;

            if (angleDifference < rotationThreshold)
            {
                NumberOfTurns--;

                isTurning = false;

                targetepointPosition = getTargetPoint();
            }
        }

        transform.position += overallSpeed * transform.forward * speed * Time.deltaTime;

        if (Vector3.Distance(this.transform.position, targetepointPosition) <= minDistanceToTurn && targetepointPosition != Vector3.zero)
        {
            ChangeDirection();
        }
    }

    if (isReseting)
    {
        timePassed += Time.deltaTime;

        if (timePassed >= 1.0 / playbackSpeed)
        {
            frameIndex--;

            this.transform.position = positionHistory[frameIndex];
            this.transform.rotation = rotationHistory[frameIndex];

            timePassed = 0f;
        }

        if (frameIndex <= 0)
        {
            isReseting = false;

            isrecording = true;

            positionHistory.Clear();
            rotationHistory.Clear();

            SetNumberOfTurns();
        }
    }
}
