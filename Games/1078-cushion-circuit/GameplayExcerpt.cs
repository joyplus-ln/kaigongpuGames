// Cushion Circuit（走位台球） · ShotPowerScript.ReleasePull
// 力度用拖动距离与有效行程的绝对比例计算，换算成整数后只有大于零才启动击球。
    public void ReleasePull() {

        if (!GameManager.Instance.stopTimer && cueScript.isServer) {


            Invoke("deactivate", 0.5f);
            deactivateDone = true;
            cueScript.steps = (int)(50 * Mathf.Abs((cue.transform.position.y - initialPos.y) / (posEnd.transform.position.y - initialPos.y)));
            if (cueScript.steps > 0) {

				print ("shot the cue");
                anim.Play("ShotPowerAnimation");
                cueScript.shouldShot = true;
                cueScript.startShoot = true;
                cueMain.GetComponent<Renderer>().enabled = false;
				GlobalGameHandler.isShoot = true;

				GameControllerScript.gameController.pausebtn.Play ("pausebtnAnim");
				GameControllerScript.gameController.accuracy.Play ("accuracyAnim");
				GameControllerScript.gameController.ballpots.Play ("ballpotOut");
				GameControllerScript.gameController.ballHide.SetActive (false);
            }

            cue.transform.position = initialPos;
            cueMain.transform.position = initMainCuePos;
            shotColorIndicator.GetComponent<SpriteRenderer>().color = initColor;
        } else {
			print ("ahmed2");
            Invoke("deactivate", 0.5f);
            deactivateDone = true;
            resetCue();
        }

    }
