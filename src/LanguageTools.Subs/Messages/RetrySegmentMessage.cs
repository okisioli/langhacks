using LanguageTools.Core.Models;
using LanguageTools.Subs.Models;

namespace LanguageTools.Subs.Messages;

public record RetrySegmentMessage(Segment Segment, Language? Language);
