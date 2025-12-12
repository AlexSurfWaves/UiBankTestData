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
    public class GetExpectedRate : CodedWorkflow
    {
        [Workflow]
        public (bool accepted, int rate) Execute(int amount, int term, int income, int age)
        {
           bool accepted;
           int rate = 11;
            
            if (age<18 || amount > 100000) 
               accepted = false;
            else
            {
                accepted = true;                

                switch (term)
                {
                    case 1:
                        if (amount > 1000) rate -= 1;
                        break;
                    case 3:
                        if (amount > 3000) rate -= 2;
                        break;
                    case 5:
                        if (amount > 5000) rate -= 3;
                        break;
                    case 10:
                        if (amount > 10000) rate -= 5;
                        break;
                    default:
                        rate = -1;
                        break;
                }
                
                if (income > 40000) rate -= 2;
                if (income > 100000) rate -= 3;
                if (age > 60) rate -= 1;
            }
            
            return (accepted, rate);
        }
    }
}