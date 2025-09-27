Imports SistemaVentas.BLL
Imports SistemaVentas.Entidades
Public Class FrmClientes
    ' Creo una instancia de la clase ClienteBLL
    Private clienteBLL As New ClienteBLL()

    ' Método para cargar clientes
    Private Sub CargarClientes()
        Try
            ' BuscarPorNombre con una cadena vacía trae todos los clientes
            Dim dt As DataTable = clienteBLL.BuscarPorNombre("")
            dgvClientes.DataSource = dt
            ' Oculto la columna ID
            dgvClientes.Columns("ID").Visible = False
        Catch ex As Exception
            MessageBox.Show("Error al cargar los clientes: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Método para limpiar datos de entrada
    Private Sub LimpiarDatosEntrada()
        Try
            txtCliente.Text = ""
            txtTelefono.Text = ""
            txtCorreo.Text = ""
        Catch ex As Exception
            MessageBox.Show("Error al limpiar datos de entrada: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        ' Si no hay un cliente seleccionado, lanzo la advertencia
        If dgvClientes.SelectedRows.Count = 0 Then
            MessageBox.Show("Seleccione un cliente para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Le pido la usuario confirmación antes de eliminar
        Dim confirmacion As DialogResult = MessageBox.Show("¿Está seguro de que desea eliminar este cliente?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If confirmacion = DialogResult.Yes Then
            Try
                ' Obtengo el ID del cliente
                Dim idClienteAEliminar As Integer = CInt(dgvClientes.SelectedRows(0).Cells("ID").Value)

                ' Llamo al método de eliminación
                clienteBLL.Eliminar(idClienteAEliminar)

                ' Muestro un mensaje de éxito y recargo la lista
                MessageBox.Show("Cliente eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                CargarClientes()

            Catch ex As Exception
                MessageBox.Show("Error al eliminar cliente: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        Try
            txtBuscar.Text = ""
            CargarClientes()
        Catch ex As Exception
            MessageBox.Show("Error al limpiar filtros: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click
        ' Si no hay un cliente seleccionado, lanzo la advertencia
        If dgvClientes.SelectedRows.Count = 0 Then
            MessageBox.Show("Seleccione un cliente para modificar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' Creo el objeto Cliente y asigno los valores del formulario
            Dim clienteAModificar As New Cliente()
            clienteAModificar.ID = CInt(dgvClientes.SelectedRows(0).Cells("ID").Value)
            clienteAModificar.Cliente = txtCliente.Text
            clienteAModificar.Telefono = txtTelefono.Text
            clienteAModificar.Correo = txtCorreo.Text

            ' Llamo al método de modificación
            clienteBLL.Modificar(clienteAModificar)

            ' Muestro un mensaje de éxito y recargo la lista
            MessageBox.Show("Cliente modificado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarClientes()
            LimpiarDatosEntrada()
        Catch ex As Exception
            MessageBox.Show("Error al modificar cliente: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        Try
            ' Creo el objeto Cliente y asigno los valores del formulario
            Dim nuevoCliente As New Cliente()
            nuevoCliente.Cliente = txtCliente.Text
            nuevoCliente.Telefono = txtTelefono.Text
            nuevoCliente.Correo = txtCorreo.Text

            ' Llamo al método para insertar
            clienteBLL.Insertar(nuevoCliente)

            ' Muestro un mensaje de éxito y recargo la lista
            MessageBox.Show("Cliente guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarClientes()
            LimpiarDatosEntrada()
        Catch ex As Exception
            MessageBox.Show("Error al guardar cliente: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        Try
            ' Obtengo el texto de búsqueda
            Dim textoBusqueda As String = txtBuscar.Text

            ' Llamo al método de búsqueda
            Dim dt As DataTable = clienteBLL.BuscarPorNombre(textoBusqueda)

            ' Asigno el resultado al DataGridView
            dgvClientes.DataSource = dt

        Catch ex As Exception
            MessageBox.Show("Error al buscar clientes: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvClientes_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvClientes.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvClientes.Rows(e.RowIndex)
            txtCliente.Text = row.Cells("Cliente").Value.ToString()
            txtTelefono.Text = row.Cells("Telefono").Value.ToString()
            txtCorreo.Text = row.Cells("Correo").Value.ToString()
        End If
    End Sub

    Private Sub FrmClientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarClientes()
    End Sub
End Class