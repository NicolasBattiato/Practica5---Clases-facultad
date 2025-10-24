/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 14/9/2025
 * Hora: 00:13
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of IteradorDeConjunto.
	/// </summary>
	public class IteradorDeConjunto: Iterador
	{
		private int indice;
		private Conjunto c;
			
		public IteradorDeConjunto(Conjunto c)
		{
			this.c = c;
			this.primero();
		}
		
		public IComparable actual()
        {
            return c.getElementos()[indice];
        }

        public bool fin()
        {
            return this.indice >= c.cuantos();
        }

        public void primero()
        {
            this.indice = 0;
        }

        public void siguiente()
        {
            this.indice++;
        }
		
		
	}
}
