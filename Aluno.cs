using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teste_deixa_eu_tirar_o_zoom_se_não_não_consigo_digitar
{
    public class Aluno : Pessoa
    {
        // Exemplo de classe aluno que tá herdando da classe pessoa, ou seja, já tem nome, idade e data de nascimento (métodos), mesmo que não esteja escrito aqui
        public string? Curso { get; set; }
        public int? Matricula { get; set; }

    }
}
