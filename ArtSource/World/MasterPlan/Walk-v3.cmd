@echo off
start "Mirim Walk" "C:\Program Files\Blender Foundation\Blender 5.3\blender.exe" --disable-autoexec "%~dp0Mirim_Master.blend" --python-exit-code 1 -P "%~dp0walk.py"
