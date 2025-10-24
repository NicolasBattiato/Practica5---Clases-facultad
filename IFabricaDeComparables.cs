/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 4/10/2025
 * Hora: 18:05
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of IFabricaDeComparables.
	/// </summary>
	public abstract class IFabricaDeComparables
	{
		public abstract IComparable crearAleatorio();
		public abstract IComparable crearPorTeclado();
	}
}
