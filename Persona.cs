/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 31/8/2025
 * Hora: 17:01
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of Persona.
	/// </summary>
	public class Persona : IComparable
	{
		private string nombre;
		private int dni;
		
		public Persona(string n, int d)
		{
			this.nombre = n;
			this.dni = d;
		}
		
		public string getNombre(){
			
			return nombre;
		}
		
		public void setNombre(string nombre){
			
			this.nombre = nombre;
		}
		
		public int getDni(){
			
			return dni;
		}
		
		public void setDni(int dni){
			
			this.dni = dni;
			
		}
		
		public virtual bool sosIgual(IComparable n){
			
			if(nombre == ((Persona)n).getNombre()){
				return true;
			}
			return false;
			
		}
		
		public virtual bool sosMenor(IComparable n){
			return true;
		}
		
		public virtual bool sosMayor(IComparable n){
			
			return true;
			
		}
		
		
		
	}
}
