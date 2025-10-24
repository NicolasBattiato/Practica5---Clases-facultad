/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 10/10/2025
 * Hora: 17:15
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of IAlumno.
	/// </summary>
	public interface IAlumno : IComparable
	{
		string mostrarCalificacion();
		int getCalificacion();
		string getNombre();
		int getLegajo();
		int responderPregunta(int pregunta);
	}
}
