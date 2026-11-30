namespace DesafioPOO.Models
{
    public class Nokia : Smartphone
    {
        public Nokia(string numero, string modelo, string imei, int memoria) : base(numero, modelo, imei, memoria)
        {
            numero = "132435";

            modelo = "Nokia";

            imei = "432154";

            memoria = 64;
        }

        public virtual void Ligar()
        {
            Console.WriteLine("Ligando...");
        }   

        public virtual void ReceberLigacao()
        {
            Console.WriteLine("Recebendo Ligação...");
        }


        public override void InstalarAplicativo(string nomeApp)
        {
            Console.WriteLine($"Instalando o aplicativo \"{nomeApp}\" no Nokia");
        }
    }
}