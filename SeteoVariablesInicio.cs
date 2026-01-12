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
using UiPath.Testing.Activities.TestData;
using UiPath.Testing.Activities.TestDataQueues.Enums;
using UiPath.Testing.Enums;
using UiPath.UIAutomationNext.API.Contracts;
using UiPath.UIAutomationNext.API.Models;
using UiPath.UIAutomationNext.Enums;
using System.Text.Json;

namespace FitbankWeb2CreacionPersona
{
    public class SeteoVariables : CodedWorkflow
    {
        [Workflow]
        public (string RutaExcel,string CarpetaRaiz, string DatabaseServer, string DatabaseUserID, string Transaccion) Execute()
        {   
            string ArchivoJason = System.IO.File.ReadAllText("VariablesInicio.json");
            var Variables = JsonSerializer.Deserialize<Dictionary<string,object>>(ArchivoJason);
            
            string DatabaseServer = Variables["DatabaseServer"].ToString();
            string DatabaseUserID = Variables["DatabaseUserID"].ToString();
            string Transaccion = Variables["Transaccion"].ToString();
            string RutaExcel = Variables["RutaExcel"].ToString();
            string CarpetaRaiz = Variables["CarpetaRaiz"].ToString();
            
            
            return (RutaExcel:RutaExcel, CarpetaRaiz:CarpetaRaiz, DatabaseServer:DatabaseServer, DatabaseUserID:DatabaseUserID, Transaccion:Transaccion);
            
        }
    }
}