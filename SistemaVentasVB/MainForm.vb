Public Class MainForm

    Private Sub btnClientes_Click(sender As Object, e As EventArgs) Handles btnClientes.Click
        ' Creo una instancia del formulario FrmClientes.
        Dim frmClientes As New FrmClientes()

        ' Muestro el formulario FrmClientes.
        frmClientes.ShowDialog()
    End Sub

    Private Sub btnProductos_Click(sender As Object, e As EventArgs) Handles btnProductos.Click
        ' Creo una instancia del formulario FrmProductos.
        Dim frmProductos As New FrmProductos()

        ' Muestra el formulario FrmProductos.
        frmProductos.ShowDialog()
    End Sub

    Private Sub btnConsultaVentas_Click(sender As Object, e As EventArgs) Handles btnConsultaVentas.Click
        ' Creo una instancia del formulario FrmConsultaVentas.
        Dim frmConsultaVentas As New FrmConsultaVentas()

        ' Muestra el formulario FrmConsultaVentas.
        frmConsultaVentas.ShowDialog()
    End Sub

End Class