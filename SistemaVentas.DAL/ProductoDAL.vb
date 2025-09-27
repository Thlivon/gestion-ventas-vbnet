Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Data
Imports SistemaVentas.Entidades

Public Class ProductoDAL

    Private connectionString As String = ConfigurationManager.ConnectionStrings("MiConexionBD").ConnectionString

    ' Método para insertar un nuevo producto en la BD
    ' Parámetros:
    ' producto IN: Objeto de tipo Producto
    Public Sub Insertar(producto As Producto)
        Try
            Using conexion As New SqlConnection(connectionString)
                Dim query As String = "INSERT INTO productos (Nombre, Precio, Categoria) VALUES (@nombre, @precio, @categoria)"
                Using comando As New SqlCommand(query, conexion)
                    comando.Parameters.AddWithValue("@nombre", producto.Nombre)
                    comando.Parameters.AddWithValue("@precio", producto.Precio)
                    comando.Parameters.AddWithValue("@categoria", If(String.IsNullOrWhiteSpace(producto.Categoria), DBNull.Value, producto.Categoria))
                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As SqlException
            Throw New Exception("Error en la base de datos al insertar el producto.", ex)
        End Try
    End Sub

    ' Método para modificar un producto en la BD
    ' Parámetros:
    ' producto IN: Objeto de tipo Producto
    Public Sub Modificar(producto As Producto)
        Try
            Using conexion As New SqlConnection(connectionString)
                Dim query As String = "UPDATE productos SET Nombre = @nombre, Precio = @precio, Categoria = @categoria WHERE ID = @id"
                Using comando As New SqlCommand(query, conexion)
                    comando.Parameters.AddWithValue("@id", producto.ID)
                    comando.Parameters.AddWithValue("@nombre", producto.Nombre)
                    comando.Parameters.AddWithValue("@precio", producto.Precio)
                    comando.Parameters.AddWithValue("@categoria", If(String.IsNullOrWhiteSpace(producto.Categoria), DBNull.Value, producto.Categoria))
                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As SqlException
            Throw New Exception("Error en la base de datos al modificar el producto.", ex)
        End Try
    End Sub

    ' Método para eliminar un producto en la BD
    ' Parámetros:
    ' id IN: identificador único del producto a eliminar
    Public Sub Eliminar(id As Integer)
        Try
            Using conexion As New SqlConnection(connectionString)
                Dim query As String = "DELETE FROM productos WHERE ID = @id"
                Using comando As New SqlCommand(query, conexion)
                    comando.Parameters.AddWithValue("@id", id)
                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As SqlException
            Throw New Exception("Error en la base de datos al eliminar el producto.", ex)
        End Try
    End Sub

    ' Método para traer producto por ID
    ' Parámetros:
    ' id IN: identificador único del producto a buscar
    ' productoEncontrado OUT: Producto buscado
    Public Function BuscarPorId(id As Integer) As Producto
        Dim productoEncontrado As Producto = Nothing
        Try
            Using conexion As New SqlConnection(connectionString)
                Dim query As String = "SELECT ID, Nombre, Precio, Categoria FROM productos WHERE ID = @id"
                Using comando As New SqlCommand(query, conexion)
                    comando.Parameters.AddWithValue("@id", id)
                    conexion.Open()
                    Using lector As SqlDataReader = comando.ExecuteReader()
                        If lector.Read() Then
                            productoEncontrado = New Producto()
                            productoEncontrado.ID = lector.GetInt32(0)
                            productoEncontrado.Nombre = lector.GetString(1)
                            If Not lector.IsDBNull(2) Then
                                productoEncontrado.Precio = lector.GetDouble(2)
                            End If
                            If Not lector.IsDBNull(3) Then
                                    productoEncontrado.Categoria = lector.GetString(3)
                                End If
                            End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error en la base de datos al buscar producto por ID.", ex)
        End Try
        Return productoEncontrado
    End Function

    ' Método para traer productos por nombre
    ' Parámetros:
    ' nombre IN: cadena de texto para buscar en el campo 'Nombre'
    ' categoria IN: cadena de texto para buscar en el campo 'Categoria'
    ' dt OUT: DataTable con los resultados de la búsqueda
    Public Function BuscarPorNombre(nombre As String, categoria As String) As DataTable
        Dim dt As New DataTable()
        Try
            Dim query As String = "SELECT ID, Nombre, Precio, Categoria FROM productos WHERE 1=1"

            Using conexion As New SqlConnection(connectionString)
                Using comando As New SqlCommand()
                    comando.Connection = conexion

                    If Not String.IsNullOrEmpty(nombre) Then
                        query &= " AND Nombre LIKE @nombre"
                        comando.Parameters.Add("@nombre", SqlDbType.NVarChar, 255).Value = "%" & nombre & "%"
                    End If

                    If Not String.IsNullOrEmpty(categoria) Then
                        query &= " AND Categoria = @categoria"
                        comando.Parameters.Add("@categoria", SqlDbType.NVarChar, 255).Value = categoria
                    End If

                    comando.CommandText = query
                    conexion.Open()

                    Using adaptador As New SqlDataAdapter(comando)
                        adaptador.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As SqlException
            Throw New Exception("Error en la base de datos al buscar productos.", ex)
        Catch ex As Exception
            Throw New Exception("Ocurrió un error inesperado al buscar productos.", ex)
        End Try
        Return dt
    End Function

End Class