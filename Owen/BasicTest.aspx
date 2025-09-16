<%@ Page Language="C#" %>
<%
    Response.Write("Basic ASP.NET test successful!<br/>");
    Response.Write("Current time: " + DateTime.Now.ToString() + "<br/>");
    Response.Write("Server: " + Environment.MachineName + "<br/>");
%>
<!DOCTYPE html>
<html>
<head>
    <title>Basic ASP.NET Test</title>
</head>
<body>
    <h1>Basic ASP.NET Functionality Test</h1>
    <p>If you can see this page, basic ASP.NET is working.</p>
    <p>Time: <%= DateTime.Now %></p>
</body>
</html>