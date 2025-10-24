/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 10/10/2025
 * Hora: 18:02
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of DecoradorNotaLetras.
	/// </summary>
	public class DecoradorNotaLetras : DecoradorAlumno
	{
		public DecoradorNotaLetras(IAlumno adicional): base(adicional)
		{
			
		}
		
		private string numeroALetras(int numero)
		{
			switch(numero)
			{
				case 1: return "UNO";
				case 2: return "DOS";
				case 3: return "TRES";
				case 4: return "CUATRO";
				case 5: return "CINCO";
				case 6: return "SEIS";
				case 7: return "SIETE";
				case 8: return "OCHO";
				case 9: return "NUEVE";
				case 10: return "DIEZ";
				default : return "";
				
			}
		}
		
		public override string mostrarCalificacion(){
			
			return string.Format("{0}, {1}, ({2})", adicional.getNombre(), adicional.getLegajo(), numeroALetras(adicional.getCalificacion()));
		}
	}
}
