REM @echo off
REM ==================================================================================
REM This batch file is to execute the SP used for Edit 101 Pre Mass Solution
REM ==================================================================================
 
 
set servnm=DC10QNXUNT01
set dbname=CPA_UNV
 
 
REM *********************************
REM The SP is executed here
REM *********************************
 
sqlcmd -S %servnm% -d %dbname% -w200 -h-1 -E -Q "exec dbo.spM_QEOB_AdminiSource_Extract_PI"
 
set statuscd=%errorlevel%
 

exit /B %statuscd%
