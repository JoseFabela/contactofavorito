using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace appTestPOO
{
  internal class Persona
  {
    protected string nombre;
    protected DateTime fechaNacimiento;
    //Getters y Setters
    public string Nombre
    {
      get { return nombre; }
      set { nombre = value; }
    }
    public DateTime FechaNacimiento
    {
      get { return fechaNacimiento; }
      set { fechaNacimiento = value; }
    }
    public int Edad
    {
      get
      {
        DateTime hoy = DateTime.Today;
        int age = hoy.Year - fechaNacimiento.Year;
        if (fechaNacimiento > hoy.AddYears(-age)) age--;
        return age;
      }
    }
    //Constructor
    public Persona()
    {
      nombre = "";
      fechaNacimiento = DateTime.MinValue;
    }
    public Persona(string nombre, DateTime fechaNacimiento)
    {
      this.nombre = nombre;
      this.fechaNacimiento = fechaNacimiento;
    }
    public override string ToString()
    {
      return $"Nombre: {nombre}, Fecha de Nacimiento: {fechaNacimiento.ToShortDateString()}";
    }
  }
}
