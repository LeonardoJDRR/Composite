using System;
using System.Collections.Generic;

namespace Composite
{
   
    public class PC : Componente
    {
        private List<Componente> _partes;

        public PC(string nombre) : base(nombre)
        {
            _partes = new List<Componente>();
        }

        public override void AgregarParte(Componente c)
        {
            _partes.Add(c);
        }

        public override IList<Componente> ObtenerPartes()
        {
            return _partes.ToArray();
        }

        public override decimal ObtenerPrecio
        {
            get
            {
                decimal total = 0;
                foreach (var parte in _partes)
                    total += parte.ObtenerPrecio;
                return total;
            }
        }

        public override string ObtenerTipo => "Ensamble / PC";
    }
}
