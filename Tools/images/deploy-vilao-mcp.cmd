@echo off
REM Dong bo MCP server Vilao sang thu muc runtime (duong dan khong co dau cach).
REM Chay file nay moi khi sua vilao_mcp_server.py, roi goi mcp_connector_reconnect.
copy /Y "%~dp0vilao_mcp_server.py" "%USERPROFILE%\.dsh\runtimes\vilao-mcp\vilao_mcp_server.py"
echo Da dong bo. Tiep theo: mcp_connector_reconnect key=custom-vilao
