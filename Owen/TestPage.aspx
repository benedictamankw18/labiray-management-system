<%@ Page Language="C#" %>
<!DOCTYPE html>
<html>
<head>
    <title>Simple Test</title>
</head>
<body>
    <h1>Simple ASP.NET Test Page</h1>
    <p>Current time: <%= DateTime.Now.ToString() %></p>
    <p>Application Path: <%= Request.ApplicationPath %></p>
    <p>Physical Path: <%= Server.MapPath("~") %></p>
    <p>Session ID: <%= Session.SessionID %></p>
</body>
</html>