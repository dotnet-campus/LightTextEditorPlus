namespace LightTextEditorPlus.Core.Document;

/// <summary>
/// 行高为行内最大字号乘以指定倍率。
/// </summary>
public sealed record FontSizeMultipleTextLineSpace(double Multiplier) : ITextLineSpacing;
