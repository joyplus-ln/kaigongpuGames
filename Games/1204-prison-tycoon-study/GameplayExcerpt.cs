// Prison Tycoon · 监狱建造大亨 · MoveToConsumerState.FindMinStack
// 从启用的消费工作站收集候选，按物品数量排序后前往排在最前的站点。
private IEnumerator FindMinStack()
{
    while (true)
    {
        for (int i = 0; i < Assistant.ConsumersItemCreators.Count; i++)
        {
            if (Assistant.ConsumersItemCreators[i].gameObject.activeInHierarchy)
                _stackPresenters.Add(Assistant.ConsumersItemCreators[i]);
        }

        _stackPresenters = _stackPresenters.OrderBy(consumer => consumer.Count).ToList();
        _target = _stackPresenters[0].transform;
        Assistant.ChangeTargetTransform(_target);
        Assistant.Move(_target.transform.position + _offset);

        yield return new WaitForSeconds(_delay);
    }
}
