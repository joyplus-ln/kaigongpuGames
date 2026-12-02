// Nook Merge（合成小屋） · SelectionController.DropItem
// 占用格只有在已准备合成时触发合成事件，命中高亮的房间物件则提交摆放。
private void DropItem()
{
    var ray = _cameraGrid.ScreenPointToRay(_input.Player.TouchPosition.ReadValue<Vector2>());

    if (Physics.Raycast(ray, out var hit, 100, _layerCell))
    {
        var cell = hit.collider.GetComponent<Cell>();

        if (cell == _selectedCell || ReferenceEquals(cell.Item, null))
        {
            cell.Item = _selectedItem;
            _selectedItem.AnimationShow(false);

            ResetSelect();
            return;
        }

        if (!ReferenceEquals(cell.Item, null))
        {
            if (cell.ReadyMerge == true)
            {
                OnMergeEvent?.Invoke(cell.Item, _selectedItem, cell); 
            }
            else
            {
                _selectedCell.Item = cell.Item;
                cell.Item = _selectedItem;
                _selectedItem.AnimationShow(false);
            }

            ResetSelect();
            return;
        }
    }

    if (_currentRoomObject && _currentRoomObject.Highlight)
    {
        PoolManager.SetPool(_selectedItem);
        _currentRoomObject.Completed(true);
        ResetSelect();
        return;
    }

    _selectedCell.Item = _selectedItem;
    _selectedItem.AnimationShow(false);
    ResetSelect();
}
