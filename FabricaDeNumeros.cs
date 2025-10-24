/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 4/10/2025
 * Hora: 18:08
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of FabricaDeNumeros.
	/// </summary>
	public class FabricaDeNumeros: FabricaDeComparables
	{
		
		public override IComparable crearAleatorio(){
			
			return new Numero(generador.NumeroAleatorio(100));
		}
		
		public override IComparable crearPorTeclado(){
			
			return new Numero(lector.numeroPorTeclado());
		}
		
		public FabricaDeNumeros()
		{
		}
	}
}
