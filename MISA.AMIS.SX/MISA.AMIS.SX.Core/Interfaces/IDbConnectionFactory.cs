using System.Data;

namespace MISA.AMIS.SX.Core.Interfaces
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
