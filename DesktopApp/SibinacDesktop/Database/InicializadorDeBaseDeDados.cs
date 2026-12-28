using System;
using Npgsql;

namespace SibinacDesktop.Database
{
    /// <summary>
    /// Verificador central do esquema PostgreSQL SIBINAC (schema sibinac).
    /// O esquema completo é criado executando Database/sibinac_db(actualizado).sql.
    /// </summary>
    public static class InicializadorDeBaseDeDados
    {
        public static void GarantirEsquema(NpgsqlConnection conn)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SET search_path TO sibinac, pg_catalog;";
                cmd.ExecuteNonQuery();
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT COUNT(*)
                    FROM information_schema.tables
                    WHERE table_schema = 'sibinac' AND table_name = 'tbl_boletim';";
                bool existe = Convert.ToInt64(cmd.ExecuteScalar() ?? 0) > 0;
                if (!existe)
                {
                    throw new InvalidOperationException(
                        "O schema PostgreSQL 'sibinac' não está inicializado. " +
                        "Execute o script Database\\sibinac_db(actualizado).sql no PostgreSQL antes de iniciar a aplicação.");
                }
            }
        }
    }
}
