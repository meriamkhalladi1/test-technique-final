using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Suggestion.Models
{
    public class SuggestionResult
    {
        public string Term { get; set; }
        public int Score { get; set; }
        public int LengthDifference { get; set; }
    }
}
