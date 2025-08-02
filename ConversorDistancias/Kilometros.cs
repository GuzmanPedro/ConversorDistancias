public class Kilometros
{
    public double Valor { get; set; }

    public Kilometros(double valor)
    {
        Valor = valor;
    }

    public Millas A_Millas()
    {
        double millas = Valor / 1.60934;
        return new Millas(millas);
    }
}
