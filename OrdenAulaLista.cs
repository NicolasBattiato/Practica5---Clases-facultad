/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 24/10/2025
 * Hora: 14:48
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of OrdenAulaLista.
	/// </summary>
	public class OrdenAulaLista : OrdenEnAula1
	{
		private Aula aula;
		
		public OrdenAulaLista(Aula aula)
		{
			this.aula = aula;
		}
		
		public void ejecutar()
		{
			aula.claseLista();
		}
	}
}
