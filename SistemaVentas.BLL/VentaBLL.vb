Imports SistemaVentas.DAL
Imports SistemaVentas.Entidades
Imports System.Data

Public Class VentaBLL

    Private dal As New VentaDAL()
    Private productoBLL As New ProductoBLL()

    ' Lógica para dar de alta una venta
    Public Sub Insertar(venta As Venta, ventaItems As List(Of VentaItem))
        ValidarVenta(venta, ventaItems)
        dal.Insertar(venta, ventaItems)
    End Sub

    ' Lógica para modificar una venta
    Public Sub Modificar(venta As Venta, ventaItems As List(Of VentaItem))
        ValidarVenta(venta, ventaItems)
        dal.Modificar(venta, ventaItems)
    End Sub

    ' Lógica para eliminar una venta
    Public Sub Eliminar(idVenta As Integer)
        dal.Eliminar(idVenta)
    End Sub

    ' Método para validar la venta
    Private Sub ValidarVenta(venta As Venta, ventaItems As List(Of VentaItem))
        ' Valido que la lista de ítems no esté vacía
        If ventaItems Is Nothing OrElse ventaItems.Count = 0 Then
            Throw New ArgumentException("La venta debe contener al menos un ítem.")
        End If

        ' Validp cada ítem
        Dim totalGeneral As Double = 0.0
        For Each item As VentaItem In ventaItems
            ' Valido que el producto exista
            Dim producto As Producto = productoBLL.BuscarPorId(item.IDProducto)
            If producto Is Nothing Then
                Throw New ArgumentException($"El producto con ID {item.IDProducto} no existe.")
            End If

            ' Valido cantidad y precio unitario
            If item.Cantidad <= 0 Then
                Throw New ArgumentException($"La cantidad debe ser mayor a cero para el producto '{producto.Nombre}'.")
            End If

            If item.PrecioUnitario <= 0 Then
                Throw New ArgumentException($"El precio unitario debe ser mayor a cero para el producto '{producto.Nombre}'.")
            End If

            ' Calculo el precio total del ítem
            item.PrecioTotal = item.Cantidad * item.PrecioUnitario

            ' Sumo al total general de la venta
            totalGeneral += item.PrecioTotal
        Next

        ' Asigno el total general calculado a la venta
        venta.Total = totalGeneral
    End Sub

    ' Método para obtener todas las ventas
    Public Function ObtenerTodasLasVentas() As DataTable
        Return dal.ObtenerTodasLasVentas()
    End Function

    ' Método para obtener los ítems de una venta
    Public Function ObtenerItemsPorVentaID(idVenta As Integer) As List(Of VentaItem)
        Return dal.ObtenerItemsPorVentaID(idVenta)
    End Function

    ' Método para obtener las ventas con los filtros
    Public Function BuscarVentas(ByVal fechaDesde As DateTime, ByVal fechaHasta As DateTime, ByVal idCliente As Integer, ByVal idProducto As Integer) As DataTable
        Try
            Return dal.BuscarVentas(fechaDesde, fechaHasta, idCliente, idProducto)
        Catch ex As Exception
            Throw New Exception("Error al buscar las ventas. Detalles: " & ex.Message, ex)
        End Try
    End Function

    ' Método para obtener vente por ID
    Public Function BuscarPorId(idVenta As Integer) As DataTable
        Try
            Return dal.BuscarPorId(idVenta)
        Catch ex As Exception
            Throw New Exception("Error en la capa de negocio al buscar la venta por ID.", ex)
        End Try
    End Function

    ' Método para obtener los datos para el reporte de venta.
    Public Function ObtenerReporteCompleto(ByVal idVenta As Integer) As DataTable
        Try
            Return dal.ObtenerReporteCompleto(idVenta)
        Catch ex As Exception
            Throw New Exception("Error en la capa de negocio al generar el reporte de venta.", ex)
        End Try
    End Function

End Class