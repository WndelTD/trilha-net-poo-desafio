using DesafioPOO.Models;

Console.WriteLine("Smartphone Nokia:");
Smartphone Nokia = new Nokia(numero: "123455", modelo: "Nokia", imei: "432154", memoria: 64);
Nokia.Ligar();
Nokia.InstalarAplicativo("Instagram");

Console.WriteLine("\n");

Console.WriteLine("Smartphone Iphone:");
Smartphone Iphone = new Iphone(numero: "123321", modelo: "iPhone", imei: "123145", memoria: 256);
Iphone.ReceberLigacao();
Iphone.InstalarAplicativo("Facebook");