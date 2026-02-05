using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace appTestPOO
{
  internal class Direccion
  {
    //Atributos
    private string calle;
    private string ciudad;
    private string estado;
    private string codigoPostal;
    //Getters y Setters
    public string Calle
    {
      get { return calle; }
      set { calle = value; }
    }
    public string Ciudad
    {
      get { return ciudad; }
      set { ciudad = value; }
    }
    public string Estado
    {
      get { return estado; }
      set { estado = value; }
    }
    public string CodigoPostal
    {
      get { return codigoPostal; }
      set { codigoPostal = value; }
    }
    //Constructor
    public Direccion()
    {
      calle = "";
      ciudad = "";
      estado = "";
      codigoPostal = "";
    }
    public Direccion(string calle, string ciudad, string estado, string codigoPostal)
    {
      this.calle = calle;
      this.ciudad = ciudad;
      this.estado = estado;
      this.codigoPostal = codigoPostal;
    }
    public override string ToString()
    {
      return $"Calle: {calle}, Ciudad: {ciudad}, Estado: {estado}, Código Postal: {codigoPostal}";
    }
  }
}
