// Pebblepath Workshop · 连连看 · Map.checkPaire
// 同行或同列先试直线，最后的 U 形检查还可以补查绕行路径。
bool checkPaire(Vec2 POS1, Vec2 POS2, bool showPath){
	if (POS1 == null)
		return false;
	if (POS2 == null) {
		return false;
	}
	if (POS1.C == POS2.C) {
		if (check_vertical (POS1, POS2, showPath)) {
			return true;
		}
	} else if (POS1.R == POS2.R) {
		if (check_horizontal (POS1, POS2, showPath)) {
			return true;
		}
	}else if(checkL(POS1, POS2, showPath)){
		return true;
	} else if(checkZ (POS1, POS2, showPath)){
		return true;
	}

	if (checkU(POS1, POS2, showPath)){
		return true;
	}
	return false;
}
