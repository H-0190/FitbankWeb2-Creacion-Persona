using System;
using System.Collections.Generic;
using System.Data;
using FitbankWeb2CreacionPersona.ObjectRepository;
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

namespace FitbankWeb2CreacionPersona
{
    public class ExecuteQuery : CodedWorkflow
    {
        [Workflow]
        public DataTable Execute(string DatabaseServer, string DatabaseUserID, string DatabasePassword, string QueryInsert, string QueryValidate )
        {
            string Conection = $"Provider=IBMDASQL.DataSource.1;Data Source={DatabaseServer};Persist Security Info=True;Password={DatabasePassword};User ID={DatabaseUserID}";

            DataTable TableValidate = new DataTable();
            
            try
            {
                TableValidate = workflows.DataBaseRunQuery(Conection, QueryInsert, QueryValidate);
                Console.WriteLine("Conexion con la base de datos y ejecucion del query exitosa");

                if (TableValidate.Rows.Count == 0)
                {
                    throw new UiPath.Core.BusinessRuleException();
                }
                Console.WriteLine("Validacion de la query exitosa");
            }
            catch (System.Data.OleDb.OleDbException e)
            {
                Console.WriteLine($"No se puedo establecer conexion con la base de datos o query invalido: {e.Message}");
                System.Windows.MessageBox.Show($"{QueryInsert}", "Error en la ejecucion del query para Biometria, ejecutar manualmente");
            }
            catch (UiPath.Core.BusinessRuleException)
            {
                Console.WriteLine("La validacion del query retorno una tabla vacia");
                System.Windows.MessageBox.Show($"{QueryInsert}", "Error en la ejecucion del query para Biometria, ejecutar manualmente");
            }
            
            return TableValidate;
        }
    }
}