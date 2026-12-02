// Prism Trail · 棱彩蛇径 · PlayerScript.OnTriggerEnter2D
// 障碍名称必须含有角色当前颜色标识才能安全通过，经过颜色带会更新这个标识。
	void OnTriggerEnter2D (Collider2D col)
	{

		if (col.name.Contains ("Finish")) 
		{
			currentlevel++;
			LevelComplete = true;
			if (currentlevel >= PlayerPrefs.GetInt ("LevelComplet")) {
				PlayerPrefs.SetInt ("LevelNo",PlayerPrefs.GetInt("LevelNo")+1);
			}
			manager.CompleteUI.SetActive (true);
			manager.MenuUI.SetActive (false);
			PlayerPrefs.SetInt ("LevelComplete" + manager.no ,1);
		}
		if (col.tag == "Obstacle") {
			if (col.name.Contains (gameObject.name)) {

			} else {

					Debug.Log (col.gameObject.GetComponent<SpriteRenderer> ().color + " " + GetComponent<SpriteRenderer> ().color);
					gameObject.SetActive (false);
					GameObject obs = Instantiate (Obstacles, transform.position, Quaternion.identity);
					var burst = obs.GetComponent<ParticleSystem>().main;
				burst.startColor = GetComponent<SpriteRenderer>().color;
					TrailRenderer[] tr = FindObjectsByType<TrailRenderer>(FindObjectsSortMode.None);
					for (int i = 0; i < tr.Length; i++) {
						tr [i].enabled = false;
					}
					dead = true;
					InvokeRepeating ("partAct", .015f, .015f);
                  	Invoke("Deading", 1.5f);              
				}

		}
		if (col.tag == "Red" || col.tag == "Blue" || col.tag == "Green" || col.tag == "Yellow") {          
			//col.gameObject.GetComponent<SetColor> ().StopThis ();
			col.gameObject.GetComponent<AudioSource> ().Play ();
			gameObject.name = col.tag;
			newColor = col.gameObject.GetComponent<SpriteRenderer> ().color;
			transform.GetComponent<SpriteRenderer> ().color = newColor;
			Transform lastTrail = transform.GetChild (2);
			transform.GetChild (2).parent = null;
			col.transform.GetChild (0).GetComponent<ParticleSystem> ().Play ();
			col.gameObject.GetComponent<SpriteRenderer> ().enabled = false;
			col.transform.GetChild (1).GetComponent<SpriteRenderer> ().enabled = false;
	//		col.transform.GetChild (2).GetComponent<SpriteRenderer> ().enabled = false;
			GameObject ab = Instantiate (Tral, lastTrail.position, Quaternion.identity);
			ab.transform.parent = transform;
			ab.transform.SetSiblingIndex (2);
			transform.GetChild (2).GetComponent<TrailRenderer> ().startColor = newColor;
			transform.GetChild (2).GetComponent<TrailRenderer> ().endColor = newColor;
			if (curentObs.Count > 4) {
				wapas ();
				print ("yoyo");
			}

		}
	}
