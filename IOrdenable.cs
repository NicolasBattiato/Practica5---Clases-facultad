/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 19/10/2025
 * Hora: 10:49
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of IOrdenable.
	/// </summary>
	public interface IOrdenable
	{
		void setOrdenInicio(OrdenEnAula1 orden);
		void setOrdenLlegaAlumno(OrdenEnAula2 orden);
		void setOrdenAulaLlena(OrdenEnAula1 orden);
	}
}
