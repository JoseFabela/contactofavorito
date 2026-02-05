using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace appTestPOO
{
  internal class Contacto
  {
    //Atributos
    private string nombre;
    private string telefono;
    private string email;
    private DateTime fechaNacimiento;
    private Direccion direccion;
    //Getters y Setters
    public string Nombre
    {
      get { return nombre; }
      set { nombre = value; }
    }
    public string Telefono
    {
      get { return telefono; }
      set { telefono = value; }
    }
    public string Email
    {
      get { return email; }
      set { email = value; }
    }
    public DateTime FechaNacimiento
    {
      get { return fechaNacimiento; }
      set { fechaNacimiento = value; }
    }
    public Direccion Direccion
    {
      get { return direccion; }
      set { direccion = value; }
    }
    // Return the age of the contact
    public int Age
    {
      get
      {
        DateTime today = DateTime.Today;
        int age = today.Year - fechaNacimiento.Year;
        if (fechaNacimiento > today.AddYears(-age)) age--;
        return age;
      }
    }
    //Constructor
    public Contacto()
    {
      nombre = "";
      telefono = "";
      email = "";
      fechaNacimiento = DateTime.MinValue;
      direccion = new Direccion();  
    }
    public Contacto(string nombre, string telefono, string email, DateTime fechaNacimiento, Direccion direccion)
    {
      this.nombre = nombre;
      this.telefono = telefono;
      this.email = email;
      this.fechaNacimiento = fechaNacimiento;
      this.direccion = direccion;
    }
    //Metodos
    public override string ToString()
    {
      return $"Nombre: {nombre}, Teléfono: {telefono}, Email: {email}, Dirección: {direccion.ToString()}";
    }
  }
}
