namespace DesafioPOO.Models
{
    public abstract class Smartphone
    {
        public string Numero { get; set; }

        private string Modelo { get; set; }

        private string IMEI { get; set; }

        private int Memoria { get; set;}
        public Smartphone(string numero, string modelo, string imei, int memoria)
        {
            numero = Numero;
            
            modelo = Modelo;

            imei = IMEI;

            memoria = Memoria;

        }

        public Smartphone(string modelo)
        {
            Modelo = modelo;
        }

        public void Ligar()
        {
            Console.WriteLine("Ligando...");
        }

        public void ReceberLigacao()
        {
            Console.WriteLine("Recebendo ligação...");
        }

        public abstract void InstalarAplicativo(string nomeApp);
    }
    
}
