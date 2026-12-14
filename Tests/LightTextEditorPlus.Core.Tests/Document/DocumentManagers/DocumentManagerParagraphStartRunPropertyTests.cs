using System.Linq;
using LightTextEditorPlus.Core.Document;
using LightTextEditorPlus.Core.Document.Segments;
using LightTextEditorPlus.Core.TestsFramework;

namespace LightTextEditorPlus.Core.Tests.Document.DocumentManagers;

[TestClass]
public class DocumentManagerParagraphStartRunPropertyTests
{
    [TestMethod]
    public void ConsecutiveEmptyParagraphsKeepIndependentProperties()
    {
        var editor = TestHelper.GetLayoutTestTextEditor();
        editor.AppendText("a\r\n\r\n\r\nb");
        var document = editor.DocumentManager;
        var first = new ParagraphIndex(1);
        var second = new ParagraphIndex(2);
        var property = new LayoutOnlyRunProperty { FontSize = 32 };

        document.SetParagraphStartRunProperty(first, property);
        document.SetParagraphStartRunProperty(second, property with { FontSize = 48 });

        Assert.AreEqual(property, document.GetParagraphStartRunProperty(first));
    }

    [TestMethod]
    public void ChangingEmptyParagraphPreservesSelection()
    {
        var editor = TestHelper.GetLayoutTestTextEditor();
        editor.AppendText("a\r\n\r\nb");
        editor.SelectAll();
        var selection = editor.CurrentSelection;

        editor.DocumentManager.SetParagraphStartRunProperty(new ParagraphIndex(1), new LayoutOnlyRunProperty { FontSize = 48 });

        Assert.AreEqual(selection, editor.CurrentSelection);
    }

    [TestMethod]
    public void ClearedParagraphUsesNewFontSizeForLayout()
    {
        var editor = TestHelper.GetLayoutTestTextEditor();
        editor.AppendText("a");
        editor.SelectAll();
        editor.Backspace();

        editor.DocumentManager.SetParagraphStartRunProperty(new ParagraphIndex(0), new LayoutOnlyRunProperty { FontSize = 48 });

        var line = editor.GetRenderInfo().GetParagraphRenderInfoList().Single().GetLineRenderInfoList().Single();
        Assert.AreEqual(48d, line.LineLayoutData.LineContentSize.Height);
    }

    [TestMethod]
    public void AppendedTextInheritsLastEmptyParagraphProperty()
    {
        var editor = TestHelper.GetLayoutTestTextEditor();
        editor.AppendText("a\r\n");
        var index = new ParagraphIndex(1);
        var property = new LayoutOnlyRunProperty { FontSize = 48 };
        editor.DocumentManager.SetParagraphStartRunProperty(index, property);

        editor.AppendText("b");

        Assert.AreEqual(property, editor.DocumentManager.CurrentCaretRunProperty);
    }

    [TestMethod]
    public void NonEmptyParagraphKeepsFirstCharacterProperty()
    {
        var editor = TestHelper.GetLayoutTestTextEditor();
        editor.AppendText("a");
        var index = new ParagraphIndex(0);

        editor.DocumentManager.SetParagraphStartRunProperty(index, new LayoutOnlyRunProperty { FontSize = 48 });

        Assert.AreEqual(20d, editor.DocumentManager.GetParagraphStartRunProperty(index).FontSize);
    }
}
