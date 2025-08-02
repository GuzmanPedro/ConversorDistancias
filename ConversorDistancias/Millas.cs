public class Millas
{
    public double Valor { get; set; }

    public Millas(double valor)
    {
        Valor = valor;
    }

    public Kilometros A_Kilometros()
    {
        double kilometros = Valor * 1.60934;
        return new Kilometros(kilometros);
    }
}
