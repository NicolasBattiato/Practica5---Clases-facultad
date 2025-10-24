/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 31/8/2025
 * Hora: 17:26
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;

namespace Practica_5
{
	/// <summary>
	/// Description of Alumno.
	/// </summary>
	public class Alumno : Persona, IComparable, IObservador, IAlumno
	{
		private int legajo;
		private int promedio;
		EstrategiaDeComparacion estrategia;
		private int calificacion;
		
		public Alumno(string nombre, int dni, int legajo, int promedio, int calificacion): base(nombre, dni)
		{
			this.legajo = legajo;
			this.promedio = promedio;
			this.estrategia = new EstrategiaPorPromedio();
			this.calificacion = calificacion;
		}
		
		public int getLegajo(){
			
			return legajo;
		}
		
		public void setLegajo(int legajo){
			
			this.legajo = legajo;
		}
		
		public int getPromedio(){
			
			return promedio;
		}
		
		public void setPromedio(int promedio){
			
			this.promedio = promedio;
		}
		
		public int getCalificacion(){
			
			return calificacion;
		}
		
		public void setCalificacion(int calificacion){
			
			this.calificacion =  calificacion;
		}
		
		public virtual int responderPregunta(int pregunta){
			
			Random random = new Random();
			
			return random.Next(1,4);
		}
		
		public string mostrarCalificacion(){
			
			return string.Format("[Alumno: Nombre={0}, Calificacion={1}]", this.getNombre(), this.getCalificacion());
		}
		
		public void setEstrategia(EstrategiaDeComparacion nuevaEstrategia){
			this.estrategia = nuevaEstrategia;
		}
		
		override public bool sosIgual(IComparable c){
			
			return this.estrategia.sosIgual(this,(Alumno)c);
			
		}
		
		override public bool sosMenor(IComparable c){
			
			return this.estrategia.sosMenor(this,(Alumno)c);
			
		}
		
		override public bool sosMayor(IComparable c){
			
			return this.estrategia.sosMayor(this,(Alumno)c);
			
		}
		
		// ---------------------------------------------------------------
		
		override public string ToString() { return base.ToString() + string.Format("[Alumno: Legajo={0}, Promedio={1}]", legajo, promedio); }
		
		public void prestarAtencion(){
			
			Console.WriteLine("Prestando atencion");
			
		}
		
		public void distraerse(){
			Random random = new Random();
			string[] posibilidades = {"Mirando el celular", "Dibujando en el margen de la carpeta" };
			string posibilidad = posibilidades[random.Next(posibilidades.Length)];
			Console.WriteLine(posibilidad);
			
		}
		
		public void actualizar(string mensaje){
			
			if(mensaje == "Habla"){
				
				prestarAtencion();
			
			}
			else if(mensaje == "Escribe"){
				
				distraerse();
				
			}
		}
		
	}
}
