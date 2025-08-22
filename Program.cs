// Gerador de senhas seguras


Random rd = new Random();

string maiusculas = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
string minusculas = "abcdefghijklmnopqrstuvwxyz";
string numeros = "0123456789";
string simbolos = "!@#$%¨&*()";
int tamanho = 10;


string senha = "";
senha += maiusculas[rd.Next(maiusculas.Length)];
senha += minusculas[rd.Next(minusculas.Length)];
senha += numeros[rd.Next(numeros.Length)];
senha += simbolos[rd.Next(simbolos.Length)];

string todos = maiusculas + minusculas + numeros + simbolos;

Console.Write("Digite o tamanho da senha: ");
tamanho = int.Parse(Console.ReadLine()!); // Obter valor do tamanho desejado da senha


for (int i = senha.Length; i < tamanho; i++)
{
 senha += todos[rd.Next(0, todos.Count())];
}

// Embaralhar
char[] senhaArray = senha.ToCharArray();
for (int i = senha.Length - 1; i > 0; i--)
{
 var j = rd.Next(i + 1);
 var temp = senhaArray[i];
 senhaArray[i] = senhaArray[j];
 senhaArray[j] = temp;

}

Console.WriteLine(senhaArray);
