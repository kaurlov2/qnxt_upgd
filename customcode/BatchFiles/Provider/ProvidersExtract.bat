@echo off
 
set statuscd=0
 
sqlcmd   -d SSISDB -Q "BEGIN TRY exec usp_GetProjectRefID 'MOLINA_PRVOB_ProviderDelAtt','PRVOB_PROD'; END TRY BEGIN CATCH SELECT 0 AS RESULT END CATCH" -h -1 -o txProviderDelAtt.txt
 
set /p varname=<txProviderDelAtt.txt
 
del txProviderDelAtt.txt
 
"E:\Program Files\Microsoft SQL Server\140\DTS\Binn\dtexec.exe" /ISSERVER "\SSISDB\PRVOB\MOLINA_PRVOB_ProviderDelAtt\ProviderAtt.dtsx" /Par "$Project::AppID(Int32)";%1 /Par "$ServerOption::SYNCHRONIZED(Boolean)";True /Envreference %varname%
 
set Masterstatuscd=%errorlevel%
 
IF /I {"%Masterstatuscd%"} NEQ {"0"} (
 
            set statuscd=1

            echo The SSIS Package  Provider Deletion Att failed. 

            )

:eof
 
IF /I {"%statuscd%"} NEQ {"0"} (
 
            echo  Provider Deletion Att execution failed.

            )
 
IF /I {"%statuscd%"} EQU {"0"} (
 
            echo  Provider Deletion Att completed successfully.

            )
 
echo SSIS Package  Provider Deletion Att execution finished %date% %time%  with status %statuscd%
 
	

exit /b %statuscd%

 