/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 24/10/2025
 * Hora: 14:40
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of OrdenInicio.
	/// </summary>
	public class OrdenInicio : OrdenEnAula1
	{
		private Aula aula;
		
		public OrdenInicio(Aula aula)
		{
			this.aula = aula;
		}
		
		public void ejecutar()
		{
			aula.comenzar();
		}
	}
}
