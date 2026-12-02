// 特技骑手 · Bike Arena Workshop · enemy_movement.adopt_player_speed
// 先在尚未同步时逐步减速，进入跟车阶段后根据前后距离选择贴近或追赶速度。
void adopt_player_speed()
{


	player_vel_magnitude = player.GetComponent<Rigidbody>().linearVelocity.magnitude;
	own_vel_magnitude=GetComponent<Rigidbody>().linearVelocity.magnitude;

	if (own_vel_magnitude> player_vel_magnitude  && !flag) 
	{
		if(wheel_r.motorTorque>0)
		{

		wheel_r.motorTorque -= 2.0f;
		own_vel_magnitude -= 0.5f;
		GetComponent<Rigidbody>().linearVelocity = GetComponent<Rigidbody>().linearVelocity.normalized * own_vel_magnitude;
		}
	} 
	else 
	{
		//print(	(rigidbody.velocity.normalized*player_vel_magnitude*0.9992f)+ " : "+(rigidbody.velocity.normalized*player_vel_magnitude*0.75f) );

		flag=true;

		if(transform.position.z-player.transform.position.z <0.25f)
		{

			transform.position=new Vector3(transform.position.x,transform.position.y,player.transform.position.z);
			//rigidbody.velocity=rigidbody.velocity.normalized*player_vel_magnitude*0.9995f;
			GetComponent<Rigidbody>().linearVelocity=GetComponent<Rigidbody>().linearVelocity.normalized*player_vel_magnitude*0.9992f;
		}
		else
		{
			//print ("here");
			wheel_r.motorTorque =wheel_r_player.motorTorque;
			GetComponent<Rigidbody>().linearVelocity=GetComponent<Rigidbody>().linearVelocity.normalized*player_vel_magnitude*player_patchup_speed;
		}
	}


		transform.position = new Vector3 (-3.8f,transform.position.y, transform.position.z);
	if (transform.position.y < -0.1f || transform.position.y>=2f) {
		transform.position = new Vector3 (-3.8f,0.1f, transform.position.z);
	}

}
