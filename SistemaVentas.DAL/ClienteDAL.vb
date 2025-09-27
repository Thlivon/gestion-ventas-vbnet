Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Data
Imports SistemaVentas.Entidades

Public Class ClienteDAL

    Private connectionString As String = ConfigurationManager.ConnectionStrings("MiConexionBD").ConnectionString

    ' Método para insertar un nuevo cliente en la BD
    ' Parámetros:
    ' cliente IN: Objeto de tipo Cliente
    Public Sub Insertar(cliente As Cliente)
        Try
            Using conexion As New SqlConnection(connectionString)
                Dim query As String = "INSERT INTO clientes (Cliente, Telefono, Correo) VALUES (@cliente, @telefono, @correo)"
                Using comando As New SqlCommand(query, conexion)
                    comando.Parameters.AddWithValue("@cliente", cliente.Cliente)
                    comando.Parameters.AddWithValue("@telefono", If(String.IsNullOrWhiteSpace(cliente.Telefono), DBNull.Value, cliente.Telefono))
                    comando.Parameters.AddWithValue("@correo", If(String.IsNullOrWhiteSpace(cliente.Correo), DBNull.Value, cliente.Correo))
                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As SqlException
            Throw New Exception("Error en la base de datos al insertar el cliente.", ex)
        End Try
    End Sub

    ' Método para modificar un cliente en la BD
    ' Parámetros:
    ' cliente IN: Objeto de tipo Cliente
    Public Sub Modificar(cliente As Cliente)
        Try
            Using conexion As New SqlConnection(connectionString)
                Dim query As String = "UPDATE clientes SET Cliente = @cliente, Telefono = @telefono, Correo = @correo WHERE ID = @id"
                Using comando As New SqlCommand(query, conexion)
                    comando.Parameters.AddWithValue("@id", cliente.ID)
                    comando.Parameters.AddWithValue("@cliente", cliente.Cliente)
                    comando.Parameters.AddWithValue("@telefono", cliente.Telefono)
                    comando.Parameters.AddWithValue("@correo", cliente.Correo)
                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As SqlException
            Throw New Exception("Error en la base de datos al modificar el cliente.", ex)
        End Try
    End Sub

    ' Método para eliminar un cliente en la BD
    ' Parámetros:
    ' id IN: identificador único del cliente a eliminar
    Public Sub Eliminar(id As Integer)
        Try
            Using conexion As New SqlConnection(connectionString)
                Dim query As String = "DELETE FROM clientes WHERE ID = @id"
                Using comando As New SqlCommand(query, conexion)
                    comando.Parameters.AddWithValue("@id", id)
                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As SqlException
            Throw New Exception("Error en la base de datos al eliminar el cliente.", ex)
        End Try
    End Sub

    ' Método para traer cliente por ID
    ' Parámetros:
    ' id IN: identificador único del cliente a buscar
    ' clienteEncontrado OUT: Cliente buscado
    Public Function BuscarPorId(id As Integer) As Cliente
        Dim clienteEncontrado As Cliente = Nothing
        Try
            Using conexion As New SqlConnection(connectionString)
                Dim query As String = "SELECT ID, Cliente, Telefono, Correo FROM clientes WHERE ID = @id"
                Using comando As New SqlCommand(query, conexion)
                    comando.Parameters.AddWithValue("@id", id)
                    conexion.Open()
                    Using lector As SqlDataReader = comando.ExecuteReader()
                        If lector.Read() Then
                            clienteEncontrado = New Cliente()
                            clienteEncontrado.ID = lector.GetInt32(0)
                            clienteEncontrado.Cliente = lector.GetString(1)
                            ' Verifico si los campos son nulos antes de asignar
                            If Not lector.IsDBNull(2) Then
                                clienteEncontrado.Telefono = lector.GetString(2)
                            End If
                            If Not lector.IsDBNull(3) Then
                                clienteEncontrado.Correo = lector.GetString(3)
                            End If
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error en la base de datos al buscar cliente por ID.", ex)
        End Try
        Return clienteEncontrado
    End Function

    ' Método para traer clientes por nombre
    ' Parámetros:
    ' nombre IN: cadena de texto para buscar en el campo 'Cliente'
    ' dt OUT: DataTable con los resultados de la búsqueda
    Public Function BuscarPorNombre(nombre As String) As DataTable
        Dim dt As New DataTable()
        Try
            Using conexion As New SqlConnection(connectionString)
                Dim query As String = "SELECT ID, Cliente, Telefono, Correo FROM clientes WHERE Cliente like @nombre"
                Using comando As New SqlCommand(query, conexion)
                    ' Uso % para una busqueda parcial
                    comando.Parameters.AddWithValue("@nombre", "%" & nombre & "%")
                    Using adaptador As New SqlDataAdapter(comando)
                        adaptador.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As SqlException
            Throw New Exception("Error en la base de datos al buscar clientes.", ex)
        Catch ex As Exception
            Throw New Exception("Ocurrió un error inesperado al buscar clientes.", ex)
        End Try
        Return dt
    End Function

End Class
