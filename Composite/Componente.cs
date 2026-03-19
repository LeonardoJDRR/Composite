using System;
using System.Collections.Generic;

namespace Composite
{
    public abstract class Componente
    {
        string _nombre;

        public Componente(string nombre)
        {
            _nombre = nombre;
        }

        public string Nombre
        {
            get { return _nombre; }
        }

        public abstract void AgregarParte(Componente c);
        public abstract IList<Componente> ObtenerPartes();
        public abstract decimal ObtenerPrecio { get; }
        public abstract string ObtenerTipo { get; }
    }
}
