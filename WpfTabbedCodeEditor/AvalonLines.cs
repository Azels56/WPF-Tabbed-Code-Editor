using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Rendering;

namespace WpfTabbedCodeEditor
{
    /// <summary>
    /// Truncates visually rendered AvalonEdit lines beyond 400 characters with an ellipsis.
    /// </summary>
    public class AvalonLines : VisualLineElementGenerator
    {
        private const int MaxLineLength = 400;

        public override int GetFirstInterestedOffset(int startOffset)
        {
            DocumentLine lastDocumentLine = CurrentContext.VisualLine.LastDocumentLine;
            if (lastDocumentLine.Length > MaxLineLength)
            {
                int offset = lastDocumentLine.Offset + MaxLineLength - "...".Length;
                if (startOffset <= offset)
                {
                    return offset;
                }
            }
            return -1;
        }

        public override VisualLineElement ConstructElement(int offset)
        {
            return new FormattedTextElement("...", CurrentContext.VisualLine.LastDocumentLine.EndOffset - offset);
        }
    }
}
