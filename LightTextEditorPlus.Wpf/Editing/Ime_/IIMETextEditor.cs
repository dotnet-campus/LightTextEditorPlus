using System.Windows;

namespace LightTextEditorPlus.Editing
{
    /// <summary>
    /// 表示控件支持被输入法
    /// </summary>
    interface IIMETextEditor
    {
        /// <summary>
        /// 获取当前使用的字体名
        /// </summary>
        /// <returns></returns>
        string GetFontFamilyName();

        /// <summary>
        /// 获取编辑器局部坐标系中的输入光标矩形。
        /// </summary>
        Rect GetCaretBounds();
    }
}