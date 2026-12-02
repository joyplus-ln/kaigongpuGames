// Fish Rush! · 小鱼冲冲冲 · DragAndDrop.OnMouseUp
// 同级鱼才能生成高一级的鱼，目标鱼已达七级时会直接回位。
private void OnMouseUp()
{
    if (!Physics.Raycast(transform.position, transform.TransformDirection(Vector3.down), out RaycastHit hit))
    {
        SetPlace();
        return;
    }

    if (hit.transform.GetComponent<MergeFish>())
    {
        _mergeFish = hit.transform.GetComponent<MergeFish>();
        if (_mergeFish.level == 7)
        {
            SetPlace();
            return;
        }

        if (_mergeFish.level == transform.GetComponent<MergeFish>().level)
        {
            int lv = _mergeFish.level++;
            lv++;
            _mergeFish.place.empty = true;
            _place.empty = true;
            Merge(_mergeFish.place, lv);
            Destroy(_mergeFish.gameObject);
            Destroy(gameObject);
            return;
        }
        else
        {
            SetPlace();
        }

    }
    else
    if (hit.transform.GetComponent<Place>())
    {
        if (hit.transform.GetComponent<Place>().empty)
        {
            _place = hit.transform.GetComponent<Place>();
            SetPlace();
        }
        else SetPlace();
    }
    else
    {
        SetPlace();
    }
}
