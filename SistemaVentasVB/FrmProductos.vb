Imports SistemaVentas.BLL
Imports SistemaVentas.Entidades
Public Class FrmProductos
    ' Creo una instancia de la clase ClienteBLL
    Private productoBLL As New ProductoBLL()

    ' Método para cargar productos
    Private Sub CargarProductos()
        Try
            ' BuscarPorNombre con una cadena vacía trae todos los productos
            Dim dt As DataTable = productoBLL.BuscarPorNombre("", "")
            dgvProductos.DataSource = dt
            ' Oculto la columna ID
            dgvProductos.Columns("ID").Visible = False
        Catch ex As Exception
            MessageBox.Show("Error al cargar los productos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Método para limpiar datos de entrada
    Private Sub LimpiarDatosEntrada()
        Try
            txtNombre.Text = ""
            txtPrecio.Text = ""
            cmbCategoria.Text = ""
        Catch ex As Exception
            MessageBox.Show("Error al limpiar datos de entrada: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        ' Si no hay un producto seleccionado, lanzo la advertencia
        If dgvProductos.SelectedRows.Count = 0 Then
            MessageBox.Show("Seleccione un producto para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Le pido la usuario confirmación antes de eliminar
        Dim confirmacion As DialogResult = MessageBox.Show("¿Está seguro de que desea eliminar este producto?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If confirmacion = DialogResult.Yes Then
            Try
                ' Obtengo el ID del producto
                Dim idProductoAEliminar As Integer = CInt(dgvProductos.SelectedRows(0).Cells("ID").Value)

                ' Llamo al método de eliminación
                productoBLL.Eliminar(idProductoAEliminar)

                ' Muestro un mensaje de éxito y recargo la lista
                MessageBox.Show("Producto eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                CargarProductos()

            Catch ex As Exception
                MessageBox.Show("Error el producto cliente: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        Try
            txtBuscar.Text = ""
            cmbBuscar.Text = ""
            CargarProductos()
        Catch ex As Exception
            MessageBox.Show("Error al limpiar filtros: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click
        ' Si no hay un producto seleccionado, lanzo la advertencia
        If dgvProductos.SelectedRows.Count = 0 Then
            MessageBox.Show("Seleccione un producto para modificar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' Creo el objeto Producto y asigno los valores del formulario
            Dim productoAModificar As New Producto()
            productoAModificar.ID = CInt(dgvProductos.SelectedRows(0).Cells("ID").Value)
            productoAModificar.Nombre = txtNombre.Text
            productoAModificar.Precio = txtPrecio.Text
            productoAModificar.Categoria = cmbCategoria.Text

            ' Llamo al método de modificación
            productoBLL.Modificar(productoAModificar)

            ' Muestro un mensaje de éxito y recargo la lista
            MessageBox.Show("Producto modificado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarProductos()
            LimpiarDatosEntrada()
        Catch ex As Exception
            MessageBox.Show("Error al modificar producto: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        Try
            ' Creo el objeto Producto y asigno los valores del formulario
            Dim nuevoProducto As New Producto()
            nuevoProducto.Nombre = txtNombre.Text
            nuevoProducto.Precio = txtPrecio.Text
            nuevoProducto.Categoria = cmbCategoria.Text

            ' Llamo al método para insertar
            productoBLL.Insertar(nuevoProducto)

            ' Muestro un mensaje de éxito y recargo la lista
            MessageBox.Show("Producto guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarProductos()
            LimpiarDatosEntrada()
        Catch ex As Exception
            MessageBox.Show("Error al guardar cliente: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        Try
            ' Obtengo el texto y el combo de búsqueda
            Dim textoBusqueda As String = txtBuscar.Text
            Dim comboBusqueda As String = cmbBuscar.Text

            ' Llamo al método de búsqueda
            Dim dt As DataTable = productoBLL.BuscarPorNombre(textoBusqueda, comboBusqueda)

            ' Asigno el resultado al DataGridView
            dgvProductos.DataSource = dt

        Catch ex As Exception
            MessageBox.Show("Error al buscar productos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvProductos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProductos.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvProductos.Rows(e.RowIndex)
            txtNombre.Text = row.Cells("Nombre").Value.ToString()
            txtPrecio.Text = row.Cells("Precio").Value.ToString()
            cmbCategoria.Text = row.Cells("Categoria").Value.ToString()
        End If
    End Sub

    Private Sub FrmClientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarProductos()
    End Sub
End Class