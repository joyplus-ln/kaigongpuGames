// Infinite Runner Study · 无尽跑酷 · D3Controller.MoveForward
// 接地时启动起跳并按配置预备二段跳，空中再上滑消耗机会，下滑则触发快速落地。
	private void MoveForward() {
		speedMove = D3GameAttribute.gameAttribute.speed;

		if (characterController.isGrounded) {
			moveDir = Vector3.zero;
			if (directInput == DirectionInput.Up) {
				Jump();
				if (isDoubleJump) {
					jumpSecond = true;
				}
			}
		} else {
			if (directInput == DirectionInput.Down) {
				QuickGround();
			}
			if (directInput == DirectionInput.Up) {
				if (jumpSecond) {
					JumpSeccond();
					jumpSecond = false;
				}
			}

		}
		moveDir.z = 0;
		if (D3GUIManager.instance)
		{
			if (!D3GUIManager.instance.AutoRun)
			{
                if (D3GameAttribute.gameAttribute)
                {
                    D3GameAttribute.gameAttribute.Pause(true);
                }
                animationManager.PauseOn();
                StopPlayer = true;
				if (D3GUIManager.instance.ImgInfoToRun != null)
				{
                    D3GUIManager.instance.ImgInfoToRun.SetActive(true);
                }
            }
			else {
                moveDir += this.transform.TransformDirection(Vector3.forward * speedMove);
            }
		}
        moveDir.y -= gravity * Time.deltaTime;
        CheckSideCollision();
		characterController.Move((moveDir + direction) * Time.deltaTime);
	}
