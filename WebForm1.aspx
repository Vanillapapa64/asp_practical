<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebApplication1.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>REGISTRATION PAGE</h1>
            <p>User name&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:TextBox runat="server" id="Text1" type="text" /></p>
            <p>E-Mail&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:TextBox runat="server" id="Text2" type="text" /></p>
            <p>Password&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:TextBox runat="server" id="Text3" type="password" /></p>
            <p>Confirm Password&nbsp;&nbsp;
                <asp:TextBox runat="server" id="Text4" type="password" /></p>
            <asp:Button ID="Button1" OnClick="Button1_Click" runat="server" Text="Submit" />
        </div>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="User Name required" ControlToValidate="Text1"></asp:RequiredFieldValidator><br />
        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="E-Mail Required" ControlToValidate="Text2"></asp:RequiredFieldValidator><br />
        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Password Required" ControlToValidate="Text3"></asp:RequiredFieldValidator><br />
       
        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="Password must be Atleast 6 Characters Long and contain Capital, Numerical and Special Characters." ControlToValidate="Text3" ValidationExpression="^(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{6,}$"></asp:RegularExpressionValidator>
       
        <br />
        <asp:CompareValidator ID="CompareValidator1" runat="server" ErrorMessage="Passwords Don't Match." ControlToValidate="Text4" ControlToCompare="Text3"></asp:CompareValidator>
       
        <br />
        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="Not a Valid E-Mail" ControlToValidate="Text2" ValidationExpression="^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,6}$"></asp:RegularExpressionValidator>
       
        <br />
        <br />
        
       
        
       
    </form>
</body>
</html>
