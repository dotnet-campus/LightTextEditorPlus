using System.Linq;
using LightTextEditorPlus.Core.Document;
using LightTextEditorPlus.Core.Document.Segments;
using LightTextEditorPlus.Core.Document.UndoRedo;
using LightTextEditorPlus.Core.TestsFramework;

using MSTest.Extensions.Contracts;

namespace LightTextEditorPlus.Core.Tests.Document.DocumentManagers;

[TestClass()]
public class DocumentManagerSetParagraphPropertyTests
{
    [DataTestMethod]
    [DataRow(0)]
    [DataRow(1)]
    public void FontSizeMultipleLineSpaceAppliesToFirstLineAndEmptyParagraph(int paragraphIndex)
    {
        var editor = TestHelper.GetTextEditorCore();
        var document = editor.DocumentManager;
        document.SetStyleTextRunProperty<LayoutOnlyRunProperty>(p => p with { FontSize = 20 });
        editor.AppendText("a\r\n");
        var index = new ParagraphIndex(paragraphIndex);
        var property = document.GetParagraphProperty(index) with
        {
            LineSpacing = TextLineSpacings.FontSizeMultipleLineSpace(1.42)
        };

        document.SetParagraphProperty(index, property);

        var paragraph = editor.GetRenderInfo().GetParagraphRenderInfoList().ElementAt(paragraphIndex);
        var line = paragraph.GetLineRenderInfoList().Single();
        Assert.AreEqual(28.4, line.LineLayoutData.LineContentSize.Height, 0.0001);
    }

    [TestMethod]
    public void FontSizeMultipleLineSpaceTracksFontSizeChanges()
    {
        var editor = TestHelper.GetTextEditorCore();
        var document = editor.DocumentManager;
        editor.AppendText("a");
        var index = new ParagraphIndex(0);
        var property = document.GetParagraphProperty(index) with
        {
            LineSpacing = TextLineSpacings.FontSizeMultipleLineSpace(1.42)
        };
        document.SetParagraphProperty(index, property);

        editor.SelectAll();
        document.SetRunProperty<LayoutOnlyRunProperty>(p => p with { FontSize = 36 }, editor.CurrentSelection);

        var paragraph = editor.GetRenderInfo().GetParagraphRenderInfoList().Single();
        var line = paragraph.GetLineRenderInfoList().Single();
        Assert.AreEqual(51.12, line.LineLayoutData.LineContentSize.Height, 0.0001);
    }

    [ContractTestCase()]
    public void TestSetParagraphLayout()
    {
        "设置文本的段落属性时，会触发文本的重新排版".Test(() =>
        {
            // Arrange
            var testRenderManager = new TestRenderManager();
            var textEditorCore = TestHelper.GetTextEditorCore(new TestPlatformProvider()
            {
                RenderManager = testRenderManager,
            });

            // 创建段落，用于后续测试
            textEditorCore.AppendText(TestHelper.PlainNumberText);

            // 记录渲染次数，用于后续更改段落属性之后对比
            var currentRenderCount = testRenderManager.RenderCount;

            // Action

            var paragraphProperty = textEditorCore.DocumentManager.StyleParagraphProperty with
            {
                LineSpacing = new MultipleTextLineSpace(123),
            };

            textEditorCore.DocumentManager.SetParagraphProperty(new ParagraphIndex(0), paragraphProperty);

            // Assert
            // 单元测试里面文本的重布局都是 TestPlatformProvider 立刻执行，调用修改段落属性之后，即可立刻触发重布局
            Assert.AreEqual(1, testRenderManager.RenderCount - currentRenderCount);
        });
    }

    [ContractTestCase()]
    public void TestSetParagraphProperty()
    {
        "给一个包含两段的文本设置段落属性，设置第二个段落的段落属性，不会影响到第一个段落，且可以撤销恢复".Test(() =>
        {
            // Arrange
            var undoRedoProvider = new TestTextEditorUndoRedoProvider();
            var testPlatformProvider = new TestPlatformProvider()
            {
                UndoRedoProvider = undoRedoProvider,
            };
            var textEditorCore = TestHelper.GetTextEditorCore(testPlatformProvider);
            textEditorCore.SetUndoRedoEnable(false, "先关闭撤销重做，来做一些初始化，减少初始化影响");
            // 创建段落，用于后续测试
            textEditorCore.AppendText("123\r\n123");
            ParagraphProperty oldProperty = textEditorCore.DocumentManager.GetParagraphProperty(new ParagraphIndex(1));
            textEditorCore.SetUndoRedoEnable(true, "开启撤销重做，用于测试行为");

            // Action
            // 设置第二个段落的段落属性
            var lineSpacing = 10253; // 用来标识段落
            var paragraphProperty = textEditorCore.DocumentManager.StyleParagraphProperty with
            {
                LineSpacing = TextLineSpacings.MultipleLineSpace(lineSpacing)
            };

            textEditorCore.DocumentManager.SetParagraphProperty(new ParagraphIndex(1), paragraphProperty);

            // Assert
            // 第二个段落被更改了
            var firstParagraphProperty = textEditorCore.DocumentManager.GetParagraphProperty(new ParagraphIndex(1));
            Assert.AreSame(paragraphProperty, firstParagraphProperty);

            // 不会影响到第一个段落
            var secondParagraphProperty = textEditorCore.DocumentManager.GetParagraphProperty(new ParagraphIndex(0));
            Assert.AreNotSame(paragraphProperty, secondParagraphProperty);

            // 测试撤销重做
            Assert.AreEqual(1, undoRedoProvider.UndoOperationList.Count);
            undoRedoProvider.Undo();
            Assert.AreSame(oldProperty, textEditorCore.DocumentManager.GetParagraphProperty(new ParagraphIndex(1)));

            // 不会影响到第一个段落
            Assert.AreSame(secondParagraphProperty, textEditorCore.DocumentManager.GetParagraphProperty(new ParagraphIndex(0)));

            // 恢复一下
            undoRedoProvider.Redo();
            Assert.AreSame(paragraphProperty, textEditorCore.DocumentManager.GetParagraphProperty(new ParagraphIndex(1)));

            // 不会影响到第一个段落
            Assert.AreSame(secondParagraphProperty, textEditorCore.DocumentManager.GetParagraphProperty(new ParagraphIndex(0)));
        });

        "给一个包含两段的文本设置段落属性，设置第一个段落的段落属性，不会影响到第二个段落，且可以撤销恢复".Test(() =>
        {
            // Arrange
            var undoRedoProvider = new TestTextEditorUndoRedoProvider();
            var testPlatformProvider = new TestPlatformProvider()
            {
                UndoRedoProvider = undoRedoProvider,
            };
            var textEditorCore = TestHelper.GetTextEditorCore(testPlatformProvider);
            textEditorCore.SetUndoRedoEnable(false, "先关闭撤销重做，来做一些初始化，减少初始化影响");
            // 创建段落，用于后续测试
            textEditorCore.AppendText("123\r\n123");
            ParagraphProperty oldProperty = textEditorCore.DocumentManager.GetParagraphProperty(new ParagraphIndex(0));
            textEditorCore.SetUndoRedoEnable(true, "开启撤销重做，用于测试行为");

            // Action
            // 设置第一个段落的段落属性
            var lineSpacing = 10253; // 用来标识段落
            var paragraphProperty = textEditorCore.DocumentManager.StyleParagraphProperty with
            {
                LineSpacing = TextLineSpacings.MultipleLineSpace(lineSpacing)
            };

            textEditorCore.DocumentManager.SetParagraphProperty(new ParagraphIndex(0), paragraphProperty);

            // Assert
            // 第一个段落被更改了
            var firstParagraphProperty = textEditorCore.DocumentManager.GetParagraphProperty(new ParagraphIndex(0));
            Assert.AreSame(paragraphProperty, firstParagraphProperty);

            // 不会影响到第二个段落
            var secondParagraphProperty = textEditorCore.DocumentManager.GetParagraphProperty(new ParagraphIndex(1));
            Assert.AreNotSame(paragraphProperty, secondParagraphProperty);

            // 测试撤销重做
            Assert.AreEqual(1, undoRedoProvider.UndoOperationList.Count);
            undoRedoProvider.Undo();
            Assert.AreSame(oldProperty, textEditorCore.DocumentManager.GetParagraphProperty(new ParagraphIndex(0)));

            // 不会影响到第二个段落
            Assert.AreSame(secondParagraphProperty, textEditorCore.DocumentManager.GetParagraphProperty(new ParagraphIndex(1)));

            // 恢复一下
            undoRedoProvider.Redo();
            Assert.AreSame(paragraphProperty, textEditorCore.DocumentManager.GetParagraphProperty(new ParagraphIndex(0)));

            // 不会影响到第二个段落
            Assert.AreSame(secondParagraphProperty, textEditorCore.DocumentManager.GetParagraphProperty(new ParagraphIndex(1)));
        });
    }
}
