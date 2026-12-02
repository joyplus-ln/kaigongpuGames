// Perfect Hotel · 完美旅店 · UnitInRoomState.OnTick
// 有空厕位就直接前往，厕位满但有排队位置时排队，两者均不可用时离场。
private void OnTick()
{
    _stayDuration -= Time.deltaTime;

    if (_stayDuration > 0f) return;

    _gameManager.CustomerRoomMap.Remove(_unit);

    var toilet = _gameManager.FindToilet(_unit.Area);
    if (toilet != null)
    {
        var cabineResult = toilet.GetAvailableCabine();
        if (cabineResult != null)
        {
            _unit.SwitchToState(new UnitWalkToCabineState(toilet, cabineResult));
        }
        else
        {
            var place = toilet.Line.GetAvailablePlace();
            if (place != null)
            {
                toilet.Line.PlaceUnitMap[place] = _unit;
                _unit.SwitchToState(new UnitWalkState(place.transform.position));

            } else _unit.SwitchToState(new UnitWalkToRemoveState(_levelView.UnitRemovePoint.transform.position));
        }

    }
    else _unit.SwitchToState(new UnitWalkToRemoveState(_levelView.UnitRemovePoint.transform.position));
}
