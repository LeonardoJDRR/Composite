using System;
using System.Collections.Generic;

namespace Composite
{
   
    public class Parte : Componente
    {
        private decimal _precio;
        private string _tipo;

        public Parte(string nombre, string tipo, decimal precio) : base(nombre)
        {
            _tipo = tipo;
            _precio = precio;
        }

        public override decimal ObtenerPrecio => _precio;
        public override string ObtenerTipo => _tipo;

        public override void AgregarParte(Componente c)
        {
            
        }

        public override IList<Componente> ObtenerPartes()
        {
            return null;
        }
    }
}
