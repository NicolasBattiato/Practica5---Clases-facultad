/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 4/10/2025
 * Hora: 18:38
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;

namespace Practica_5
{
	/// <summary>
	/// Description of Profesor.
	/// </summary>
	public class Profesor : Persona, IObservable, IComparable<Profesor>
	{
		private List<IObservador> observadores = new List<IObservador>();
		private int antiguedad;
		
		public Profesor(string nombre, int dni, int antiguedad): base(nombre, dni)
		{
			this.antiguedad = antiguedad;
		}
		
		public void agregarObservador(IObservador observador){
			
			observadores.Add(observador);
		}
		
		public void eliminarObservador(IObservador observador){
			
			observadores.Remove(observador);
		}
		
		public void notificar(string mensaje){
			
			foreach(IObservador observador in observadores){
				observador.actualizar(mensaje);
			}
			
		}
		
		public void hablarAlaClase(){
			
			Console.WriteLine("Hablando de algun Tema");
			notificar("Habla");
			
		}
		
		public void escribirEnElPizarron(){
			
			Console.WriteLine("Escribiendo en el pizarron");
			notificar("Escribe");
		}
		
		public int CompareTo(Profesor profe){
			
			if(profe == null) return 1;
			return this.antiguedad.CompareTo(profe.antiguedad);
	
		}
		
	
	}
}
