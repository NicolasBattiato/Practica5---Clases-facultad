/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 8/10/2025
 * Hora: 20:19
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of AlumnoAdapter.
	/// </summary>
	public class AlumnoAdapter : Student
	{
		private Alumno alumno;
		private int calificacion;
		
		public AlumnoAdapter(Alumno alumno)
		{
			this.alumno = alumno;
		}
		
		public string getName()
		{
			return alumno.getNombre();
		}
		
		public int yourAnswerIs(int question)
		{
			return alumno.responderPregunta(question);
		}
		
		public int getScore()
		{
			return calificacion;
		}
		
		public void setScore(int score)
	    {
	        this.calificacion = score;
	    }
	
	    public string showResult()
	    {
	        return string.Format("estudiante: Nombre={0}, Calificacion={1}", alumno.getNombre(), calificacion);
	    }
	
	    public bool equals(Student student)
	    {
	        return this.calificacion == alumno.getCalificacion();
	    }
	
	    public bool lessThan(Student student)
	    {
	        return this.calificacion < alumno.getCalificacion();
	    }
	
	    public bool greaterThan(Student student)
	    {
	        return this.calificacion > alumno.getCalificacion();
	    }
		
		
	}
}
