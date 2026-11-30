namespace DesafioPOO.Models
{
    public class Iphone : Smartphone
    {
        public Iphone(string numero, string modelo, string imei, int memoria) : base(numero, modelo, imei, memoria)
        {
            Numero = "123321";

            modelo = "iPhone";

            imei = "123145";

            memoria = 256;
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
            Console.WriteLine($"Instalando o aplicativo \"{nomeApp}\" no Iphone");
        }
    }
}