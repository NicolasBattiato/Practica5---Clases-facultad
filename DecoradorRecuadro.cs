/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 10/10/2025
 * Hora: 18:40
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of DecoradorRecuadro.
	/// </summary>
	public class DecoradorRecuadro : DecoradorAlumno
	{
		public DecoradorRecuadro(IAlumno adicional): base(adicional)
		{
			
		}
		
		public override string mostrarCalificacion(){
			
			string result = adicional.mostrarCalificacion();
			string lineaAsteriscos = new string('*', result.Length + 2);
			return string.Format("{0}\n* {1} *\n{0}", lineaAsteriscos, result);
		}
	}
}
