Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Data
Imports SistemaVentas.Entidades

Public Class VentaDAL

    Private connectionString As String = ConfigurationManager.ConnectionStrings("MiConexionBD").ConnectionString

    ' Método para insertar una venta en la BD
    ' Parámetros:
    ' venta IN: Objeto de tipo Venta
    ' ventaItems IN: Lista de objetos de tipo VentaItem
    Public Sub Insertar(venta As Venta, ventaItems As List(Of VentaItem))
        Using conexion As New SqlConnection(connectionString)
            conexion.Open()
            Dim transaccion As SqlTransaction = conexion.BeginTransaction()

            Try
                ' Inserto la venta
                Dim queryVenta As String = "INSERT INTO ventas (IDCliente, Fecha, Total) VALUES (@idCliente, @fecha, @total); SELECT SCOPE_IDENTITY();"
                Using comandoVenta As New SqlCommand(queryVenta, conexion, transaccion)
                    comandoVenta.Parameters.AddWithValue("@idCliente", venta.IDCliente)
                    comandoVenta.Parameters.AddWithValue("@fecha", venta.Fecha)
                    comandoVenta.Parameters.AddWithValue("@total", venta.Total)

                    Dim idVenta As Integer = Convert.ToInt32(comandoVenta.ExecuteScalar())

                    ' Inserto cada uno de los ítems
                    Dim queryItem As String = "INSERT INTO ventasitems (IDVenta, IDProducto, PrecioUnitario, Cantidad, PrecioTotal) VALUES (@idVenta, @idProducto, @precioUnitario, @cantidad, @precioTotal);"
                    Using comandoItem As New SqlCommand(queryItem, conexion, transaccion)
                        ' IDVenta es NOT NULL
                        comandoItem.Parameters.AddWithValue("@idVenta", idVenta)
                        comandoItem.Parameters.Add("@idProducto", SqlDbType.Int)
                        comandoItem.Parameters.Add("@precioUnitario", SqlDbType.Float)
                        comandoItem.Parameters.Add("@cantidad", SqlDbType.Float)
                        comandoItem.Parameters.Add("@precioTotal", SqlDbType.Float)

                        For Each item As VentaItem In ventaItems
                            comandoItem.Parameters("@idProducto").Value = item.IDProducto
                            comandoItem.Parameters("@precioUnitario").Value = item.PrecioUnitario
                            comandoItem.Parameters("@cantidad").Value = item.Cantidad
                            comandoItem.Parameters("@precioTotal").Value = item.PrecioTotal
                            comandoItem.ExecuteNonQuery()
                        Next
                    End Using
                End Using

                transaccion.Commit()

            Catch ex As Exception
                transaccion.Rollback()
                Throw New Exception("Error en la base de datos al insertar una venta.", ex)
            End Try
        End Using
    End Sub

    ' Método para modificar una venta en la BD
    ' Parámetros:
    ' venta IN: Objeto de tipo Venta
    ' ventaItems IN: Lista de objetos de tipo VentaItem
    Public Sub Modificar(venta As Venta, ventaItems As List(Of VentaItem))
        Using conexion As New SqlConnection(connectionString)
            conexion.Open()
            Dim transaccion As SqlTransaction = conexion.BeginTransaction()

            Try
                ' Modifico la venta
                Dim queryVenta As String = "UPDATE ventas SET IDCliente = @idCliente, Fecha = @fecha, Total = @total WHERE ID = @id;"
                Using comandoVenta As New SqlCommand(queryVenta, conexion, transaccion)
                    comandoVenta.Parameters.AddWithValue("@id", venta.ID)
                    comandoVenta.Parameters.AddWithValue("@idCliente", venta.IDCliente)
                    comandoVenta.Parameters.AddWithValue("@fecha", venta.Fecha)
                    comandoVenta.Parameters.AddWithValue("@total", venta.Total)
                    comandoVenta.ExecuteNonQuery()
                End Using

                ' Elimino los ítems anteriores
                Dim queryEliminarItems As String = "DELETE FROM ventasitems WHERE IDVenta = @idVenta;"
                Using comandoEliminar As New SqlCommand(queryEliminarItems, conexion, transaccion)
                    comandoEliminar.Parameters.AddWithValue("@idVenta", venta.ID)
                    comandoEliminar.ExecuteNonQuery()
                End Using

                ' Inserto los ítems actualizados
                Dim queryInsertarItems As String = "INSERT INTO ventasitems (IDVenta, IDProducto, PrecioUnitario, Cantidad, PrecioTotal) VALUES (@idVenta, @idProducto, @precioUnitario, @cantidad, @precioTotal);"
                Using comandoInsertar As New SqlCommand(queryInsertarItems, conexion, transaccion)
                    comandoInsertar.Parameters.AddWithValue("@idVenta", venta.ID)
                    comandoInsertar.Parameters.Add("@idProducto", SqlDbType.Int)
                    comandoInsertar.Parameters.Add("@precioUnitario", SqlDbType.Float)
                    comandoInsertar.Parameters.Add("@cantidad", SqlDbType.Float)
                    comandoInsertar.Parameters.Add("@precioTotal", SqlDbType.Float)

                    For Each item As VentaItem In ventaItems
                        comandoInsertar.Parameters("@idProducto").Value = item.IDProducto
                        comandoInsertar.Parameters("@precioUnitario").Value = item.PrecioUnitario
                        comandoInsertar.Parameters("@cantidad").Value = item.Cantidad
                        comandoInsertar.Parameters("@precioTotal").Value = item.PrecioTotal
                        comandoInsertar.ExecuteNonQuery()
                    Next
                End Using

                transaccion.Commit()

            Catch ex As Exception
                transaccion.Rollback()
                Throw New Exception("Error en la base de datos al modificar la venta.", ex)
            End Try
        End Using
    End Sub

    ' Método para eliminar una venta en la BD
    ' Parámetros:
    ' idVenta IN: Identificador unico de la venta
    Public Sub Eliminar(idVenta As Integer)
        Using conexion As New SqlConnection(connectionString)
            conexion.Open()
            Dim transaccion As SqlTransaction = conexion.BeginTransaction()

            Try
                ' Elimino los ítems
                Dim queryEliminarItems As String = "DELETE FROM ventasitems WHERE IDVenta = @idVenta;"
                Using comandoEliminarItems As New SqlCommand(queryEliminarItems, conexion, transaccion)
                    comandoEliminarItems.Parameters.AddWithValue("@idVenta", idVenta)
                    comandoEliminarItems.ExecuteNonQuery()
                End Using

                ' Elimino la venta
                Dim queryEliminarVenta As String = "DELETE FROM ventas WHERE ID = @id;"
                Using comandoEliminarVenta As New SqlCommand(queryEliminarVenta, conexion, transaccion)
                    comandoEliminarVenta.Parameters.AddWithValue("@id", idVenta)
                    comandoEliminarVenta.ExecuteNonQuery()
                End Using

                transaccion.Commit()
            Catch ex As Exception
                transaccion.Rollback()
                Throw New Exception("Error en la base de datos al eliminar la venta.", ex)
            End Try
        End Using
    End Sub

    ' Método para obtener todas las ventas (sin sus items)
    ' Parámetros:
    Public Function ObtenerTodasLasVentas() As DataTable
        Dim dt As New DataTable()
        Try
            Using conexion As New SqlConnection(connectionString)
                Dim query As String = "SELECT v.ID, v.IDCliente, c.Cliente, v.Fecha, v.Total FROM ventas AS v INNER JOIN clientes AS c ON v.IDCliente = c.ID ORDER BY v.Fecha DESC;"
                Using comando As New SqlCommand(query, conexion)
                    Using adaptador As New SqlDataAdapter(comando)
                        adaptador.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error en la base de datos al buscar ventas.", ex)
        End Try
        Return dt
    End Function

    ' Método para obtener los ítems de una venta por su ID
    ' Parámetros:
    ' idVenta IN: Identificador unico de la venta
    Public Function ObtenerItemsPorVentaID(idVenta As Integer) As List(Of VentaItem)
        Dim lista As New List(Of VentaItem)()
        Try
            Using conexion As New SqlConnection(connectionString)
                Dim query As String = "SELECT IDProducto, PrecioUnitario, Cantidad, PrecioTotal FROM ventasitems WHERE IDVenta = @idVenta;"
                Using comando As New SqlCommand(query, conexion)
                    comando.Parameters.AddWithValue("@idVenta", idVenta)
                    conexion.Open()
                    Using reader As SqlDataReader = comando.ExecuteReader()
                        While reader.Read()
                            Dim item As New VentaItem()
                            item.IDProducto = Convert.ToInt32(reader("IDProducto"))
                            item.PrecioUnitario = Convert.ToDouble(reader("PrecioUnitario"))
                            item.Cantidad = Convert.ToDouble(reader("Cantidad"))
                            item.PrecioTotal = Convert.ToDouble(reader("PrecioTotal"))
                            lista.Add(item)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error en la base de datos al buscar items.", ex)
        End Try
        Return lista
    End Function

    ' Método para obtener las ventas con los filtros
    ' Parámetros:
    ' fechaDesde IN: Fecha desde para filtrar
    ' fechaHasta IN: Fecha hasta para filtrar
    ' idCliente IN: Identificador único del cliente para filtrar
    ' idProducto IN: Identificar único del producto para filtrar
    Public Function BuscarVentas(ByVal fechaDesde As DateTime, ByVal fechaHasta As DateTime, ByVal idCliente As Integer, ByVal idProducto As Integer) As DataTable
        Dim dt As New DataTable()
        Try
            Using conexion As New SqlConnection(connectionString)
                Dim baseQuery As String = "SELECT v.ID, v.Fecha, c.Cliente, v.Total FROM ventas AS v INNER JOIN clientes AS c ON v.IDCliente = c.ID"
                Dim filtroProductoQuery As String = "SELECT IDVenta FROM ventasitems WHERE IDProducto = @idProducto"
                Dim whereClause As New List(Of String)()
                Dim comando As SqlCommand

                ' Filtro de fechas
                If fechaDesde <> DateTime.MinValue AndAlso fechaHasta <> DateTime.MinValue Then
                    whereClause.Add("v.Fecha BETWEEN @fechaDesde AND @fechaHasta")
                End If

                ' Filtro por cliente
                If idCliente > 0 Then
                    whereClause.Add("v.IDCliente = @idCliente")
                End If

                ' Filtro por producto (sin cambios)
                If idProducto > 0 Then
                    whereClause.Add("v.ID IN (" & filtroProductoQuery & ")")
                End If

                Dim finalQuery As String = baseQuery
                If whereClause.Count > 0 Then
                    finalQuery &= " WHERE " & String.Join(" AND ", whereClause)
                End If

                finalQuery &= " ORDER BY v.Fecha DESC"

                comando = New SqlCommand(finalQuery, conexion)

                If fechaDesde <> DateTime.MinValue AndAlso fechaHasta <> DateTime.MinValue Then
                    comando.Parameters.AddWithValue("@fechaDesde", fechaDesde.Date)
                    comando.Parameters.AddWithValue("@fechaHasta", fechaHasta.Date.AddDays(1).AddSeconds(-1))
                End If

                If idCliente > 0 Then
                    comando.Parameters.AddWithValue("@idCliente", idCliente)
                End If

                If idProducto > 0 Then
                    comando.Parameters.AddWithValue("@idProducto", idProducto)
                End If

                Using adaptador As New SqlDataAdapter(comando)
                    adaptador.Fill(dt)
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error en la base de datos al buscar ventas.", ex)
        End Try
        Return dt
    End Function

    ' Método para buscar venta por ID
    ' Parámetros:
    ' idVenta IN: Identificador unico de la venta
    Public Function BuscarPorId(idVenta As Integer) As DataTable
        Dim dt As New DataTable()
        Try
            Using conexion As New SqlConnection(connectionString)
                Dim query As String = "SELECT ID, IDCliente, Fecha, Total FROM ventas WHERE ID = @id"
                Using comando As New SqlCommand(query, conexion)
                    comando.Parameters.AddWithValue("@id", idVenta)
                    Using adaptador As New SqlDataAdapter(comando)
                        adaptador.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error en la base de datos al buscar venta.", ex)
        End Try
        Return dt
    End Function

    ' Método para obtener el reporte completo de la venta
    ' Parámetros:
    ' idVenta IN: Identificador unico de la venta
    Public Function ObtenerReporteCompleto(ByVal idVenta As Integer) As DataTable
        Dim dt As New DataTable()
        Try
            Using conexion As New SqlConnection(connectionString)
                Dim query As String = "SELECT v.ID, v.Fecha, c.Cliente, " &
                                  "p.Nombre AS Producto, vi.Cantidad, vi.PrecioUnitario, vi.PrecioTotal " &
                                  "FROM ventas AS v " &
                                  "INNER JOIN clientes AS c ON v.IDCliente = c.ID " &
                                  "INNER JOIN ventasitems AS vi ON v.ID = vi.IDVenta " &
                                  "INNER JOIN productos AS p ON vi.IDProducto = p.ID " &
                                  "WHERE v.ID = @idVenta " &
                                  "ORDER BY p.Nombre ASC"

                Using comando As New SqlCommand(query, conexion)
                    comando.Parameters.AddWithValue("@idVenta", idVenta)
                    Using adaptador As New SqlDataAdapter(comando)
                        adaptador.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error en la base de datos al obtener reporte de ventas.", ex)
        End Try
        Return dt
    End Function

End Class