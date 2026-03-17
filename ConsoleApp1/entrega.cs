class Entrega
{
    public int Codigo { get; set; }
    public string Remetente { get; set; }
    public DateTime DataEnvio { get; set; }
    public double Peso { get; set; }
    public double Distancia { get; set; }
    public string TipoFrete { get; set; }

    public double CalcularFrete()
    {
        double coeficiente = 1;

        switch (TipoFrete.ToLower())
        {

            case "eco":
                coeficiente = 3;
                break;
            case "normal":
                coeficiente = 2;
                break;
            case "expressa":
                coeficiente = 1;
                break;
            case "proprietaria":
                coeficiente = 0;
                break;
        }

        return ((Distancia * 10) + (Peso / 100)) * coeficiente;





        
    }






}