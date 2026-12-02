// 缠绕的绳子 · Knot Path Workshop · PlaceChecker.PlaceHandle
// 落点确定后清空附近孔位，并关闭本次拖动的落点检测器。
public void PlaceHandle()
{
    UpdateSelectedHole();
    handleElement.PlaceTheHandle(_handleGridElement != null ? _handleGridElement.GetPosition() : handleElement._lastPos);
    SelectHole(null);
    nearbyHoles.Clear();
    GetComponent<Collider>().enabled = false;
}
