Imports System.IO

Module Program

    Dim commands As List(Of String)

    Sub Main(args As String())
        commands = args.ToList()

        Console.WriteLine("FileCleanup (c) Luca Franziskowski 2026")

        If commands.Count = 0 OrElse commands(0).ToLower() = "help" Then
            Help()
            Return
        End If

        Try
            RunCleanup()
        Catch ex As Exception
            Console.WriteLine("Error: " & ex.Message)
        End Try
    End Sub

    Sub RunCleanup()

        Dim olderThan As DateTime? = Nothing
        Dim searchPattern As String = "*.*"
        Dim targetPath As String = ""
        Dim forceDelete As Boolean = False

        Dim i As Integer = 0

        While i < commands.Count

            Select Case commands(i).ToLower()

                Case "-d"
                    i += 1
                    Dim days = ReadNumber(i)
                    olderThan = DateTime.Now.AddDays(-days)

                Case "-m"
                    i += 1
                    Dim months = ReadNumber(i)
                    olderThan = DateTime.Now.AddMonths(-months)

                Case "-y"
                    i += 1
                    Dim years = ReadNumber(i)
                    olderThan = DateTime.Now.AddYears(-years)

                Case "-f", "-l"
                    i += 1

                    If i >= commands.Count Then
                        Throw New ArgumentException("Missing filter pattern.")
                    End If

                    searchPattern = commands(i)

                Case "-force"
                    forceDelete = True

                Case Else
                    targetPath = commands(i)

            End Select

            i += 1

        End While

        If olderThan Is Nothing Then
            Throw New ArgumentException("No time filter specified. Use -d, -m or -y.")
        End If

        If String.IsNullOrWhiteSpace(targetPath) Then
            Throw New ArgumentException("No target directory specified.")
        End If

        If Not Directory.Exists(targetPath) Then
            Throw New DirectoryNotFoundException("Directory not found: " & targetPath)
        End If

        Dim files = Directory.GetFiles(targetPath, searchPattern, SearchOption.TopDirectoryOnly) _
            .Where(Function(f) File.GetLastWriteTime(f) < olderThan.Value) _
            .ToList()

        Console.WriteLine()
        Console.WriteLine("Directory   : " & targetPath)
        Console.WriteLine("Filter      : " & searchPattern)
        Console.WriteLine("Older than  : " & olderThan.Value.ToString("yyyy-MM-dd HH:mm"))
        Console.WriteLine("Files found : " & files.Count)
        Console.WriteLine()

        If files.Count = 0 Then
            Console.WriteLine("No files found for cleanup.")
            Return
        End If

        For Each file In files
            Console.WriteLine(file)
        Next

        If Not forceDelete Then

            Console.WriteLine()
            Console.Write("Delete these files? (y/n): ")

            Dim answer = Console.ReadLine()

            If answer Is Nothing OrElse answer.ToLower() <> "y" Then
                Console.WriteLine("Operation cancelled.")
                Return
            End If

        End If

        Dim deletedCount As Integer = 0

        For Each file In files

            Try
                IO.File.Delete(file)
                deletedCount += 1

            Catch ex As Exception

                Console.WriteLine("Could not delete file:")
                Console.WriteLine(file)
                Console.WriteLine("Reason: " & ex.Message)

            End Try

        Next

        Console.WriteLine()
        Console.WriteLine("Cleanup completed.")
        Console.WriteLine("Deleted files: " & deletedCount)

    End Sub

    Function ReadNumber(index As Integer) As Integer

        If index >= commands.Count Then
            Throw New ArgumentException("Missing numeric value.")
        End If

        Dim value As Integer

        If Not Integer.TryParse(commands(index), value) OrElse value <= 0 Then
            Throw New ArgumentException("Invalid numeric value: " & commands(index))
        End If

        Return value

    End Function

    Sub Help()

        Console.WriteLine()
        Console.WriteLine("Usage:")
        Console.WriteLine("FileCleanup TIMECOMMAND FILTERCOMMAND PATH [OPTIONS]")
        Console.WriteLine()

        Console.WriteLine("------------ Time Commands ------------")
        Console.WriteLine("-d DAYS       Cleanup files older than X days")
        Console.WriteLine("-m MONTHS     Cleanup files older than X months")
        Console.WriteLine("-y YEARS      Cleanup files older than X years")
        Console.WriteLine()

        Console.WriteLine("------------ Filter Commands ------------")
        Console.WriteLine("-f *.ext      Delete only matching extensions")
        Console.WriteLine("-l name.*     Delete only matching filenames")
        Console.WriteLine()

        Console.WriteLine("------------ Options ------------")
        Console.WriteLine("-force        Delete files without confirmation")
        Console.WriteLine()

        Console.WriteLine("------------ Examples ------------")
        Console.WriteLine("FileCleanup -d 30 -f *.log C:\Temp")
        Console.WriteLine("FileCleanup -m 6 -l export.* C:\Exports")
        Console.WriteLine("FileCleanup -y 1 -f *.bak D:\Backup -force")
        Console.WriteLine()

    End Sub

End Module