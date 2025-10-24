/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 10/10/2025
 * Hora: 17:17
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_5
{
	/// <summary>
	/// Description of DecoradorAlumno.
	/// </summary>
	public abstract class DecoradorAlumno : IAlumno
	{
		protected IAlumno adicional;
		
		public DecoradorAlumno(IAlumno adicional)
		{
			this.adicional = adicional;
		}
		
		public virtual string getNombre()
		{
			return adicional.getNombre();
		}
		
		public virtual int getLegajo()
		{
			return adicional.getLegajo();
		}
		
		public virtual int getCalificacion()
		{
			return adicional.getCalificacion();
		}
		
		public virtual string mostrarCalificacion()
		{
			return adicional.mostrarCalificacion();
		}
		
		public virtual bool sosIgual(IComparable c)
		{
			return adicional.sosIgual(c);
		}
		
		public virtual bool sosMenor(IComparable c)
		{
			return adicional.sosMenor(c);
		}
		
		public virtual bool sosMayor(IComparable c)
		{
			return adicional.sosMayor(c);
		}
	}
}
