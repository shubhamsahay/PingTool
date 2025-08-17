<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ping.aspx.cs" Inherits="PingTool.Ping" %>

<!DOCTYPE html>
<html>
<head>
    <title>Ping Tool</title>
</head>
<body>
    <h2>Ping Tool</h2>
    <form id="form1" runat="server">
        Enter IP/Host: 
        <asp:TextBox ID="txtIP" runat="server"></asp:TextBox>
        <asp:Button ID="btnPing" Text="Ping" runat="server" OnClick="btnPing_Click" />
        <br /><br />
        <asp:TextBox ID="txtResult" runat="server" TextMode="MultiLine" Rows="15" Columns="70"></asp:TextBox>
    </form>
</body>
</html>
