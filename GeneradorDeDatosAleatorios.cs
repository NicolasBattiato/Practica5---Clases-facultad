/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 1/10/2025
 * Hora: 20:57
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{

	public class GeneradorDeDatosAleatorios
	{
	    private Random random;
	
	    public GeneradorDeDatosAleatorios()
	    {
	        random = new Random();
	    }
	
	    public int NumeroAleatorio(int max)
	    {
	        return random.Next(max + 1);
	    }
	
	    public string StringAleatorio(int cant)
	    {
	        const string caracteres = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
	        char[] stringAleatorio = new char[cant];
	
	        for (int i = 0; i < cant; i++)
	        {
	            stringAleatorio[i] = caracteres[random.Next(caracteres.Length)];
	        }
	
	        return new string(stringAleatorio);
	    }
	}
}
