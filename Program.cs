
//Aula 1 WebDeveloper C#  "Hello World" 22/08/2026 

using System.Net.Http.Json;
using Entidades;


Console.WriteLine("\n***Cadastro de Cliente***\n");
Console.WriteLine("Entre com Cadastro de Clientes:");

Console.ReadKey ();

//Programação Orientada a Objetos. Classes(Ex: Qual tipo de Produto)---Objetos (Produto X, Y , Z) 
// Classes ---> Coisas que definimos do MUNDO REAL. Composto por Atributos e Métodos 

//Atributos : Dados da Classe

//Métodos:Funções da Classe.


//Classe: Clientes.
//**Funções** 
// Id=Guid
// Nome=String
// Email=String
// Telefone=String
//CPF=String
// DataNascimento
//DateTime Data e Hora    
//DateOnly Somente Data
//TimeSpan Somente hora
// DataHoraCadastro

//Criando a variavel cliente
var cliente = new Cliente();

Console.Write("INFORME O NOME DO CLIENTE.....:");
cliente.Nome = Console.ReadLine();

Console.Write("INFORME O SEU CPF.....:");
cliente.CPF = Console.ReadLine();

Console.Write("INFORME O SEU TELEFONE.....:");
cliente.Telefone = Console.ReadLine();

Console.Write ("INFORME O SEU EMAIL.....:");
cliente.Email = Console.ReadLine();

Console.Write("INFORME DATA DE NASCIMENTO:  ");
cliente.DataNascimento = DateOnly.Parse(Console.ReadLine());

//Imprimir os dados do Cliente

Console.WriteLine("\tID..........: " + cliente.Id);
Console.WriteLine("\tNome.........: " + cliente.Nome);
Console.WriteLine("\tCPF..........: " + cliente.CPF);
Console.WriteLine("\tTelefone.....: " + cliente.Telefone);
Console.WriteLine("\tEmail........: " + cliente.Email);
Console.WriteLine("\tDATA NASC....: " + cliente.DataNascimento);
Console.WriteLine("\tCADASTRO EM..: " + cliente.DataHoraCadastro);

//Salvar Dados do arquivo

cliente.SalvarDados();


Console.ReadKey();