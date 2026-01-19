using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MISA.AMIS.SX.Core.Interfaces
{
    /// <summary>
    /// N?i dung hàm
    /// </summary>
    /// Ch?c n?ng
    /// Created by : PTThe (10/01/2026)
    public interface IRepository<T> where T : class
    {
        /// <summary>
        /// N?i dung hàm
        /// </summary>
        /// Ch?c n?ng
        /// Created by : PTThe (10/01/2026)
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// N?i dung hàm
        /// </summary>
        /// Ch?c n?ng
        /// Created by : PTThe (10/01/2026)
        Task<T?> GetByIdAsync(Guid id);

        /// <summary>
        /// N?i dung hàm
        /// </summary>
        /// Ch?c n?ng
        /// Created by : PTThe (10/01/2026)
        Task<T> AddAsync(T entity);

        /// <summary>
        /// N?i dung hàm
        /// </summary>
        /// Ch?c n?ng
        /// Created by : PTThe (10/01/2026)
        Task<T> UpdateAsync(T entity);

        /// <summary>
        /// N?i dung hàm
        /// </summary>
        /// Ch?c n?ng
        /// Created by : PTThe (10/01/2026)
        Task DeleteAsync(Guid id);
    }
}