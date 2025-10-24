/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 5/10/2025
 * Hora: 13:13
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of IObservable.
	/// </summary>
	public interface IObservable
	{
		void agregarObservador(IObservador observador);
	    void eliminarObservador(IObservador observador);
	    void notificar(string mensaje);
		
	}
}
