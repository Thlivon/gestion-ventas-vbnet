Imports System.Data
Imports SistemaVentas.BLL
Imports SistemaVentas.Entidades

Public Class FrmConsultaVentas

    ' Creo las instancias BLL
    Private clienteBLL As New ClienteBLL()
    Private productoBLL As New ProductoBLL()
    Private ventaBLL As New VentaBLL()

    Private Sub FrmConsultaVentas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarFiltros()
        dgvVentas.AutoGenerateColumns = True
    End Sub

    Private Sub CargarFiltros()
        Try
            ' Obtengo todos los clientes
            Dim dtFiltroClientes As DataTable = clienteBLL.BuscarPorNombre("")
            Dim filaVaciaClientes As DataRow = dtFiltroClientes.NewRow()
            filaVaciaClientes("ID") = 0
            filaVaciaClientes("Cliente") = "-- Todos --"
            dtFiltroClientes.Rows.InsertAt(filaVaciaClientes, 0)
            cmbFiltroClientes.DataSource = dtFiltroClientes
            cmbFiltroClientes.DisplayMember = "Cliente"
            cmbFiltroClientes.ValueMember = "ID"

            ' Obtengo todos los productos
            Dim dtFiltroProductos As DataTable = productoBLL.BuscarPorNombre("", "")
            Dim filaVaciaProductos As DataRow = dtFiltroProductos.NewRow()
            filaVaciaProductos("ID") = 0
            filaVaciaProductos("Nombre") = "-- Todos --"
            dtFiltroProductos.Rows.InsertAt(filaVaciaProductos, 0)
            cmbFiltroProductos.DataSource = dtFiltroProductos
            cmbFiltroProductos.DisplayMember = "Nombre"
            cmbFiltroProductos.ValueMember = "ID"

        Catch ex As Exception
            MessageBox.Show("Error al cargar los filtros: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBuscarVentas_Click(sender As Object, e As EventArgs) Handles btnBuscarVentas.Click
        Try
            Dim idCliente As Integer = 0
            Dim idProducto As Integer = 0
            Dim fechaDesde As DateTime = dtpFechaDesde.Value
            Dim fechaHasta As DateTime = dtpFechaHasta.Value

            ' Obtengo el ID cliente del combo
            If CInt(cmbFiltroClientes.SelectedValue) > 0 Then
                idCliente = CInt(cmbFiltroClientes.SelectedValue)
            End If
            ' Obtengo el ID producto del combo
            If CInt(cmbFiltroProductos.SelectedValue) > 0 Then
                idProducto = CInt(cmbFiltroProductos.SelectedValue)
            End If

            ' Si las fechas son las predeterminadas, se asume que no hay filtro de fecha.
            If fechaDesde = dtpFechaDesde.MinDate AndAlso fechaHasta = dtpFechaHasta.MinDate Then
                fechaDesde = DateTime.MinValue
                fechaHasta = DateTime.MinValue
            End If

            ' Busco las ventas
            Dim dtVentasFiltradas As DataTable = ventaBLL.BuscarVentas(fechaDesde, fechaHasta, idCliente, idProducto)
            dgvVentas.DataSource = dtVentasFiltradas

        Catch ex As Exception
            MessageBox.Show("Error al buscar las ventas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvVentas_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvVentas.CellDoubleClick
        Try
            ' Verifico que el doble clic no sea en la cabecera de la grilla
            If e.RowIndex >= 0 Then
                ' Obtiengo el ID de la venta seleccionada
                Dim idVenta As Integer = CInt(dgvVentas.Rows(e.RowIndex).Cells("ID").Value)

                ' Creo una instancia del formulario FrmVentas
                Dim frmVentas As New FrmVentas()

                ' Llamo al método en FrmVentas para cargar los datos de la venta
                frmVentas.CargarVentaParaEdicion(idVenta)

                ' Muestro el formulario FrmVentas
                frmVentas.ShowDialog()
            End If
        Catch ex As Exception
            MessageBox.Show("Error al cargar la venta para edición: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCargarVenta_Click(sender As Object, e As EventArgs) Handles btnCargarVenta.Click
        Try
            ' Creo una instancia del formulario FrmVentas
            Dim frmVentas As New FrmVentas()

            ' Llamo al método en FrmVentas para cargar el formulario para una nueva venta
            frmVentas.CargarVentaNueva()

            ' Muestro el formulario FrmVentas
            frmVentas.ShowDialog()
        Catch ex As Exception
            MessageBox.Show("Error al cargar la nueva venta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class