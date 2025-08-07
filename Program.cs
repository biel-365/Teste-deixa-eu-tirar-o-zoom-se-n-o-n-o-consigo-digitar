using Teste_deixa_eu_tirar_o_zoom_se_não_não_consigo_digitar;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Criando um Objeto");

        // Instanciado um objeto da classe Pessoa
        Pessoa pessoa1 = new Pessoa();
        // Atribuindo valores aos atributos do objeto
        pessoa1.Nome = "João";
        pessoa1.Idade = 30;
        pessoa1.DataNascimento = new DateOnly(1993, 5, 15);

        // Apresentando os dados da pessoa1
        pessoa1.Apresentar();

        // Instanciando um objeto da classe Pessoa usando o construtor com parâmetros

        Pessoa pessoa2 = new Pessoa("Maria", 25, new DateOnly(1998, 3, 10));

        Console.WriteLine("\n------------------------------------------------");
        // Criando um Objeto Aluno herdado da pessoa

        Aluno aluno1 = new Aluno();

        // Atributos classe Pessoa
        aluno1.Nome = "Carlos";
        aluno1.Idade = 20;
        aluno1.DataNascimento = new DateOnly(2003, 7, 22);

        // Atributos classe Aluno
        aluno1.Curso = "Engenharia";
        aluno1.Matricula = 123456;

        // Mostrando os dados do aluno1
        aluno1.Apresentar();

        Console.WriteLine("\n------------------------------------------------");
        // Criando um Objeto Professor herdado de pessoa

        Professor professor1 = new Professor();

        professor1.Nome = "Cris";
        professor1.Idade = 40;
        professor1.DataNascimento = new DateOnly(1983, 11, 5);
        professor1.Salario = 5000;
        professor1.Especialidade = "TI";
        professor1.Registro = 101;

        // Mostrando os dados do professor1
        professor1.Apresentar();
    }
}