using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teste_deixa_eu_tirar_o_zoom_se_não_não_consigo_digitar
{
    public class Professor : Pessoa
    {
        // Classe professor também herda da classe Pessoa
        // Ou seja, já tem nome, idade e data de nascimento (métodos), mesmo que não esteja escrito aqui

        public string? Especialidade { get; set; }
        public int Registro { get; set; }
        public double Salario { get; set; }

        // Agora eu posso fazer uma sobrecarga do método Apresentar

        public override void Apresentar() // Pra personalizar as informações do professor em específico ou com outros que eu quiser, como já coloquei o virtual na classe pai (Pessoa), só colocar o override que ele vai sobrescrever o método Apresentar da classe Pessoa
        {
            // Chama o método da classe pai (Pessoa) para apresentar os dados que já sabemos
            base.Apresentar();
            // E depois apresenta os dados específicos do professor
            Console.WriteLine($"Minha especialidade é {Especialidade}, meu registro é {Registro} e meu salário é muito bom!! Sendo de {Salario:C}.");
        }

    }
}
