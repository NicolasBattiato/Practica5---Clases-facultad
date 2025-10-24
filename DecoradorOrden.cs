/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 10/10/2025
 * Hora: 18:47
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of DecoradorOrden.
	/// </summary>
	public class DecoradorOrden : DecoradorAlumno
	{
		private int orden;
		
		public DecoradorOrden(IAlumno adicional, int orden) : base(adicional)
		{
			this.orden = orden;
		}
		
		public override string mostrarCalificacion()
		{
			return string.Format("{0}) {1}", orden, adicional.mostrarCalificacion());
			
		}
	}
}
