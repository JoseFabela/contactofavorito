using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace appTestPOO
{
  internal class Agenda
  {
    //Atributos
    private List<Contacto> contactos;
    //Getters y Setters
    public List<Contacto> Contactos
    {
      get { return contactos; }
      set { contactos = value; }
    }
    //Constructor
    public Agenda()
    {
      contactos = new List<Contacto>();
    }
    //Metodos
    public void AgregarContacto(Contacto contacto)
    {
      contactos.Add(contacto);
    }
    public void EliminarContacto(Contacto contacto)
    {
      contactos.Remove(contacto);
    }
    public Contacto BuscarContacto(string nombre)
    {
      return contactos.FirstOrDefault(c => c.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
    }
    public override string ToString()
    {
      StringBuilder sb = new StringBuilder();
      sb.AppendLine("Contactos en la Agenda:");
      foreach (var contacto in contactos)
      {
        sb.AppendLine(contacto.ToString());
      }
      return sb.ToString();
    }
  }
}
