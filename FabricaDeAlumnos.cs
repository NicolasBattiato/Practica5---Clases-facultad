/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 4/10/2025
 * Hora: 18:14
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of FabricaDeAlumnos.
	/// </summary>
	public class FabricaDeAlumnos : FabricaDeComparables
	{
		
		public override IComparable crearAleatorio(){
			
			return new Alumno(generador.StringAleatorio(10), generador.NumeroAleatorio(100000000), generador.NumeroAleatorio(999999), generador.NumeroAleatorio(10), generador.NumeroAleatorio(10));
			
		}
		
		public override IComparable crearPorTeclado(){
			
			return new Alumno(lector.stringPorTeclado(), lector.numeroPorTeclado(), lector.numeroPorTeclado(), lector.numeroPorTeclado(), lector.numeroPorTeclado());
		}
		
		public FabricaDeAlumnos()
		{
		}
	}
}
