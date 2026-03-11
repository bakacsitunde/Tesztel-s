using System;

namespace TextUtilities
{
    public class TextHelper
    {

        public int GetLength(string text)
        {
            return text.Length;
        }

        public string ToUpperCase(string text)
        {
            return text.ToUpper();
        }

        public string ToLowerCase(string text)
        {
            return text.ToLower();
        }

        public bool IsEmpty(string text)
        {
            return string.IsNullOrEmpty(text);
        }

        public bool ContainsWord(string text, string word)
        {
            return text.Contains(word);
        }

        public string AddExclamation(string text)
        {
            return text + "!";
        }

        public string RemoveSpaces(string text)
        {
            return text.Replace(" ", "");
        }

        public int CountWords(string text)
        {
            return text.Split(' ').Length;
        }

        public string FirstCharacter(string text)
        {
            return text.Substring(0, 1);
        }

        public string LastCharacter(string text)
        {
            return text.Substring(text.Length - 1);
        }

    }
}