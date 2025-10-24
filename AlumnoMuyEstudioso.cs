/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 8/10/2025
 * Hora: 19:52
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of AlumnoMuyEstudioso.
	/// </summary>
	public class AlumnoMuyEstudioso : Alumno
	{
		public AlumnoMuyEstudioso(string nombre, int dni, int legajo, int promedio, int calificacion): base(nombre, dni, legajo, promedio, calificacion)
		{
			
		}
		
		public override int responderPregunta(int pregunta)
    	{
        	// Asumiendo que la respuesta correcta es la pregunta misma módulo 3 + 1
       		// Esto es solo un ejemplo, debes adaptar la lógica según tus necesidades
        	return (pregunta % 3) + 1;
    	}
	}
}
