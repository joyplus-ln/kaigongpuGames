// Train Surfers · 地铁跑酷小女孩 · SwipeControls.swipeDirection
// 先依据屏幕宽度过滤短滑动，再用位移方向和斜率区分横滑与竖滑。
    private SwipeDirection swipeDirection()
    {
	    //calculate the slope of the swipe
	    inputX = fFinalX - fInitialX;
	    inputY = fFinalY - fInitialY;
	    slope = inputY / inputX;
	    //calculate the distance of tap start and end
	    fDistance = Mathf.Sqrt( Mathf.Pow((fFinalY-fInitialY), 2) + Mathf.Pow((fFinalX-fInitialX), 2) );

	    if (fDistance <= (Screen.width/fSensitivity))//higher the dividing factor higher the sensitivity
		    return SwipeDirection.Null;

	    if (inputX >= 0 && inputY > 0 && slope > 1)//first octant JUMP
	    {		
		    return SwipeDirection.Jump;
            //Debug.Log("lên");
            //return 0;
        }
	    else if (inputX <= 0 && inputY > 0 && slope < -1)//eighth octant  JUMP
	    {
            //Debug.Log("lên");
            //return 0;

             return SwipeDirection.Jump;
        }
        else if (inputX > 0 && inputY >= 0 && slope < 1 && slope >= 0)//second octant  RIGHT
	    {
            //Debug.Log("phải");
            //return 0;

            return SwipeDirection.Right;

        }
        else if (inputX > 0 && inputY <= 0 && slope > -1 && slope <= 0)//third octant  RIGHT
	    {
     //       Debug.Log("pahair");
     //       return 0;

            return SwipeDirection.Right;
	    }
	    else if (inputX < 0 && inputY >= 0 && slope > -1 && slope <= 0)//seventh octant  LEFT
	    {
            //Debug.Log("trái");
            //return 0;

            return SwipeDirection.Left;
	    }
	    else if (inputX < 0 && inputY <= 0 && slope >= 0 && slope < 1)//sixth octant  LEFT
	    {
            //Debug.Log("trái");
            //return 0;

            return SwipeDirection.Left;
	    }
	    else if (inputX >= 0 && inputY < 0 && slope < -1)//fourth octant  DUCK
	    {
            //Debug.Log("nam ");
            //return 0;

            return SwipeDirection.Duck;
	    }
	    else if (inputX <= 0 && inputY < 0 && slope > 1)//fifth octant  DUCK
	    {
            //Debug.Log("nam ");
            //return 0;
            return SwipeDirection.Duck;
	    }//end of else if

	    return SwipeDirection.Null;	
    }//end of SwipeDirection function
