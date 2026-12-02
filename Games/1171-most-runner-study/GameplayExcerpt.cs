// Stridefield Workshop · MOST 跑酷模板 · MOST_Gate.ParseGateText
// 数字门先读运算符和数值，再折算旧格式末尾的 k，解析失败时保留文字。
public static ParsedGateValue ParseGateText(string rawText)
{
    string text = (rawText ?? string.Empty).Trim();
    if (text.Length == 0)
        return MakeCustomParsed(string.Empty);

    bool boolValue;
    if (TryParseBooleanText(text, out boolValue))
        return MakeBooleanParsed(boolValue);

    GateOperator op;
    char sign = text[0];
    if (!TrySignToOperation(sign, out op))
        return MakeCustomParsed(text);

    string valuePart = text.Substring(1).Trim();
    int legacyKCount = 0;
    while (valuePart.EndsWith("k", StringComparison.OrdinalIgnoreCase))
    {
        legacyKCount++;
        valuePart = valuePart.Substring(0, valuePart.Length - 1).TrimEnd();
    }

    float value;
    if (!TryParseFloat(valuePart, out value))
        return MakeCustomParsed(text);

    value = ApplyLegacyKMultiplier(op, value, legacyKCount);

    string custom = string.Empty;
    bool booleanPlaceholder = false;
    NormalizeValue(ref op, ref value, ref custom, ref booleanPlaceholder);

    return new ParsedGateValue
    {
        Operation = op,
        Value = value,
        BooleanValue = booleanPlaceholder,
        CustomText = custom,
        IsMath = IsMathOperator(op),
        IsBoolean = op == GateOperator.Boolean
    };
}
