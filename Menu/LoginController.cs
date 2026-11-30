
using Godot;
using MySqlConnector;
using System;
using System.Threading.Tasks;

public partial class LoginController : Node
{

    private PanelContainer panelContainer;
    // ==================================================
    // 1. DATOS DEL JUGADOR
    // ==================================================

    public int JugadorId = 0;

    public string NombreJugador = "";

    public string ContrasenaJugador = "";

    public int PuntosJugador = 0;

    public int HordaJugador = 1;

    public string TiempoPartida = "00:00:00";

    public string FechaRegistro = "";


    // ==================================================
    // 2. CONFIGURACION MARIADB
    // ==================================================

    [Export] public string Host = "127.0.0.1";

    [Export] public uint Port = 3306;

    [Export] public string Database = "juego_db";

    [Export] public string User = "root";

    [Export] public string Password = "root";


    // ==================================================
    // 3. VALORES INICIALES DE CUENTAS NUEVAS
    // ==================================================

    private int PuntosIniciales = 0;

    private int HordaInicial = 1;

    private string TiempoInicial = "00:00:00";


    // ==================================================
    // 4. ESTADOS DEL SISTEMA
    // ==================================================

    public bool LoginExitoso = false;

    public bool EstaConectado = false;

    public bool CargandoLogin = false;

    public bool CuentaNueva = false;

    public string MensajeLogin = "";


    // ==================================================
    // 5. CONEXION MARIADB
    // ==================================================

    private string ObtenerConexion()
    {
        return
            $"Server={Host};" +
            $"Port={Port};" +
            $"Database={Database};" +
            $"User ID={User};" +
            $"Password={Password};" +
            "Connection Timeout=5;";
    }


    // ==================================================
    // 6. LOGIN / REGISTRO AUTOMATICO
    // ==================================================

    public async Task IniciarSesion(
        string nombre,
        string contrasena)
    {
        if (CargandoLogin)
            return;

        nombre = nombre.Trim();

        if (string.IsNullOrWhiteSpace(nombre) ||
            string.IsNullOrEmpty(contrasena))
        {
            MensajeLogin = "Completa todos los campos.";
            return;
        }

        if (nombre.Length > 50)
        {
            MensajeLogin =
                "El nombre no puede superar 50 caracteres.";
            return;
        }

        LoginExitoso = false;
        CuentaNueva = false;
        CargandoLogin = true;

        try
        {
            await using var connection =
                new MySqlConnection(ObtenerConexion());

            await connection.OpenAsync();

            EstaConectado = true;

            // ==========================================
            // BUSCAR USUARIO EXISTENTE
            // ==========================================

            string consulta = @"
                SELECT
                    id,
                    nombre,
                    contrasena,
                    puntos,
                    horda,
                    tiempo_partida,
                    fecha_registro
                FROM jugadores
                WHERE nombre = @nombre
                LIMIT 1;
            ";

            await using var command =
                new MySqlCommand(consulta, connection);

            command.Parameters.AddWithValue(
                "@nombre", nombre);

            bool usuarioExiste = false;

            await using (var reader =
                await command.ExecuteReaderAsync())
            {
                if (await reader.ReadAsync())
                {
                    usuarioExiste = true;

                    // ==========================================
                    // COMPROBAR CONTRASEÑA
                    // ==========================================

                    string contrasenaGuardada =
                        reader.GetString("contrasena");

                    if (contrasena != contrasenaGuardada)
                    {
                        MensajeLogin =
                            "Contraseña incorrecta.";

                        return;
                    }

                    // ==========================================
                    // GUARDAR DATOS DEL JUGADOR
                    // ==========================================

                    CargarDatosJugador(reader);
                }
            }

            // ==========================================
            // USUARIO EXISTENTE: LOGIN
            // ==========================================

            if (usuarioExiste)
            {
                // Guardar la contraseña introducida
                // para tenerla disponible durante la sesión.

                ContrasenaJugador = contrasena;

                LoginExitoso = true;

                MensajeLogin =
                    "Bienvenido nuevamente, " +
                    NombreJugador + ".";

                GD.Print("LOGIN CORRECTO");

                MostrarDatosJugador();

                return;
            }

            // ==========================================
            // USUARIO NUEVO: REGISTRO
            // ==========================================

            string registro = @"
                INSERT INTO jugadores
                (
                    nombre,
                    contrasena,
                    puntos,
                    horda,
                    tiempo_partida
                )
                VALUES
                (
                    @nombre,
                    @contrasena,
                    @puntos,
                    @horda,
                    @tiempo
                );
            ";

            await using var registerCommand =
                new MySqlCommand(registro, connection);

            registerCommand.Parameters.AddWithValue(
                "@nombre", nombre);

            registerCommand.Parameters.AddWithValue(
                "@contrasena", contrasena);

            registerCommand.Parameters.AddWithValue(
                "@puntos", PuntosIniciales);

            registerCommand.Parameters.AddWithValue(
                "@horda", HordaInicial);

            registerCommand.Parameters.AddWithValue(
                "@tiempo", TiempoInicial);

            await registerCommand.ExecuteNonQueryAsync();

            // ==========================================
            // CARGAR DATOS DE LA CUENTA NUEVA
            // ==========================================

            JugadorId =
                (int)registerCommand.LastInsertedId;

            NombreJugador = nombre;

            ContrasenaJugador = contrasena;

            PuntosJugador = PuntosIniciales;

            HordaJugador = HordaInicial;

            TiempoPartida = TiempoInicial;

            FechaRegistro = DateTime.Now.ToString(
                "yyyy-MM-dd HH:mm:ss");

            CuentaNueva = true;

            LoginExitoso = true;

            MensajeLogin =
                "Cuenta creada correctamente. ¡Bienvenido!";

            GD.Print("CUENTA CREADA");

            MostrarDatosJugador();
        }
        catch (MySqlException ex)
        {
            EstaConectado = false;

            if (ex.Number == 1062)
            {
                MensajeLogin =
                    "Ese nombre de usuario ya está registrado.";
            }
            else
            {
                MensajeLogin =
                    "Error de MariaDB: " + ex.Message;
            }

            GD.PrintErr(MensajeLogin);
        }
        catch (Exception ex)
        {
            EstaConectado = false;

            MensajeLogin = "Error: " + ex.Message;

            GD.PrintErr(MensajeLogin);
        }
        finally
        {
            CargandoLogin = false;
        }
    }


    // ==================================================
    // 7. CARGAR DATOS DESDE MARIADB
    // ==================================================

    private void CargarDatosJugador(
        MySqlDataReader reader)
    {
        JugadorId = reader.GetInt32("id");

        NombreJugador = reader.GetString("nombre");

        PuntosJugador = reader.IsDBNull(
            reader.GetOrdinal("puntos"))
            ? 0
            : reader.GetInt32("puntos");

        HordaJugador = reader.IsDBNull(
            reader.GetOrdinal("horda"))
            ? 1
            : reader.GetInt32("horda");

        TiempoPartida =
            reader.GetString("tiempo_partida");

        FechaRegistro =
            reader.GetDateTime("fecha_registro")
            .ToString("yyyy-MM-dd HH:mm:ss");
    }


    // ==================================================
    // 8. MOSTRAR DATOS DEL JUGADOR
    // ==================================================

    private void MostrarDatosJugador()
    {
        GD.Print("================================");
        GD.Print("DATOS DEL JUGADOR");
        GD.Print("================================");

        GD.Print("ID: " + JugadorId);
        GD.Print("Nombre: " + NombreJugador);
        GD.Print("Puntos: " + PuntosJugador);
        GD.Print("Horda: " + HordaJugador);
        GD.Print("Tiempo: " + TiempoPartida);
        GD.Print("Registro: " + FechaRegistro);

        // Nunca imprimir la contraseña.

        GD.Print("================================");
    }


    // ==================================================
    // 9. GUARDAR PROGRESO EN MARIADB
    // ==================================================

    public async Task GuardarProgreso()
    {
        if (!LoginExitoso || JugadorId <= 0)
        {
            GD.PrintErr(
                "No hay un jugador conectado.");

            return;
        }

        try
        {
            await using var connection =
                new MySqlConnection(ObtenerConexion());

            await connection.OpenAsync();

            string consulta = @"
                UPDATE jugadores
                SET
                    puntos = @puntos,
                    horda = @horda,
                    tiempo_partida = @tiempo
                WHERE id = @id
                  AND nombre = @nombre
                  AND contrasena = @contrasena;
            ";

            await using var command =
                new MySqlCommand(consulta, connection);

            command.Parameters.AddWithValue(
                "@puntos", PuntosJugador);

            command.Parameters.AddWithValue(
                "@horda", HordaJugador);

            command.Parameters.AddWithValue(
                "@tiempo", TiempoPartida);

            command.Parameters.AddWithValue(
                "@id", JugadorId);

            command.Parameters.AddWithValue(
                "@nombre", NombreJugador);

            command.Parameters.AddWithValue(
                "@contrasena", ContrasenaJugador);

            await command.ExecuteNonQueryAsync();

            GD.Print("PROGRESO GUARDADO.");
        }
        catch (Exception ex)
        {
            GD.PrintErr(
                "Error al guardar progreso: " + ex.Message);
        }
    }


    // ==================================================
    // 10. CERRAR SESION
    // ==================================================

    public void CerrarSesion()
    {
        LoginExitoso = false;

        CuentaNueva = false;

        JugadorId = 0;

        NombreJugador = "";

        ContrasenaJugador = "";

        PuntosJugador = 0;

        HordaJugador = 1;

        TiempoPartida = "00:00:00";

        FechaRegistro = "";

        MensajeLogin = "Sesion cerrada.";

        GD.Print(MensajeLogin);
    }
}
