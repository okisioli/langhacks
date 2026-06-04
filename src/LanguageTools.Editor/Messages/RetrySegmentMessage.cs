using LanguageTools.Core.Models;
using LanguageTools.Editor.Models;

namespace LanguageTools.Editor.Messages;

public record RetrySegmentMessage(Segment Segment, Language? Language);
