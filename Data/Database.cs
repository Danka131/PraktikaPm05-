using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema.Data
{
    public static class Database
    {
        private const string DatabaseName = "Cinema.db";
        public static string DatabasePath => Path.Combine(Application.StartupPath, DatabaseName);
        public static string ConnectionString => $"Data Source={DatabasePath};Version=3;";
    }
}
