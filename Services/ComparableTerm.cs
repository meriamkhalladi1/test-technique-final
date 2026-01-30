using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Suggestion.Interfaces;


namespace Suggestion.Services

    {
        public class ComparableTerm : IComparableTerm
        {
            public IEnumerable<string> Filter(string term, IEnumerable<string> choices)
            {
                foreach (var choice in choices)
                {
                    if (choice.Length >= term.Length)
                        yield return choice;
                }
            }
        }
    }


