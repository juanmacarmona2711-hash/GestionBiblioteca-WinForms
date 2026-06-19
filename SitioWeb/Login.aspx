<%@ Page Language="C#" Async="true" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="WebBiblioteca.Login" %>
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Iniciar Sesión – Biblioteca La Analfabeta</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    <style>
        body { background: linear-gradient(135deg, #1a252f 0%, #2c3e50 100%); min-height: 100vh;
               display: flex; align-items: center; justify-content: center; }
        .login-card { background: white; border-radius: 16px; padding: 40px;
                      box-shadow: 0 20px 60px rgba(0,0,0,.3); width: 100%; max-width: 400px; }
        .login-icon { font-size: 48px; color: #3498db; text-align: center; margin-bottom: 10px; }
        .login-title { text-align: center; font-weight: 700; color: #2c3e50; margin-bottom: 6px; }
        .login-sub { text-align: center; color: #7f8c8d; font-size: 13px; margin-bottom: 28px; }
        .btn-login { background: #3498db; border: none; width: 100%; padding: 12px;
                     font-size: 15px; font-weight: 600; border-radius: 8px; }
        .btn-login:hover { background: #2980b9; }
        .form-control:focus { border-color: #3498db; box-shadow: 0 0 0 .2rem rgba(52,152,219,.25); }
    </style>
</head>
<body>
    <form runat="server">
        <div class="login-card">
            <div class="login-icon"><i class="fas fa-book-open"></i></div>
            <div class="login-title">Biblioteca La Analfabeta</div>
            <div class="login-sub">Ingresa tus credenciales para continuar</div>

            <asp:Panel ID="pnlError" runat="server" Visible="false"
                CssClass="alert alert-danger py-2" role="alert">
                <i class="fas fa-exclamation-circle me-1"></i>
                <asp:Label ID="lblError" runat="server" />
            </asp:Panel>

            <div class="mb-3">
                <label class="form-label fw-semibold">Usuario</label>
                <div class="input-group">
                    <span class="input-group-text"><i class="fas fa-user"></i></span>
                    <asp:TextBox ID="txUsuario" runat="server" CssClass="form-control"
                        placeholder="Ej: ad101" MaxLength="50" />
                </div>
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txUsuario"
                    ErrorMessage="Ingresa tu usuario." CssClass="text-danger small"
                    Display="Dynamic" />
            </div>

            <div class="mb-4">
                <label class="form-label fw-semibold">Contraseña</label>
                <div class="input-group">
                    <span class="input-group-text"><i class="fas fa-lock"></i></span>
                    <asp:TextBox ID="txClave" runat="server" CssClass="form-control"
                        TextMode="Password" placeholder="••••••••" MaxLength="50" />
                </div>
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txClave"
                    ErrorMessage="Ingresa tu contraseña." CssClass="text-danger small"
                    Display="Dynamic" />
            </div>

            <asp:Button ID="btnIngresar" runat="server" Text="Ingresar"
                CssClass="btn btn-primary btn-login" OnClick="btnIngresar_Click" />

            <div class="text-center mt-3 text-muted" style="font-size:12px">
                Roles disponibles: Administrador · Bibliotecario · Invitado
            </div>
        </div>
    </form>
</body>
</html>
