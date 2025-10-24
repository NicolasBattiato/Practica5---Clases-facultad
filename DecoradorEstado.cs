/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 10/10/2025
 * Hora: 18:20
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of DecoradorEstado.
	/// </summary>
	public class DecoradorEstado : DecoradorAlumno
	{
		public DecoradorEstado(IAlumno adicional): base(adicional)
		{
		}
		
		public override string mostrarCalificacion()
		{
			string result = adicional.mostrarCalificacion();
			
			if (adicional.getCalificacion() >= 7)
				result += " (PROMOCION)";
			
			else if (adicional.getCalificacion() >= 4)
				result += " (APROBADO)";
			
			else
				result += " (DESAPROBADO)";
			
			return result;
				
			
		}
		
	}
}
