Imports SistemaVentas.DAL
Imports System.Data
Imports SistemaVentas.Entidades

Public Class ProductoBLL

    Private dal As New ProductoDAL()

    ' Lógica para dar de alta un producto
    Public Sub Insertar(producto As Producto)
        ValidarProducto(producto)
        dal.Insertar(producto)
    End Sub

    ' Lógica para modificar un producto
    Public Sub Modificar(producto As Producto)
        ValidarProducto(producto)
        dal.Modificar(producto)
    End Sub

    ' Lógica para eliminar un producto
    Public Sub Eliminar(id As Integer)
        ' Valida que el producto exista
        Dim productoExistente As Producto = BuscarPorId(id)
        If productoExistente Is Nothing Then
            Throw New Exception("El producto con el ID " & id & " no existe.")
        End If
        dal.Eliminar(id)
    End Sub

    ' Lógica para buscar productos
    Public Function BuscarPorNombre(nombre As String, categoria As String) As DataTable
        Return dal.BuscarPorNombre(nombre, categoria)
    End Function

    ' Lógica para buscar producto por ID
    Public Function BuscarPorId(id As Integer) As Producto
        Return dal.BuscarPorId(id)
    End Function

    ' Método para validar las propiedades del producto
    Private Sub ValidarProducto(producto As Producto)
        ' Valido que el nombre no esté vacío
        If String.IsNullOrWhiteSpace(producto.Nombre) Then
            Throw New ArgumentException("El nombre del producto no puede estar vacío.")
        End If
    End Sub

End Class