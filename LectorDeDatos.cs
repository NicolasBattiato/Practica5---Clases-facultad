/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 1/10/2025
 * Hora: 21:01
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of LectorDeDatos.
	/// </summary>
	public class LectorDeDatos
	{
		
		public int numeroPorTeclado()
		{
			Console.WriteLine("Ingrese un Numero: ");
			int numero_ingresado = int.Parse(Console.ReadLine());
			return numero_ingresado;
		}
		
		public string stringPorTeclado()
		{
			Console.WriteLine("Ingrese un texto: ");
			string texto = Console.ReadLine();
			return texto;
		}
		
	}
}
