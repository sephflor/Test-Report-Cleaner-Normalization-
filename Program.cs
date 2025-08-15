using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab_21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = @"   this   is   a messy   TEXT!  
                it has   extra   spaces, MiXed CASE, and non-ASCII: café, naïve, résumé.
                also, some non-printable: \u0001\u0002
                the quick brown fox jumps over the lazy dog. the quick brown fox!";

            var cleaner = new TextCleaner();
            string cleaned = cleaner.Clean(input);

            Console.WriteLine("Cleaned Text:\n" + cleaned);
            Console.WriteLine($"\nWord Count: {cleaner.CountWords(cleaned)}");
            Console.WriteLine($"Sentence Count: {cleaner.CountSentences(cleaned)}");
            Console.WriteLine("Top 5 Words (ignoring stopwords):");
            foreach (var word in cleaner.TopWords(cleaned, 5))
                Console.WriteLine(word);

            Console.ReadLine();
        }
    }

    public class TextCleaner
    {
        private static readonly HashSet<string> StopWords = new HashSet<string>
        {
            "the", "is", "a", "an", "and", "or", "of", "to", "in", "it", "has", "over", "some"
        };

        public string Clean(string input)
        {
            string trimmed = input.Trim();
            string condensed = CondenseSpaces(trimmed);
            string printable = RemoveNonPrintable(condensed);
            string titled = ToTitleCase(printable);
            return titled;
        }

        public string CondenseSpaces(string input)
        {
            return Regex.Replace(input, @"[ \t]+", " ");
        }

        public string RemoveNonPrintable(string input)
        {
            return new string(input.Where(c => c >= 32 && c <= 126 || c == '\n' || c == '\r' || c == '’' || c == 'é' || c == 'à' || c == 'ï' || c == 'ü').ToArray());
        }

        public string ToTitleCase(string input)
        {
            var sentences = Regex.Split(input, @"([.!?]\s*)");
            var sb = new StringBuilder();
            foreach (var part in sentences)
            {
                if (string.IsNullOrWhiteSpace(part)) continue;
                string trimmed = part.TrimStart();
                if (trimmed.Length == 0)
                {
                    sb.Append(part);
                    continue;
                }
                sb.Append(char.ToUpper(trimmed[0]));
                if (trimmed.Length > 1)
                    sb.Append(trimmed.Substring(1).ToLower());
                if (part.EndsWith(" ") || part.EndsWith("\n"))
                    sb.Append(" ");
            }
            return sb.ToString().Trim();
        }

        public int CountWords(string input)
        {
            return Regex.Matches(input, @"\b\w+\b").Count;
        }

        public int CountSentences(string input)
        {
            return Regex.Matches(input, @"[.!?]").Count;
        }

        public IEnumerable<string> TopWords(string input, int topN)
        {
            var words = Regex.Matches(input.ToLower(), @"\b\w+\b")
                .Cast<Match>()
                .Select(m => m.Value)
                .Where(w => !StopWords.Contains(w));
            return words.GroupBy(w => w)
                        .OrderByDescending(g => g.Count())
                        .ThenBy(g => g.Key)
                        .Take(topN)
                        .Select(g => $"{g.Key} ({g.Count()})");
        }
    }
}