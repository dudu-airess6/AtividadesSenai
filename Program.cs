// See https://aka.ms/new-console-template for more information
double pesoEmKg;
double alturaEmMetros;
double imc;

pesoEmKg = 70.0;
alturaEmMetros= 1.75;

if (alturaEmMetros == 00)
{
    Console.WriteLine("A altura deve ser maior que 0");
}

double alturaAoQuadrado = alturaEmMetros * alturaEmMetros;
imc = pesoEmKg / alturaAoQuadrado;
double imcFormatado;
imcFormatado = Math.Round(imc, 2);

Console.WriteLine("O IMC calculado é " + imcFormatado);
