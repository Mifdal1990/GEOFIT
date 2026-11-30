Imports Npgsql

Public Class DBHelper

    ' =====================================================
    ' ===== NOM COMPLET OPERATEUR =====
    ' =====================================================
    Public Shared Function GetNomCompletOperateur(idOperateur As Integer) As String
        Dim nom As String = "Employé"

        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()
                Dim sql = "SELECT nom || ' ' || prenom FROM operateur WHERE id_operateur=@id"
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", idOperateur)
                    Dim r = cmd.ExecuteScalar()
                    If r IsNot Nothing Then nom = r.ToString()
                End Using
            End Using
        Catch ex As Exception
            ' Ignorer ou logger l'erreur
        End Try

        Return nom
    End Function

    ' =====================================================
    ' ===== ROLE OPERATEUR =====
    ' =====================================================
    Public Shared Function GetRoleOperateur(idOperateur As Integer) As String
        Dim role As String = "EMPLOYE" ' valeur par défaut

        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()
                Dim sql = "SELECT role FROM operateur WHERE id_operateur=@id"
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", idOperateur)
                    Dim r = cmd.ExecuteScalar()
                    If r IsNot Nothing Then role = r.ToString()
                End Using
            End Using
        Catch ex As Exception
            ' Ignorer ou logger l'erreur
        End Try

        Return role
    End Function

    ' =====================================================
    ' ===== ID DE L'ADMIN =====
    ' =====================================================
    Public Shared Function GetAdminId() As Integer
        Dim adminId As Integer = 0

        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()
                Dim sql = "SELECT id_operateur FROM operateur WHERE role='ADMIN' LIMIT 1"
                Using cmd As New NpgsqlCommand(sql, conn)
                    Dim r = cmd.ExecuteScalar()
                    If r IsNot Nothing Then adminId = Convert.ToInt32(r)
                End Using
            End Using
        Catch ex As Exception
            ' Ignorer ou logger l'erreur
        End Try

        Return adminId
    End Function

End Class
