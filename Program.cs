using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ReviewSentiment
{
    class Review
    {
        public string Text { get; set; }
        public int PositiveCount { get; private set; }
        public int NegativeCount { get; private set; }
        public string Sentiment { get; private set; }

        private static Regex wordRegex = new Regex(@"\w+", RegexOptions.Compiled);

        public Review(string text, HashSet<string> positives, HashSet<string> negatives)
        {
            Text = text;
            Analyze(positives, negatives);
        }

        private void Analyze(HashSet<string> positives, HashSet<string> negatives)
        {
            PositiveCount = 0;
            NegativeCount = 0;

            foreach (Match match in wordRegex.Matches(Text.ToLower()))
            {
                string word = match.Value;
                if (positives.Contains(word)) PositiveCount++;
                if (negatives.Contains(word)) NegativeCount++;
            }

            if (PositiveCount > NegativeCount)
                Sentiment = "Positive";
            else if (NegativeCount > PositiveCount)
                Sentiment = "Negative";
            else
                Sentiment = "Neutral";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Define keyword lists
            var positives = new HashSet<string> { "good", "great", "excellent", "amazing", "love", "nice", "happy" };
            var negatives = new HashSet<string> { "bad", "terrible", "poor", "hate", "awful", "sad", "worse" };

            // Sample reviews
            List<string> reviewTexts = new List<string>
            {
                "This product is great! I love it.",
                "Terrible quality. Really bad experience.",
                "It was okay, nothing special.",
                "Amazing build, good value for money.",
                "Awful service, I hate this brand.",
            };

            List<Review> reviews = new List<Review>();
            int posTotal = 0, negTotal = 0, neuTotal = 0;

            Console.WriteLine("Per-Review Sentiment Analysis:\n");

            foreach (var text in reviewTexts)
            {
                var review = new Review(text, positives, negatives);
                reviews.Add(review);

                Console.WriteLine($"Review: \"{review.Text}\"");
                Console.WriteLine($" → Positive: {review.PositiveCount}, Negative: {review.NegativeCount}, Sentiment: {review.Sentiment}\n");

                if (review.Sentiment == "Positive") posTotal++;
                else if (review.Sentiment == "Negative") negTotal++;
                else neuTotal++;
            }

            Console.WriteLine("Overall Statistics:");
            int total = reviews.Count;
            Console.WriteLine($" Positive: {posTotal} ({(posTotal * 100.0 / total):F1}%)");
            Console.WriteLine($" Negative: {negTotal} ({(negTotal * 100.0 / total):F1}%)");
            Console.WriteLine($" Neutral:  {neuTotal} ({(neuTotal * 100.0 / total):F1}%)");
        }
    }
}
