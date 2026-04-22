using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaApisFactory
{
    public abstract class ApiFactory
    {
        public abstract IApi CrearApi();

        public void EjecutarConexion()
        {
            var api = CrearApi();
            api.Conectar();
        }
    }

    public class RestFactory : ApiFactory { public override IApi CrearApi() => new RestApi(); }
    public class SoapFactory : ApiFactory { public override IApi CrearApi() => new SoapApi(); }
    public class GraphQlFactory : ApiFactory { public override IApi CrearApi() => new GraphQlApi(); }
}
