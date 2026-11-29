using System;
using System.Collections.Generic;
using System.Text;


using System.Data;

namespace CineTec.Core.Interfaces
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}

