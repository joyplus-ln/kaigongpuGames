// 飞机大战雷霆战机（PlaneBattle） · Palyer_bullet.Update
// 计时器到点后只开放一次发射，当前弹型决定写入火力或角度参数。
void Update () {
	if (!Bulletshoot) {
					Bullettime += Time.deltaTime;
			if (Bullettime > speed) {
			Instantiate(Resources.Load<GameObject> ("preinstall_butlle/buttlevoice"));
							Bulletshoot = true;
							Bullettime = 0;
					}
			}
	switch (state) {
	case bullettype.one:
		if (Bulletshoot) {
			 bullet = Instantiate (Resources.Load<GameObject> ("preinstall_butlle/shell" + bulletS), transform.position, Quaternion.identity)as GameObject;
			bullet.transform.Find ("butlle").GetComponent<buttle> ().player = true;
			bullet.transform.Find ("butlle").GetComponent<buttle> ().buttlePower=bulletpower;
			Bulletshoot=false;
		}
		break;
	case bullettype.two:
		if (Bulletshoot) {
			bullet = Instantiate (Resources.Load<GameObject> ("preinstall_butlle/angle/shell" + bulletS), transform.position, Quaternion.identity)as GameObject;
			bullet.transform.Find ("butlle").GetComponent<buttle> ().player = true;
			bullet.transform.Find ("butlle").GetComponent<angle_buttle> ().agnel=agnel;
			bullet.transform.Find ("butlle").GetComponent<angle_buttle> ().L=L;
			Bulletshoot=false;
		}
		break;
			}
}
