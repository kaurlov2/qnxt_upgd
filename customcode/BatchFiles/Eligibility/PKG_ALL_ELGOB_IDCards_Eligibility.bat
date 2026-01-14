REM @echo off
REM ==================================================================================
REM This batch file is to execute the SP used for Edit 101 Pre Mass Solution
REM ==================================================================================
 
 
set servnm=DC10QNXUNT01
set dbname=QNXT_ELIGPROC_UNV
 
 
REM *********************************
REM The SP is executed here
REM *********************************
 
sqlcmd -S %servnm% -d %dbname% -w200 -h-1 -E -Q "exec dbo.sp_Eligibility_Member_Update"
 
set statuscd=%errorlevel%
 

exit /B %statuscd%
