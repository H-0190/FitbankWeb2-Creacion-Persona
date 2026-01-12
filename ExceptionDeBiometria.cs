using FitbankWeb2CreacionPersona.ObjectRepository;
using System;
using System.Collections.Generic;
using System.Data;
using UiPath.CodedWorkflows;
using UiPath.Core;
using UiPath.Core.Activities.Storage;
using UiPath.Excel;
using UiPath.Excel.Activities;
using UiPath.Excel.Activities.API;
using UiPath.Excel.Activities.API.Models;
using UiPath.Mail.Activities.Api;
using UiPath.Orchestrator.Client.Models;
using UiPath.Testing;
using UiPath.Testing.Activities.Api.Models;
using UiPath.Testing.Activities.Models;
using UiPath.Testing.Activities.TestData;
using UiPath.Testing.Activities.TestDataQueues.Enums;
using UiPath.Testing.Enums;
using UiPath.UIAutomationNext.API.Contracts;
using UiPath.UIAutomationNext.API.Models;
using UiPath.UIAutomationNext.Enums;
using UiPath.Database.Activities;

namespace FitbankWeb2CreacionPersona
{
    public class Workflow : CodedWorkflow
    {
        [Workflow]
        public void Execute(string DatabaseServer, string DNI, string DatabasePassword, string DatabaseUserID)
        {
            string QueryInsert = $"insert into FITBANK.BCMOVIMIENTOSRENIECHUELLA (ENTITYDOCUMENTNUMBER, USERDOCUMENTNUMBER, CLIENTDOCUMENTNUMBER, SERVICE, CODE, MESSAGE, NUMEROMENSAJE, CSUBSISTEMA, CTRANSACCION, USER, FOPERATION) values ('20509507199', '{DNI}', '{DNI}', '02', '70007', 'HIT', '2019Nov22162539000526774PCTELL', '01', '9871', 'MCALDERONV', current timestamp)";
            string QueryValidate = $"SELECT * FROM FITBANK.BCMOVIMIENTOSRENIECHUELLA WHERE USERDOCUMENTNUMBER = '{DNI}'";
                
            workflows.ExecuteQuery(DatabaseServer, DatabaseUserID, DatabasePassword,QueryInsert, QueryValidate);
        }
    }
}