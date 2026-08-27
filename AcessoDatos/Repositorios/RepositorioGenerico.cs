using AccesoDatos.Data;
using Microsoft.EntityFrameworkCore;

namespace AccesoDatos.Repositories
{
    public class RepositorioGenerico<T> where T : class
    {
        private readonly BibliotecaContext _contexto;
        private readonly DbSet<T> _tabla;

        public RepositorioGenerico(BibliotecaContext contexto)
        {
            _contexto = contexto;
            _tabla = contexto.Set<T>();
        }

        public void Agregar(T entidad)
        {
            _tabla.Add(entidad);
            _contexto.SaveChanges();
        }

        public List<T> ObtenerTodos()
        {
            return _tabla.ToList();
        }
        public List<T> ObtenerTodosCon(string propiedadRelacionada)
        {
            return _tabla.Include(propiedadRelacionada).ToList();
        }
        public T? ObtenerPorId(int id)
        {
            return _tabla.Find(id);
        }
    }
}