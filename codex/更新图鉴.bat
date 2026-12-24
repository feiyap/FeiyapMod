@echo off
chcp 65001 >nul
cd /d "%~dp0"
echo 正在扫描工作区全部 MOD 并重新生成图鉴数据...
python build_codex.py
if %ERRORLEVEL% NEQ 0 (
    echo.
    echo [错误] 生成失败，请确认本机已安装 Python 3。
    pause
    exit /b 1
)
echo.
echo 完成！双击 index.html 即可打开最新版图鉴。
pause
