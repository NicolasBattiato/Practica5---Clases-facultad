/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 19/10/2025
 * Hora: 10:31
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of Aula.
	/// </summary>
	public class Aula
	{
		private Teacher teacher;
		
		public Aula(Teacher t)
		{
			this.teacher = t;
		}
		
		public void comenzar()
		{
			Console.WriteLine("Iniciando Instanciacion de Teacher");
			
			Teacher teacher = new Teacher();
			
		}
		
		public void nuevoAlumno(Alumno alumno)
		{
			teacher.goToClass(((Student)alumno));
		}
		
		public void claseLista()
		{
			teacher.teachingAClass();
		}
	}
}
