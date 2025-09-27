Imports SistemaVentas.BLL
Imports SistemaVentas.Entidades
Imports System.Data

Public Class FrmVentas

    ' Creo las instancias BLL
    Private clienteBLL As New ClienteBLL()
    Private productoBLL As New ProductoBLL()
    Private ventaBLL As New VentaBLL()
    Private listaItemsVenta As New List(Of VentaItem)()

    ' Variable que almacena la venta seleccionada
    Private idVentaSeleccionada As Integer

    Private Sub FrmVentas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarClientes()
        CargarProductos()
    End Sub

    Private Sub CargarClientes()
        Try
            ' Obtengo todos los clientes
            Dim dtClientes As DataTable = clienteBLL.BuscarPorNombre("")
            cmbClientes.DataSource = dtClientes
            cmbClientes.DisplayMember = "Cliente"
            cmbClientes.ValueMember = "ID"
        Catch ex As Exception
            MessageBox.Show("Error al cargar el combo de clientes: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CargarProductos()
        Try
            ' Obtengo todos los productos
            Dim dtProductos As DataTable = productoBLL.BuscarPorNombre("", "")
            cmbProductos.DataSource = dtProductos
            cmbProductos.DisplayMember = "Nombre"
            cmbProductos.ValueMember = "ID"
        Catch ex As Exception
            MessageBox.Show("Error al cargar el combo de productos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnAgregarItem_Click(sender As Object, e As EventArgs) Handles btnAgregarItem.Click
        Try
            ' Valido que se seleccione un producto
            If cmbProductos.SelectedValue Is Nothing Then
                MessageBox.Show("Debe seleccionar un producto.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Valido que la cantidad sea un número
            If String.IsNullOrWhiteSpace(txtCantidad.Text) OrElse Not IsNumeric(txtCantidad.Text) Then
                MessageBox.Show("La cantidad debe ser un número válido.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim idProducto As Integer = CInt(cmbProductos.SelectedValue)
            Dim precioUnitario As Double = CDbl(txtPrecioUnitario.Text)
            Dim cantidad As Double = CDbl(txtCantidad.Text)

            ' Valido que el producto no se repita en la lista
            If listaItemsVenta.Any(Function(item) item.IDProducto = idProducto) Then
                MessageBox.Show("El producto ya ha sido agregado a la venta. Si desea modificarlo, elimínelo y agréguelo de nuevo.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim nuevoItem As New VentaItem()
            nuevoItem.IDProducto = idProducto
            nuevoItem.PrecioUnitario = precioUnitario
            nuevoItem.Cantidad = cantidad

            ' Agrego el item a la lista y actualizo los totales
            listaItemsVenta.Add(nuevoItem)
            ActualizarGrillaYTotales()

            ' Limpio los campos de entrada de ítems
            cmbProductos.SelectedIndex = -1
            txtPrecioUnitario.Clear()
            txtCantidad.Clear()
        Catch ex As Exception
            MessageBox.Show("Error al agregar el ítem: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminarItem_Click(sender As Object, e As EventArgs) Handles btnEliminarItem.Click
        ' Verifico si hay alguna fila seleccionada en el DataGridView
        If dgvVentaItems.SelectedRows.Count > 0 Then
            Try
                ' Obtiengo la fila seleccionada
                Dim filaSeleccionada As DataGridViewRow = dgvVentaItems.SelectedRows(0)

                ' Obtiengo el ID del producto de la fila seleccionada
                Dim idProducto As Integer = CInt(filaSeleccionada.Cells("IDProducto").Value)

                ' Busco y elimino el ítem
                Dim itemAEliminar As VentaItem = listaItemsVenta.Find(Function(item) item.IDProducto = idProducto)
                If itemAEliminar IsNot Nothing Then
                    listaItemsVenta.Remove(itemAEliminar)
                End If

                ' Actualizo la grilla y los totales
                ActualizarGrillaYTotales()

            Catch ex As Exception
                MessageBox.Show("Error al eliminar el ítem: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("Seleccione un ítem para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub ActualizarGrillaYTotales()
        ' Creo una DataTable temporal para mostrar en el DataGridView
        Dim dtItems As New DataTable()
        dtItems.Columns.Add("IDProducto", GetType(Integer))
        dtItems.Columns.Add("Producto", GetType(String))
        dtItems.Columns.Add("PrecioUnitario", GetType(Double))
        dtItems.Columns.Add("Cantidad", GetType(Double))
        dtItems.Columns.Add("PrecioTotal", GetType(Double))

        Dim totalGeneral As Double = 0.0

        For Each item As VentaItem In listaItemsVenta
            ' Obtengo el nombre del producto para la grilla
            Dim producto As Producto = productoBLL.BuscarPorId(item.IDProducto)

            ' Calculo el total del ítem para mostrarlo
            item.PrecioTotal = item.Cantidad * item.PrecioUnitario
            totalGeneral += item.PrecioTotal

            dtItems.Rows.Add(item.IDProducto, producto.Nombre, item.PrecioUnitario, item.Cantidad, item.PrecioTotal)
        Next

        dgvVentaItems.DataSource = dtItems
        dgvVentaItems.Columns("IDProducto").Visible = False
        txtTotalGeneral.Text = totalGeneral.ToString("C")
    End Sub

    ' Evento de selección de producto para llenar el precio unitario
    Private Sub cmbProductos_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProductos.SelectedIndexChanged
        If cmbProductos.SelectedValue IsNot Nothing AndAlso IsNumeric(cmbProductos.SelectedValue) Then
            Dim idProducto As Integer = CInt(cmbProductos.SelectedValue)
            Try
                Dim producto As Producto = productoBLL.BuscarPorId(idProducto)
                If producto IsNot Nothing Then
                    txtPrecioUnitario.Text = producto.Precio.ToString()
                End If
            Catch ex As Exception
                MessageBox.Show("Error al obtener el precio del producto: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnGuardarVenta_Click(sender As Object, e As EventArgs) Handles btnGuardarVenta.Click
        Try
            If cmbClientes.SelectedValue Is Nothing Then
                MessageBox.Show("Debe seleccionar un cliente para la venta.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim nuevaVenta As New Venta()
            nuevaVenta.IDCliente = CInt(cmbClientes.SelectedValue)
            nuevaVenta.Fecha = dtpFechaVenta.Value.Date

            ventaBLL.Insertar(nuevaVenta, listaItemsVenta)

            MessageBox.Show("Venta guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LimpiarFormulario()

        Catch ex As Exception
            MessageBox.Show("Error al guardar la venta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargarVentaNueva()
        Try
            LimpiarFormulario()

            ' Habilito el botón de guardado
            btnGuardarVenta.Enabled = True
            btnModificarVenta.Enabled = False
            btnEliminarVenta.Enabled = False
        Catch ex As Exception
            MessageBox.Show("Error al cargar la nueva venta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargarVentaParaEdicion(idVenta As Integer)
        Try
            LimpiarFormulario()
            CargarClientes()

            ' Cargo los datos de la venta
            Dim dtVenta As DataTable = ventaBLL.BuscarPorId(idVenta)
                
            If dtVenta IsNot Nothing AndAlso dtVenta.Rows.Count > 0 Then
                Dim filaVenta As DataRow = dtVenta.Rows(0)

                ' Cargo el ID del cliente en el combo
                cmbClientes.SelectedValue = CInt(filaVenta("IDCliente"))

                ' Cargo la fecha de la venta
                dtpFechaVenta.Value = CDate(filaVenta("Fecha"))

                ' Cargo el total de la venta
                txtTotalGeneral.Text = CDbl(filaVenta("Total")).ToString("C")

                ' Almaceno el ID de la venta
                idVentaSeleccionada = idVenta

                ' Cargo los ítems
                listaItemsVenta = ventaBLL.ObtenerItemsPorVentaID(idVenta)
                ActualizarGrillaYTotales()

                ' Habilito los botones de modificación y eliminación
                btnGuardarVenta.Enabled = False
                btnModificarVenta.Enabled = True
                btnEliminarVenta.Enabled = True
            Else
                MessageBox.Show("No se encontró la venta con el ID proporcionado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al cargar los datos de la venta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnModificarVenta_Click(sender As Object, e As EventArgs) Handles btnModificarVenta.Click
        Try
            If idVentaSeleccionada <= 0 Then
                MessageBox.Show("Seleccione una venta para modificar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim ventaModificada As New Venta()
            ventaModificada.ID = idVentaSeleccionada
            ventaModificada.IDCliente = CInt(cmbClientes.SelectedValue)
            ventaModificada.Fecha = dtpFechaVenta.Value.Date

            ventaBLL.Modificar(ventaModificada, listaItemsVenta)

            MessageBox.Show("Venta modificada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LimpiarFormulario()

        Catch ex As Exception
            MessageBox.Show("Error al modificar la venta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminarVenta_Click(sender As Object, e As EventArgs) Handles btnEliminarVenta.Click
        Try
            If idVentaSeleccionada <= 0 Then
                MessageBox.Show("Seleccione una venta para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If MessageBox.Show("¿Está seguro de que desea eliminar esta venta?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                ventaBLL.Eliminar(idVentaSeleccionada)

                MessageBox.Show("Venta eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                'CargarVentas()
                LimpiarFormulario()
            End If

        Catch ex As Exception
            MessageBox.Show("Error al eliminar la venta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LimpiarFormulario()
        listaItemsVenta.Clear()
        ActualizarGrillaYTotales()
        cmbClientes.SelectedIndex = -1
        cmbProductos.SelectedIndex = -1
        txtCantidad.Clear()
        txtPrecioUnitario.Clear()
        dtpFechaVenta.Value = DateTime.Now
    End Sub

End Class