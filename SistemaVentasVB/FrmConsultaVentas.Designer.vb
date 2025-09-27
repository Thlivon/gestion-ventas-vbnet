<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmConsultaVentas
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dgvVentas = New System.Windows.Forms.DataGridView()
        Me.btnCargarVenta = New System.Windows.Forms.Button()
        Me.btnBuscarVentas = New System.Windows.Forms.Button()
        Me.cmbFiltroProductos = New System.Windows.Forms.ComboBox()
        Me.cmbFiltroClientes = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dtpFechaHasta = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.dtpFechaDesde = New System.Windows.Forms.DateTimePicker()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvVentas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(26, 79)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(81, 16)
        Me.Label5.TabIndex = 29
        Me.Label5.Text = "Fecha hasta"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(26, 48)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(87, 16)
        Me.Label4.TabIndex = 28
        Me.Label4.Text = "Fecha desde"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.dgvVentas)
        Me.GroupBox1.Controls.Add(Me.btnCargarVenta)
        Me.GroupBox1.Controls.Add(Me.btnBuscarVentas)
        Me.GroupBox1.Controls.Add(Me.cmbFiltroProductos)
        Me.GroupBox1.Controls.Add(Me.cmbFiltroClientes)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.dtpFechaHasta)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.dtpFechaDesde)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(776, 426)
        Me.GroupBox1.TabIndex = 30
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Ventas"
        '
        'dgvVentas
        '
        Me.dgvVentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvVentas.Location = New System.Drawing.Point(6, 95)
        Me.dgvVentas.Name = "dgvVentas"
        Me.dgvVentas.RowHeadersWidth = 51
        Me.dgvVentas.RowTemplate.Height = 24
        Me.dgvVentas.Size = New System.Drawing.Size(764, 280)
        Me.dgvVentas.TabIndex = 37
        '
        'btnCargarVenta
        '
        Me.btnCargarVenta.Location = New System.Drawing.Point(646, 384)
        Me.btnCargarVenta.Name = "btnCargarVenta"
        Me.btnCargarVenta.Size = New System.Drawing.Size(124, 39)
        Me.btnCargarVenta.TabIndex = 31
        Me.btnCargarVenta.Text = "Cargar venta"
        Me.btnCargarVenta.UseVisualStyleBackColor = True
        '
        'btnBuscarVentas
        '
        Me.btnBuscarVentas.Location = New System.Drawing.Point(695, 55)
        Me.btnBuscarVentas.Name = "btnBuscarVentas"
        Me.btnBuscarVentas.Size = New System.Drawing.Size(75, 34)
        Me.btnBuscarVentas.TabIndex = 36
        Me.btnBuscarVentas.Text = "Buscar"
        Me.btnBuscarVentas.UseVisualStyleBackColor = True
        '
        'cmbFiltroProductos
        '
        Me.cmbFiltroProductos.FormattingEnabled = True
        Me.cmbFiltroProductos.Location = New System.Drawing.Point(312, 67)
        Me.cmbFiltroProductos.Name = "cmbFiltroProductos"
        Me.cmbFiltroProductos.Size = New System.Drawing.Size(271, 24)
        Me.cmbFiltroProductos.TabIndex = 34
        '
        'cmbFiltroClientes
        '
        Me.cmbFiltroClientes.FormattingEnabled = True
        Me.cmbFiltroClientes.Location = New System.Drawing.Point(312, 36)
        Me.cmbFiltroClientes.Name = "cmbFiltroClientes"
        Me.cmbFiltroClientes.Size = New System.Drawing.Size(271, 24)
        Me.cmbFiltroClientes.TabIndex = 33
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(247, 67)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 16)
        Me.Label1.TabIndex = 32
        Me.Label1.Text = "Producto"
        '
        'dtpFechaHasta
        '
        Me.dtpFechaHasta.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFechaHasta.Location = New System.Drawing.Point(107, 67)
        Me.dtpFechaHasta.Name = "dtpFechaHasta"
        Me.dtpFechaHasta.Size = New System.Drawing.Size(119, 22)
        Me.dtpFechaHasta.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(247, 36)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(48, 16)
        Me.Label2.TabIndex = 31
        Me.Label2.Text = "Cliente"
        '
        'dtpFechaDesde
        '
        Me.dtpFechaDesde.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFechaDesde.Location = New System.Drawing.Point(107, 36)
        Me.dtpFechaDesde.Name = "dtpFechaDesde"
        Me.dtpFechaDesde.Size = New System.Drawing.Size(119, 22)
        Me.dtpFechaDesde.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(14, 378)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(300, 16)
        Me.Label3.TabIndex = 38
        Me.Label3.Text = "Presione doble clic sobre una venta para editarla"
        '
        'FrmConsultaVentas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "FrmConsultaVentas"
        Me.Text = "Consulta Ventas"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgvVentas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents dtpFechaHasta As DateTimePicker
    Friend WithEvents Label2 As Label
    Friend WithEvents dtpFechaDesde As DateTimePicker
    Friend WithEvents cmbFiltroProductos As ComboBox
    Friend WithEvents cmbFiltroClientes As ComboBox
    Friend WithEvents btnBuscarVentas As Button
    Friend WithEvents dgvVentas As DataGridView
    Friend WithEvents btnCargarVenta As Button
    Friend WithEvents Label3 As Label
End Class
