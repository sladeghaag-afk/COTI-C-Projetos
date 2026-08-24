using System.Linq.Expressions;

namespace Entidades
{
    public class Cliente
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public DateOnly DataNascimento { get; set; }
        public DateTime DataHoraCadastro { get; set; } = DateTime.Now;
    
        /// <SalvarDados>
        /// Método Para Salvar Dados em arquivo TXT local. 
       /// </SalvarDados>
         public void  SalvarDados ()
        {
           try
            {
              //Criando um arquivo na máquina local do usuário:
              //true -> modo apend, registro salvos no mesmo arquivo
              var sw = new StreamWriter("c:\\temp\\clientes.txt",true); 
              
              //Escrevendo os Dados do cliente nos arquivos
              sw.WriteLine(Id);
              sw.WriteLine(Nome);
              sw.WriteLine(CPF);
              sw.WriteLine(Telefone);
              sw.WriteLine(Email);
              sw.WriteLine(DataNascimento);
              sw.WriteLine(DataHoraCadastro);
              
              //Fechamento de Arquivo (Obrigatório)

              sw.Close();

              Console.WriteLine("\nDADOS GRAVADOS COM SUCESSO JOVEM!!!");

            
            
            }
        
              

            catch(Exception ex)
            
            {
                Console.WriteLine("\nFalha ao salvar os dados");
            }
            


         
         }
    }
}