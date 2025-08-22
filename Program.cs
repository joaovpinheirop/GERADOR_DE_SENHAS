// Gerador de senhas 
Random rd = new Random();

string maiusculas = "!@#$%¨&*()0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
string result = "";

for (int i = 0; i < 20; i++)
{
 int tipo = rd.Next(0, maiusculas.Count());
 result += maiusculas[tipo];
}

Console.WriteLine(result);