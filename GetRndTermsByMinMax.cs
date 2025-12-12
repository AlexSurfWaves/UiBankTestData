using System;
using System.Collections.Generic;
using System.Data;
using UiPath.Activities.System.Jobs.Coded;
using UiPath.CodedWorkflows;
using UiPath.Core;
using UiPath.Core.Activities.Storage;
using UiPath.Orchestrator.Client.Models;
using UiPath.Testing;
using UiPath.Testing.Activities.Api.Models;
using UiPath.Testing.Activities.Models;
using UiPath.Testing.Activities.TestData;
using UiPath.Testing.Activities.TestDataQueues.Enums;
using UiPath.Testing.Enums;

namespace UiBankTestData
{
    public class GetRndTermsByMinMax : CodedWorkflow
    {
        [Workflow]
        public int Execute(int minTerm, int maxTerm)
        {
            // Array of loan terms in years
            int[] loanTerms = new int[] { 1, 3, 5, 10 };

            // Find indices of terms that are within the specified range
            var validIndices = new List<int>();
            for (int i = 0; i < loanTerms.Length; i++)
            {
                if (loanTerms[i] >= minTerm && loanTerms[i] <= maxTerm)
                {
                    validIndices.Add(i);
                }
            }

            // If valid terms are found, pick a random index from the list of valid indices
            if (validIndices.Count > 0)
            {
                Random random = new Random();
                int randomIndexInList = random.Next(validIndices.Count);
                return loanTerms[validIndices[randomIndexInList]];
            }
            else
            {
                // Handle the case where no valid term is found
                throw new Exception("No loan term found within the specified range.");
            }
        }
    }
}