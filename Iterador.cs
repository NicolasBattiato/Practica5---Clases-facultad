/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 12/9/2025
 * Hora: 13:20
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of Iterable.
	/// </summary>
	public interface Iterador
	{
		void primero();
		void siguiente();
		bool fin();
		IComparable actual();
	}
}
