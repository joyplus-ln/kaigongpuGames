// Farming Survival（2D Farming Game） · CropsManager.Grow
// 每推进一阶段就停止计时并让地块重新进入待浇水状态，各品种的下一阶段时长单独设置。
void Grow(Crop crop)
{
    if (crop.timerIsRunning) //if watered - timer is running
    {
        if (crop.timeRemaining > 0)
        {
            crop.timeRemaining -= Time.deltaTime; //counting down
            //Debug.Log(DisplayTime(crop.timeRemaining));
        }
        else
        {
            if (crop.name == "Parsley(Clone)") //parsley has less states of grow
            {
                //update state
                if (crop.state == crop.state0)
                    crop.state = crop.state1;
                else if (crop.state == crop.state1)
                    crop.state = crop.state2;
                else if (crop.state == crop.state2)
                    crop.state = crop.state3;
                else if (crop.state == crop.state3)
                    crop.state = crop.state4;

                cropTilemap.SetTile(crop.position, crop.state); //change a tile on tilemap with crops to next state
                groundTilemap.SetTile(crop.position, toWater); //change a tile on tilemap with ground to waterable


                crop.timerIsRunning = false; //timer stops counting
                if (crop.state != crop.state4)
                {
                    crop.timeRemaining = 60; //time to next state
                }
            }
            else
            {
                //update state
                if (crop.state == crop.state0)
                    crop.state = crop.state1;
                else if (crop.state == crop.state1)
                    crop.state = crop.state2;
                else if (crop.state == crop.state2)
                    crop.state = crop.state3;
                else if (crop.state == crop.state3)
                    crop.state = crop.state4;
                else if (crop.state == crop.state4)
                    crop.state = crop.state5;

                cropTilemap.SetTile(crop.position, crop.state); //change a tile on tilemap with crops to next state
                groundTilemap.SetTile(crop.position, toWater); //change a tile on tilemap with ground to waterable

                crop.timerIsRunning = false; //timer stops counting
                if (crop.state != crop.state5)
                {
                    if (crop.name == "Corn(Clone)")
                        crop.timeRemaining = 120; //time to next state
                    if (crop.name == "Potato(Clone)")
                        crop.timeRemaining = 90; //time to next state
                    if (crop.name == "Strawberry(Clone)")
                        crop.timeRemaining = 90; //time to next state
                    if (crop.name == "Tomato(Clone)")
                        crop.timeRemaining = 60; //time to next state
                }
            }

        }
    }
}
