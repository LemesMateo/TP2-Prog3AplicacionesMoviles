namespace TP2BlazorWASM.Services;

public class SesionService
{
    public bool EstaLogueado { get; private set; } = false;

    public event Action? OnCambio;

    public void IniciarSesion()
    {
        EstaLogueado = true;
        OnCambio?.Invoke();
    }

    public void CerrarSesion()
    {
        EstaLogueado = false;
        OnCambio?.Invoke();
    }
}
