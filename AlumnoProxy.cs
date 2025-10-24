/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 19/10/2025
 * Hora: 10:57
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of AlumnoProxy.
	/// </summary>
	public class AlumnoProxy : IAlumno
	{
		
		private string nombre;
	    private int dni;
	    private int legajo;
	    private int promedio;
	    private int calificacion;
	    private bool esMuyEstudioso;
	    private IAlumno alumnoReal;
	
	    public AlumnoProxy(string nombre, int dni, int legajo, int promedio, int calificacion, bool esMuyEstudioso)
	    {
	        this.nombre = nombre;
	        this.dni = dni;
	        this.legajo = legajo;
	        this.promedio = promedio;
	        this.calificacion = calificacion;
	        this.esMuyEstudioso = esMuyEstudioso;
	    }
	    
	    public string getNombre()
	    {
	    	return nombre;
	    }
	    
	    public int getDni()
	    {
	    	return dni;
	    }
	    
	    public int getLegajo()
	    {
	    	return legajo;
	    }
	    
	    public int getPromedio()
	    {
	    	return promedio;
	    }
	    
	    public int getCalificacion()
	    {
	    	return calificacion;
	    }
	    
	    private void crearAlumnoReal()
	    {
	    	if(esMuyEstudioso)
	    	{
	    		alumnoReal = new Alumno(nombre, dni, legajo, promedio, calificacion);
	    	}
	    	else{
	    		alumnoReal = new Alumno(nombre, dni, legajo, promedio, calificacion);
	    	}
	    	
	    }
	    
	    public int responderPregunta(int pregunta)
	    {
	    	if (alumnoReal == null)
	    	{
	    		crearAlumnoReal();
	    	}
	    	
	    	return alumnoReal.responderPregunta(pregunta);
	    }
	}
}
