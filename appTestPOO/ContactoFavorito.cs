using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace appTestPOO
{
  internal class ContactoFavorito : Contacto
  {
    //Atributos

    private Direccion direccion;
    //Getters y Setters
    public Direccion Direccion
    {
      get { return direccion; }
      set { direccion = value; }
    }
    //Constructor
    public ContactoFavorito() : base()
    {
      direccion = new Direccion();
    }
    public ContactoFavorito(string nombre, string telefono, string email, DateTime fechaNacimiento, Direccion direccion) : base(nombre, telefono, email, fechaNacimiento)
    {
      this.direccion = direccion;
    }
    //Metodos
    public override string ToString()
    {
      return $"{base.ToString()} Dirección: {direccion.ToString()}";
    }
  }
}
