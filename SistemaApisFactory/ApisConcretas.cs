using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaApisFactory
{
    public class RestApi : IApi
    {
        public void Conectar() => Console.WriteLine("Conectando a la API mediante arquitectura REST (JSON)...");
    }

    public class SoapApi : IApi
    {
        public void Conectar() => Console.WriteLine("Conectando a la API mediante protocolo SOAP (XML)...");
    }

    public class GraphQlApi : IApi
    {
        public void Conectar() => Console.WriteLine("Conectando a la API mediante consultas GraphQL...");
    }
}