@echo off
 
set statuscd=0
 
sqlcmd  -d SSISDB -Q "BEGIN TRY exec usp_GetProjectRefID 'SSIS_Extract','ClaimsExtract'; END TRY BEGIN CATCH SELECT 0 AS RESULT END CATCH" -h -1 -o tempstorage.txt
 
set /p varname=<tempstorage.txt
 
del tempstorage.txt
 
"E:\Program Files\Microsoft SQL Server\140\DTS\Binn\dtexec.exe" /ISSERVER "\SSISDB\Claims\SSIS_Extract\Extract.dtsx" /Server DC10SSISLRP01  /Par "$Project::Package_ID(Int32)";%1 /Par "$ServerOption::SYNCHRONIZED(Boolean)";True /Envreference %varname% 

set Masterstatuscd=%errorlevel%
 
IF /I {"%Masterstatuscd%"} NEQ {"0"} (
 
            set statuscd=1

            echo The Extract failed. 

            )

:eof
 
IF /I {"%statuscd%"} NEQ {"0"} (
 
            echo Extract data load execution failed.

            )
 
IF /I {"%statuscd%"} EQU {"0"} (
 
            echo Extract data load completed successfully.

            )
 
echo Extract Job execution finished %date% %time%  with status %statuscd% 

exit /b %statuscd%

 