using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*
1. Classe Produtos
A classe Produtos representa um produto com as seguintes propriedades:

Id: Um identificador único do tipo int? (um int que pode ser nulo).

Descricao: Uma descrição do produto do tipo string? (uma string que pode ser nula).

Unitario: O preço unitário do produto, do tipo decimal.

Quantidade: A quantidade disponível do produto, do tipo int.

Setor: O setor a que o produto pertence, do tipo string?.

A classe tem duas formas de inicializar:

Construtor padrão (sem parâmetros): Esse construtor não faz nada e apenas permite criar um objeto Produtos sem valores iniciais.

Construtor com parâmetros: Esse construtor permite criar um objeto Produtos e inicializar todas as propriedades.

Método GetAll
Esse método retorna uma lista de objetos Produtos já populada com alguns dados de exemplo. Ele cria uma lista de produtos com valores específicos (como id, descrição, preço unitário, quantidade e setor) e os adiciona à lista. Ao final, o método retorna essa lista.
*/

namespace LinqCSharp
{
    public class Produtos
    {
        public int? Id { get; set; }
        public string? Descricao { get; set; }
        public decimal Unitario { get; set; }
        public int Quantidade { get; set; }
        public string? Setor { get; set; }

        public Produtos() { }

        public Produtos(int id, string descricao, decimal unitario, int quantidade, string setor)
        {
            Id = id;
            Descricao = descricao;
            Unitario = unitario;
            Quantidade = quantidade;
            Setor = setor;
        }

        public List<Produtos> GetAll()
        {
            var listaProdutos = new List<Produtos>();

            listaProdutos.Add(new Produtos(2, "Café em pó 250 gramas", 10.83M, 15, "Alimentos"));
            listaProdutos.Add(new Produtos(4, "Sabão em pó 500 gramas", 16.50M, 12, "Limpeza"));
            listaProdutos.Add(new Produtos(7, "Óleo de soja 1 litro", 7.23M, 26, "Alimentos"));
            listaProdutos.Add(new Produtos(13, "Café em pó 500 gramas", 19.99M, 8, "Alimentos"));
            listaProdutos.Add(new Produtos(18, "Óleo de soja 1 litro", 9.96M, 32, "Alimentos"));
            listaProdutos.Add(new Produtos(21, "Sabão em pedra 250 gramas", 4.12M, 63, "Limpeza"));
            listaProdutos.Add(new Produtos(27, "Suco de uva 350 ml", 3.89M, 79, "Alimentos"));

            return listaProdutos;
        }

        public List<Produtos> GetAll2()
        {
            var listaProdutos = new List<Produtos>();

            listaProdutos.Add(new Produtos(2, "Café em pó 250 gramas", 10.83M, 15, "Alimentos"));
            listaProdutos.Add(new Produtos(5, "Sabão em pó 1 kg", 30.50M, 5, "Limpeza"));
            listaProdutos.Add(new Produtos(7, "Óleo de soja 1 litro", 7.23M, 26, "Alimentos"));
            listaProdutos.Add(new Produtos(13, "Café em pó 500 gramas", 19.99M, 8, "Alimentos"));
            listaProdutos.Add(new Produtos(18, "Óleo de soja 1 litro", 9.96M, 32, "Alimentos"));
            listaProdutos.Add(new Produtos(21, "Sabão em pedra 250 gramas", 4.12M, 63, "Limpeza"));
            listaProdutos.Add(new Produtos(27, "Suco de uva 350 ml", 3.89M, 79, "Alimentos"));

            return listaProdutos;
        }

    }

    /*
    2. Classe ProdutosComparer
    A classe ProdutosComparer implementa a interface IEqualityComparer<Produtos>, que define dois métodos importantes para comparar dois objetos da classe Produtos:

    Método Equals: Compara dois objetos Produtos e determina se são iguais. Ele leva em consideração as seguintes condições:

    Se ambos os objetos referenciam o mesmo local na memória (object.ReferenceEquals(x, y)).

    Se qualquer um dos dois objetos for null.

    Se as propriedades Id, Descricao, Unitario, Quantidade e Setor dos dois objetos forem iguais.

    Se todas essas condições forem atendidas, ele retorna true, indicando que os objetos são iguais.

    Método GetHashCode: Este método gera um código de hash único para o objeto Produtos. O código de hash é utilizado, por exemplo, em operações de comparação e busca (como em coleções como HashSet ou Dictionary). Nesse caso, ele utiliza o Id do produto para gerar o código de hash. Caso o objeto seja null, ele retorna 0.
    */

    public class ProdutosComparer : IEqualityComparer<Produtos> 
    {
        public bool Equals(Produtos x, Produtos y)
        {
            //Quando o produto x for igual ao produto y
            if (object.ReferenceEquals(x,y))
            {
                return true;
            }

            //Quando o produto x ou produto y for nulo
            if (x is null || y is null)
            {
                return false;
            }

            return x.Id == y.Id && x.Descricao == y.Descricao && x.Unitario == y.Unitario && x.Quantidade == y.Quantidade && x.Setor == y.Setor;
        }

        public int GetHashCode(Produtos obj) 
        {
            //se obj é nulo
            if (obj is null)
            {
                return 0;
            }

            int IdHashCode = obj.Id.GetHashCode();
            return IdHashCode;
        }
    }
}
