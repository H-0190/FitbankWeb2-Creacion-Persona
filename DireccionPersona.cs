using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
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
    public class DicreccionPersona : CodedWorkflow
    {
        [Workflow]
        public void Execute(string DatabaseServer, string DatabaseUserID, string DatabasePassword, string Cpersona)
        {
            string QueryUserDireccion = $"SELECT * FROM FITBANK.TPERSONADIRECCIONES WHERE CPERSONA = '{Cpersona}' AND FHASTA = '2999-12-31 00:00:00'";
            DataTable tDireccionPersonas = workflows.ExecuteQuery(DatabaseServer, DatabaseUserID, DatabasePassword, "", QueryUserDireccion);

            string direccionPrincipalValue = "0";
            int numeroDireccionNew = tDireccionPersonas.Rows.Cast<DataRow>()
                .Where(row => row["NUMERODIRECCION"] != DBNull.Value)
                .Max(row => row.Field<int>("NUMERODIRECCION")) + 1;

            string insertQuery = $@"
                INSERT INTO FITBANK.TPERSONADIRECCIONES (""CPERSONA"", ""NUMERODIRECCION"", ""FHASTA"", ""VERSIONCONTROL"", ""CTIPODIRECCION"", ""FDESDE"", ""CPAIS"", ""CPROVINCIA"", ""CCIUDAD"", ""DIRECCIONPRINCIPAL"", ""CALLE"", ""NUMERO"", ""INMUEBLE"", ""DEPARTAMENTO"", ""URBANIZACION"", ""CODIGOBARRAS"", ""CREPARTO"", ""DIRECCION"", ""FINGRESO"", ""CODIGOZIP5"", ""CODIGOZIP4"", ""CTIPOSITIO"", ""CBARRIO"", ""CERTIFICADA"", ""NOMBREPROPIETARIO"", ""FINGRESORESIDENCIA"", ""FSALIDARESIDENCIA"", ""OBSERVACIONES"", ""CUSUARIO_INGRESO"", ""CUSUARIO_MODIFICACION"", ""CTIPOVIA"", ""CTIPONUMERAL"", ""LATITUDGPS"", ""LONGITUDGPS"", ""CIMAGEN_GPS"", ""CPARROQUIA"", ""CCANTON"", ""TRANSVERSAL"", ""SECTOR"", ""FMODIFICACION"", ""ENVIOCORRESPONDENCIA"", ""CTIPOUBICACION"") 
                SELECT ""CPERSONA"", {numeroDireccionNew}, ""FHASTA"", ""VERSIONCONTROL"", 'ML', ""FDESDE"", ""CPAIS"", ""CPROVINCIA"", ""CCIUDAD"", '{direccionPrincipalValue}', ""CALLE"", ""NUMERO"", ""INMUEBLE"", ""DEPARTAMENTO"", ""URBANIZACION"", ""CODIGOBARRAS"", ""CREPARTO"", ""DIRECCION"", ""FINGRESO"", ""CODIGOZIP5"", ""CODIGOZIP4"", ""CTIPOSITIO"", ""CBARRIO"", ""CERTIFICADA"", ""NOMBREPROPIETARIO"", ""FINGRESORESIDENCIA"", ""FSALIDARESIDENCIA"", ""OBSERVACIONES"", ""CUSUARIO_INGRESO"", ""CUSUARIO_MODIFICACION"", ""CTIPOVIA"", ""CTIPONUMERAL"", ""LATITUDGPS"", ""LONGITUDGPS"", ""CIMAGEN_GPS"", ""CPARROQUIA"", ""CCANTON"", ""TRANSVERSAL"", ""SECTOR"", ""FMODIFICACION"", ""ENVIOCORRESPONDENCIA"", ""CTIPOUBICACION"" 
                FROM FITBANK.TPERSONADIRECCIONES 
                WHERE CPERSONA = '{Cpersona}' AND FHASTA = '2999-12-31 00:00:00' AND DIRECCIONPRINCIPAL = '1'";

            workflows.ExecuteQuery(DatabaseServer, DatabaseUserID, DatabasePassword, insertQuery, QueryUserDireccion);
        }
    }
}