using Suggestion.Interfaces;
using Suggestion.Services;
using System;

namespace Suggestion
{

    public class Program
    {
        static void Main()
        {
            IAmTheTest service = new SuggestionService();

            Console.Write("Mot recherché (un seul mot) : ");
            string term = (Console.ReadLine() ?? string.Empty)
                            .Trim()
                            .ToLower();

            Console.WriteLine("Liste de mots (séparés par des virgules) : ");
            string input = Console.ReadLine() ?? string.Empty;

            var choices = input
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim().ToLower())
                .ToList();

            Console.Write("Nombre de suggestions : ");
            int n = int.TryParse(Console.ReadLine(), out var value) ? value : 0;

            var result = service.GetSuggestions(term, choices, n);

            Console.WriteLine();

            if (!result.Any())
            {
                Console.WriteLine("Aucune suggestion trouvée (mots trop courts ou non comparables).");
            }
            else
            {
                Console.WriteLine("Suggestions : " + string.Join(", ", result));
            }
        }
    }
    }