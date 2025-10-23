using Microsoft.Maui.Controls;

namespace jescobarAS3.Views;

public partial class vUno : ContentPage
{
    // Variables globales
    string usuarioglobal = "a";
    string contrasglobal = string.Empty; // inicializado para evitar null

    public vUno()
    {
        InitializeComponent();
    }

    // Constructor que recibe datos desde vTres
    public vUno(string usuarioacceso, string contrasenaaccesso)
    {
        InitializeComponent();
        usuarioglobal = usuarioacceso;
        contrasglobal = contrasenaaccesso;
    }

    private void btnAbrir_Clicked(object sender, EventArgs e)
    {
        try
        {
            string usuario = txtUsuario.Text;
            string contrasena = txtContrasena.Text;

            if (usuario == usuarioglobal && contrasena == contrasglobal)
            {
                Navigation.PushAsync(new vDos(usuario, contrasena));
            }
            else
            {
                DisplayAlert("Error", "Usuario o contraseña incorrectos", "OK");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void btnRegistro_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new vTres());
    }
}

