using Microsoft.Data.SqlClient;
using System.Data;


namespace CapturadoraWpf.Services
{
    public class DatabaseImageService
    {
        private readonly string _connectionString;

        public string Error { get; private set; } = string.Empty;
        public bool EstadoAlmacenamiento { get; private set; }

        public DatabaseImageService(DatabaseConfig config)
        {
            _connectionString =
                $"Data Source={config.Server};" +
                $"Initial Catalog={config.Database};" +
                $"User ID={config.User};" +
                $"Password={config.Password};" +
                $"TrustServerCertificate=True;";
        }

        public void AddImagen(
            byte[] imageBytes,
            long historia,
            long historiaTmp,
            long amsion,
            long pcte)
        {
            EstadoAlmacenamiento = false;
            Error = string.Empty;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("sp_InsertarImagen", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@idHistoria", SqlDbType.BigInt).Value = historia;
            command.Parameters.Add("@idHistoriatmp", SqlDbType.BigInt).Value = historiaTmp;
            command.Parameters.Add("@idAmsion", SqlDbType.BigInt).Value = amsion;
            command.Parameters.Add("@idPcte", SqlDbType.BigInt).Value = pcte;
            command.Parameters.Add("@img", SqlDbType.Image).Value = imageBytes;

            try
            {
                connection.Open();
                command.ExecuteNonQuery();
                EstadoAlmacenamiento = true;
            }
            catch (Exception ex)
            {
                Error = $"Error al almacenar imagen: {ex.Message}";
                EstadoAlmacenamiento = false;
            }
        }
    }
}
