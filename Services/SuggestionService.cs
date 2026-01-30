using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Suggestion.Interfaces;
using Suggestion.Models;

    namespace Suggestion.Services
    {
        public class SuggestionService : IAmTheTest
        {
            private readonly IComparableTerm _filter;
            private readonly IDifferenceCalculator _calculator;

            // ✅ CONSTRUCTEUR SANS PARAMÈTRES
            public SuggestionService()
            {
                _filter = new ComparableTerm();
                _calculator = new DifferenceCalculator();
            }

            public IEnumerable<string> GetSuggestions(
                string term,
                IEnumerable<string> choices,
                int numberOfSuggestions)
            {
                var comparableTerms = _filter.Filter(term, choices);
                var results = new List<SuggestionResult>();

                foreach (var choice in comparableTerms)
                {
                    int score = _calculator.GetDifferenceScore(
                        term,
                        choice.Substring(0, term.Length));

                    results.Add(new SuggestionResult
                    {
                        Term = choice,
                        Score = score,
                        LengthDifference = Math.Abs(choice.Length - term.Length)
                    });
                }

                return results
                    .OrderBy(r => r.Score)
                    .ThenBy(r => r.LengthDifference)
                    .ThenBy(r => r.Term)
                    .Take(numberOfSuggestions)
                    .Select(r => r.Term);
            }
        }
    }


