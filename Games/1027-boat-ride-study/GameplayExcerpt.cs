// Boat Ride · 船只竞速 · BoatControllers.Update
// 键盘、倾斜感应和触屏共用同一转向量，转向越急，当前前进速度扣得越多。
void Update() {
    //Move according to the wave variables
    if (isOver || !isStarted) {
        if (graphic) {
            graphic.position = new Vector3(graphic.position.x,graphicsPosition.y + Mathf.Sin(Time.time * waveFrequency) * waveHeight, graphic.position.z);

        }

        return;
    }
    //Get input based on control type
    switch (controlType) {
        case ControlTypes.Keyboard: horizontalInput = Input.GetAxis("Horizontal"); break;
        case ControlTypes.Accelerometer: horizontalInput = Mathf.Clamp(Input.acceleration.x * 3.0f, -1.0f, 1.0f); break;
        case ControlTypes.TapControls: horizontalInput = TapControlValue(horizontalInput); break;
    }
    //move graphic
    if (graphic)
    {
        graphic.position = new Vector3(graphic.position.x, graphic.position.y + Mathf.Sin((Time.time * waveFrequency)*Time.timeScale) * waveHeight, graphic.position.z);
        transform.eulerAngles = new Vector3(0.0f, Mathf.LerpAngle(transform.eulerAngles.y, maxTurnAngle * horizontalInput, turnSpeed * Time.deltaTime), -20.0f * horizontalInput);
    }
    //rotate rotors
    foreach (Transform rotor in rotors)
    {
        if (rotor)
        {
            rotor.Rotate(Vector3.forward * rotorSpeed);
        }
    }
    //move boat based on input
    transform.position += Vector3.right * (turnSpeed * horizontalInput * Time.deltaTime);
    transform.position = new Vector3(transform.position.x, defaultPosition, transform.position.z);

    //control speed an score
    if (!speedManager)
    {
        Debug.LogWarning("Speed Manager not assigned");
    }

    if (speedManager.holdUpSpeed <= speedManager.maxSpeed)
        speedManager.holdUpSpeed += Time.deltaTime * 0.16f;

    speedManager.speed = speedManager.holdUpSpeed - (Mathf.Abs(horizontalInput) * 5.0f);

    score += speedManager.speed * Time.deltaTime;

    if (scoreText) {
        scoreText.text = "Score : " + score.ToString("F0"); 
    }

    if (speedManager.speed < 0.0f) {
        speedManager.speed = 0.0f;
    }
}
