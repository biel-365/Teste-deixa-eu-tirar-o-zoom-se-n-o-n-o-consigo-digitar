using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teste_deixa_eu_tirar_o_zoom_se_não_não_consigo_digitar
{
    // Exemplo da classe Pessoa
    public class Pessoa
    {
        // Atributos da classe Pessoa
        public string? Nome { get; set; }
        public int? Idade { get; set; }
        public DateOnly? DataNascimento { get; set; }

        public Pessoa() { } // Tem que ter pra fazer os outros

        // Sobrecarga do construtor da classe Pessoa
        public Pessoa(string nome, int idade, DateOnly dataNascimento)
        {
            Nome = nome;
            Idade = idade;
            DataNascimento = dataNascimento;
        }

        // Método para apresentar os dados da pessoa
        public virtual void Apresentar() // Sempre que eu quiser que a informação que tá aqui apareça com outras classes, tem que ter o virtual
        {
            Console.WriteLine($"Olá, meu nome é {Nome}, nasci em {DataNascimento} e eu tenho {Idade} anos.");
        }


    }
}
