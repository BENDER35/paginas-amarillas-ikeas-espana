@echo off
rem Lanzador Windows para 📒 Páginas Amarillas de los IKEA de España (delega en el .ps1 de esta carpeta)
setlocal
powershell -ExecutionPolicy Bypass -File "%~dp0paginas-amarillas-ikeas-espana.ps1" %*
exit /b %ERRORLEVEL%
