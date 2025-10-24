/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 4/10/2025
 * Hora: 18:54
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of FabricaDeProfesor.
	/// </summary>
	public class FabricaDeProfesor: FabricaDeComparables
	{
		
		public override IComparable crearAleatorio(){
			
			return new Profesor(generador.StringAleatorio(10), generador.NumeroAleatorio(9999999), generador.NumeroAleatorio(50));
		}
		
		public override IComparable crearPorTeclado(){
			
			return new Profesor(lector.stringPorTeclado(), lector.numeroPorTeclado(), lector.numeroPorTeclado());
		}
		
		public FabricaDeProfesor()
		{
		}
	}
}
