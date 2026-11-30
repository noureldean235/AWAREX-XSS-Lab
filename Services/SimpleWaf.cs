
using System.Text.RegularExpressions;

namespace AWAREX_XSS_Lab.Services
{
    public class SimpleWaf
    {
        private static readonly string[] BlockedTags =
        {
            "script", "img", "svg", "iframe",
            "a", "input", "video", "object"
        };

        private static readonly string[] BlockedEvents =
        {
            "onerror", "onload", "onclick",
            "onmouseover", "onfocus"
        };

        public bool IsBlocked(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            foreach (string tag in BlockedTags)
            {
                string pattern = $@"<\s*{Regex.Escape(tag)}(?:\s|/|>)";

                if (Regex.IsMatch(input, pattern,
                    RegexOptions.IgnoreCase))
                    return true;
            }

            foreach (string evt in BlockedEvents)
            {
                string pattern = $@"\b{Regex.Escape(evt)}\b";

                if (Regex.IsMatch(input, pattern,
                    RegexOptions.IgnoreCase))
                    return true;
            }

            return false;
        }
    }
}
