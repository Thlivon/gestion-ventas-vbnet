Imports SistemaVentas.DAL
Imports System.Data
Imports SistemaVentas.Entidades

Public Class ClienteBLL

    Private dal As New ClienteDAL()

    ' Lógica para dar de alta un cliente
    Public Sub Insertar(cliente As Cliente)
        ValidarCliente(cliente)
        dal.Insertar(cliente)
    End Sub

    ' Lógica para modificar un cliente
    Public Sub Modificar(cliente As Cliente)
        ValidarCliente(cliente)
        dal.Modificar(cliente)
    End Sub

    ' Lógica para eliminar un cliente
    Public Sub Eliminar(id As Integer)
        ' Valida que el cliente exista
        Dim clienteExistente As Cliente = dal.BuscarPorId(id)
        If clienteExistente Is Nothing Then
            Throw New Exception("El cliente con el ID " & id & " no existe.")
        End If

        dal.Eliminar(id)
    End Sub

    ' Lógica para buscar clientes
    Public Function BuscarPorNombre(nombre As String) As DataTable
        Return dal.BuscarPorNombre(nombre)
    End Function

    ' Método para validar las propiedades del cliente
    Private Sub ValidarCliente(cliente As Cliente)
        ' Valido que el nombre no este vacío
        If String.IsNullOrWhiteSpace(cliente.Cliente) Then
            Throw New ArgumentException("El nombre del cliente no puede estar vacío.")
        End If
        ' Valido el formato del teléfono cuando se ha ingresado
        If Not String.IsNullOrWhiteSpace(cliente.Telefono) Then
            Dim regex As New System.Text.RegularExpressions.Regex("^\+?[\d\s\(\)-]{7,15}$")
            If Not regex.IsMatch(cliente.Telefono) Then
                Throw New ArgumentException("El formato del teléfono no es válido.")
            End If
        End If
        ' Valido el formato del correo electrónico cuando se ha ingresado
        If Not String.IsNullOrWhiteSpace(cliente.Correo) Then
            If Not System.Text.RegularExpressions.Regex.IsMatch(cliente.Correo, "^[^@\s]+@[^@\s]+\.[^@\s]+$") Then
                Throw New ArgumentException("El formato del correo electrónico no es válido.")
            End If
        End If
    End Sub

End Class
