@echo off
rem Windows on ARM: gets the LEGO USB tower and the NXT ready. See README-driver.txt.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0arm-driver.ps1"
