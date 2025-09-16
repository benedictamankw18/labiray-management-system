<%@ Page Language="C#" %>
<!DOCTYPE html>
<html>
<head>
    <title>Minimal Test</title>
</head>
<body>
    <h1>Minimal ASP.NET Test</h1>
    <p>Time: <%= DateTime.Now %></p>
    <p>Application Path: <%= Request.ApplicationPath %></p>
    <p>Physical Path: <%= Server.MapPath("~") %></p>
</body>
</html>