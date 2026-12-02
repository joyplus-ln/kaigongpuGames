// Kocheng Team Racing · 卡通车竞速 · CarManager.UpdateOpponentCarSpeedChange
// 明显领先时降速，明显落后时提速，处于正常距离且未使用道具才恢复原上限。
void UpdateOpponentCarSpeedChange()
{
	++changeSpeedCal;
	if(changeSpeedCal <40)
	{
		return;
	}

	changeSpeedCal=0;

	CarMove playerMove = carMoveList[0];
	for(int i=1;i<carMoveList.Count;++i)
	{
		CarMove oppCar = carMoveList[i];
		if(oppCar.moveLen>playerMove.moveLen+aheadSpeedDownDis )
		{
			oppCar.maxSpeed=playerMove.speed-speedUpChangeValue;
		}
		else if(oppCar.moveLen<playerMove.moveLen-aheadSpeedDownDis )
		{
			oppCar.maxSpeed=playerMove.speed+speedDownChangeValue;
		}else if( !oppCar.propCon.isSpeedUp  && !oppCar.propCon.isMushroom 
		         && !oppCar.propCon.isShapeShift && !oppCar.propCon.isSpeedAdd )
		{

			oppCar.maxSpeed= oppCar.origMaxSpeed;
		}
	}
}
