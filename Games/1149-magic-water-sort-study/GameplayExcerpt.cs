// Magic Water Sort · 魔法倒水排序 · TubeController.StartColorTransfer
// 转移层数取顶部连续同色层数与目标瓶剩余容量的较小值。
public void StartColorTransfer()
{
    currentState = BOTTLE_STATE.MOVING;

    ChooseRotationPointAndDirection();

    numberOfColorToTransfer = Mathf.Min(numberOfTopColorLayers, 4 - bottleControllerRef.numberOfColorsInBottle);

    for (int i = 0; i < numberOfColorToTransfer; i++)
    {
        bottleControllerRef.bottleColors[bottleControllerRef.numberOfColorsInBottle + i] = topColor;
    }


    bottleControllerRef.UpdateColorOnShader();

    CalculateRotationIndex(4 - bottleControllerRef.numberOfColorsInBottle);


    bottleBodySR.sortingOrder += 10;
    bottleMaskSR.sortingOrder += 10;
    bottleHideSR.sortingOrder += 10;

    StartCoroutine(MoveBottle());
}
