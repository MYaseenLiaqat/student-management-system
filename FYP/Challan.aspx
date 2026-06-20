<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Challan.aspx.cs" Inherits="FYP.Challan1" %>
<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %><!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <style>
    body:nth-of-type(1) img[src*="Blank.gif"] {
        display: none;
    }
</style>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptViewer1" runat="server"></asp:ScriptManager>
        <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" Height="750"></rsweb:ReportViewer>
    </form>
</body>
</html>
