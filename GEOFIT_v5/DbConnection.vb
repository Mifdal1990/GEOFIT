
Imports Npgsql
Imports System.IO
Imports Newtonsoft.Json.Linq

Public Class DbConnection

    Private Shared _connectionString As String = Nothing

    Private Shared Function GetConnectionString() As String

        If String.IsNullOrWhiteSpace(_connectionString) Then

            Dim filePath As String =
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json")

            If Not File.Exists(filePath) Then
                Throw New FileNotFoundException(
                    "Fichier de configuration appsettings.json introuvable.")
            End If

            Dim json As String = File.ReadAllText(filePath)
            Dim jo As JObject = JObject.Parse(json)

            If jo("ConnectionString") Is Nothing Then
                Throw New InvalidDataException(
                    "La propriété ConnectionString est absente de appsettings.json.")
            End If

            _connectionString = jo("ConnectionString").ToString()

            If String.IsNullOrWhiteSpace(_connectionString) Then
                Throw New InvalidDataException(
                    "La chaîne de connexion PostgreSQL est vide.")
            End If

        End If

        Return _connectionString

    End Function

    Public Shared Function GetConnection() As NpgsqlConnection
        Return New NpgsqlConnection(GetConnectionString())
    End Function

End Class
