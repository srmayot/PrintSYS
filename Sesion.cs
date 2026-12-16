namespace PrintSYS
{
    public static class Sesion
    {
        // Datos del usuario que inició la aplicación.
        // Es static: existe una sola vez y cualquier form la lee como Sesion.EsAdmin, etc.
        public static int IdUsuario {  get; set; }
        public static string Nombre {  get; set; }
        public static bool EsAdmin {  get; set; }
    }
}