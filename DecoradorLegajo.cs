/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 10/10/2025
 * Hora: 17:46
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of DecoradorLegajo.
	/// </summary>
	public class DecoradorLegajo : DecoradorAlumno
	{
		
		public DecoradorLegajo(IAlumno adicional): base(adicional)
		{
		}
		
		public override string mostrarCalificacion()
		{
			return string.Format("{0}, ({1}), {2}", adicional.getNombre(), adicional.getLegajo(), adicional.getCalificacion());
		}
	}
}
