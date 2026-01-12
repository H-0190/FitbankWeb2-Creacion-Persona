using UiPath.CodedWorkflows;
using System.IO;
using System;
using System.Collections.Generic;

namespace FitbankWeb2CreacionPersona
{
    public class VariablesSetting : CodedWorkflow
    {
        static string GenerarTipoSegmento(string TipoPersona, string Institucion)
        {
            if (TipoPersona=="CIVIL")
            {
                return "PERSONA NATURAL";
            }
            else if (TipoPersona=="FFAA Y PNP" || TipoPersona=="CIVIL - FFAA")
            {
                switch(Institucion)
                {
                    case "EJP":
                        return "EJERCITO DEL PERU";
                        break;
                    case "MGP":
                        return "MARINA DE GUERRA DEL PERU";
                        break;
                    case "FAP":
                        return "FUERZA AEREA DEL PERU";
                        break;
                    case "PNP":
                        return "POLICIA NACIONAL DEL PERU";
                        break;
                    default:
                        return "BANCA FFAA-PNP NO DEFINIDO";
                        break;
                }
            }
            return "BANCA FFAA-PNP NO DEFINIDO";
        }
        
        static string IncrementarNombre(string input)
        {
            char[] lista = input.Substring(2).ToCharArray();
            
            for (int i = lista.Length-1; i >= 0; i--)
            {
                if (lista[i] == 'Z')
                {
                    lista[i] = 'A';
                }
                else
                {
                    lista[i]++;
                    return "QA" + new string(lista);
                }
            }
            
            return "QA" + "A" + new string(lista);
        }
        
        static string GenerarNombre(string ruta)
        {
            string UltimoNombre = null;
            
            using (StreamReader sr = new StreamReader(ruta))
            {
                while(!sr.EndOfStream)
                {
                    UltimoNombre = sr.ReadLine();
                }
            }
            
            string NombreGenerado = IncrementarNombre(UltimoNombre);
            
            using (StreamWriter sw = new StreamWriter(ruta,true))
            {
                sw.WriteLine(NombreGenerado);
            }      
            return NombreGenerado;
        }
        
        static string DNIaleatorio()
        {
            Random random = new Random();
            char[] DNIarray = new char[8];
            
            for (int i = 0; i < 8; i++)
            {
                DNIarray[i] = random.Next(0,10).ToString()[0];
            }
            
            return new string(DNIarray);
        }
        
        static string GenerarDNI(string ruta){
            string DNI;
            
            HashSet<string> DNIset = new HashSet<string>();
            
            string[] lineas = File.ReadAllLines(ruta);
            foreach(string linea in lineas)
            {
                DNIset.Add(linea.Trim());
            }
            
            do
            {
                DNI = DNIaleatorio();
            }
            while(DNIset.Contains(DNI));
            
            using(StreamWriter sw = new StreamWriter(ruta,true))
            {
                sw.WriteLine(DNI);
            }
            
            return DNI;
        }
        
        static string ValidarInstitucion(string TipoPersona, string Institucion)
        {
            if(TipoPersona == "FFAA Y PNP")
            {
                return Institucion;
            }
            else
            {
                return "---";
            }
        }
        
        [Workflow]
        public
            (
            string TipoPersona, string Institucion, string Grado, string DNI, string Papellido, string Sapellido,
            string Pnombre, string Fnacimiento, string DepartamentoNacimiento, string ProvinciaNacimiento,
            string DistritoNacimiento, string Sexo, string EstadoCivil, string DepartamentoLegal, 
            string ProvinciaLegal, string DistritoLegal, string TipoViaLegal, string NombreViaLegal,
            string TipoNumeralLegal, string NombreNumeralLegal, string TipoLocalidad, string NombreLocalidad,
            string Correo, string Telefono, string Celular, string GradoInstruccion, string Actividad,
            string Profesion, string CentroTrabajo, string SituacionLaboral, string ClaseCliente, string TipoBanca,
            string TipoSegmento, string Funcionario
            )
        Execute
            (
            string TipoPersona, string Institucion, string Grado, string DNI, string Papellido, string Sapellido,
            string Pnombre, string Fnacimiento, string DepartamentoNacimiento, string ProvinciaNacimiento,
            string DistritoNacimiento, string Sexo, string EstadoCivil, string DepartamentoLegal, 
            string ProvinciaLegal, string DistritoLegal, string TipoViaLegal, string NombreViaLegal,
            string TipoNumeralLegal, string NombreNumeralLegal, string TipoLocalidad, string NombreLocalidad,
            string Correo, string Telefono, string Celular, string GradoInstruccion, string Actividad,
            string Profesion, string CentroTrabajo, string SituacionLaboral, string ClaseCliente, string TipoBanca,
            string TipoSegmento, string Funcionario
            )
        {
            //Ruta de los Archivos
            string BasePath = Directory.GetCurrentDirectory();
            string ArchivoNombres = Path.Combine(BasePath,"DatosNombres.txt");
            string ArchivoDNI = Path.Combine(BasePath,"DatosDNI.txt");
            
            // Generacion de la variable TipoSegmento
            string PrevTipoSegmento = GenerarTipoSegmento(TipoPersona,Institucion);
            
            // Generacion del nombre general del caso
            string PrevNombre = GenerarNombre(ArchivoNombres);
            Console.WriteLine("nombre generado: " + PrevNombre);
            
            
            // Generando DNI aleatorio
            string PrevDNI = GenerarDNI(ArchivoDNI);
            Console.WriteLine("DNI generado: " + PrevDNI);
            
            // Validacion Institucion
            string PrevInstitucion = ValidarInstitucion(TipoPersona,Institucion);
            
            return 
                (
                TipoPersona: TipoPersona,
                Institucion: PrevInstitucion,
                Grado: "003",
                DNI: PrevDNI,
                Papellido: PrevNombre,
                Sapellido: PrevNombre,
                Pnombre: PrevNombre,
                Fnacimiento: Fnacimiento,
                DepartamentoNacimiento: "15",
                ProvinciaNacimiento: "01",
                DistritoNacimiento: "01",
                Sexo: Sexo,
                EstadoCivil: EstadoCivil,
                DepartamentoLegal: "15",
                ProvinciaLegal: "01",
                DistritoLegal: "01",
                TipoViaLegal: "CALLE",
                NombreViaLegal: "CANAVAL Y MOREYRA",
                TipoNumeralLegal: "NUMERO",
                NombreNumeralLegal: "454",
                TipoLocalidad: "URBANIZACION",
                NombreLocalidad: "SAN ISIDRO",
                Correo: "25QA@GMAIL.COM",
                Telefono: "3456789",
                Celular: "987654321",
                GradoInstruccion: "SUPERIOR COMPLETA",
                Actividad: "EMPLEADO",
                Profesion: "7",
                CentroTrabajo: "C6283763",
                SituacionLaboral: SituacionLaboral,
                ClaseCliente: "NORMAL",
                TipoBanca: "PERSONAL",
                TipoSegmento: PrevTipoSegmento,
                Funcionario: "MSERRANO"
                );
        }
    }
}