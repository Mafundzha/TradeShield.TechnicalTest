
namespace TS.TechnicalTest;

public class LongestSentanceAnswer
{
    public static int Solution(string s)
    {

        // check if the string is null or empty
        if (string.IsNullOrEmpty(s))
        {
            return 0;
        }

        var dividers = new[] { '.', '!', '?' };

        // lets split the string into sentences using the dividers
        var sentences = s.Split(dividers, StringSplitOptions.None);


        int MWordCounter = 0;


        foreach(var sentence in sentences)
        {
            // split the sentence into words using space as a divider
            var words = sentence
                  .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                  .Where(word => word.Any(char.IsLetter));

            int wordCount = words.Count();
            //get the higherst word count
            MWordCounter = Math.Max(MWordCounter, wordCount);
        }

        throw new NotImplementedException("Not completed yet");
    }
}
