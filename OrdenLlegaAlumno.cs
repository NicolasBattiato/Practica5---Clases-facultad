/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 24/10/2025
 * Hora: 14:55
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of OrdenLlegaAlumno.
	/// </summary>
	public class OrdenLlegaAlumno : OrdenEnAula2
	{
		private Aula aula;
		private Alumno alumno;
		
		public OrdenLlegaAlumno(Aula aula, Alumno alumno)
		{
			this.aula = aula;
			this.alumno = alumno;
		}
		
		public void ejecutar(IComparable comparable)
	    {
	        aula.nuevoAlumno(alumno);
	    }
		
		
	}
}
