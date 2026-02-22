using LinqCSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqC_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void LinqFiltrar(List<Produtos> listaProdutos)
        {
            var query = from produto in listaProdutos
                        where produto.Id < 15
                        select produto;

            foreach (var q in query)
            {
                MessageBox.Show(q.Descricao);
            }
        }

        private void LinqFiltrarClassificar(List<Produtos> listaProdutos)
        {
            var query = from produto in listaProdutos
                        where produto.Id < 15
                        orderby produto.Descricao descending
                        select produto;

            foreach (var q in query)
            {
                MessageBox.Show(q.Descricao);
            }
        }

        private void LinqFiltroAgrupar(List<Produtos> listaProdutos)
        {
            var query = from produtos in listaProdutos
                        group produtos by produtos.Setor into setorGrupo
                        orderby setorGrupo.Key descending
                        select setorGrupo;

            foreach (var q in query)
            {

                var produtosOrdenados = q.OrderBy(p => p.Descricao).ToList();

                foreach (var produto in produtosOrdenados)
                {
                    MessageBox.Show($"Grupo: {q.Key}, Id: {produto.Id}, Descrição: {produto.Descricao}");
                }
            }

        }

        private void LinqSingle(int id, List<Produtos> listaProdutos)
        {
            var produto = listaProdutos.FirstOrDefault(p => p.Id >= id);

            if (produto == null)
                MessageBox.Show("Item não existe");
            else
                MessageBox.Show(produto.Id + " - " + produto.Descricao);
        }

        private decimal LinqMax(List<Produtos> listaProdutos)
        {
            var query = (from produto in listaProdutos
                        select produto.Unitario).Max();

            return query;
        }

        private decimal LinqMin(List<Produtos> listaProdutos)
        {
            var query = (from produto in listaProdutos
                         select produto.Unitario).Min();
            return query;
        }

        private decimal LinqSum(List<Produtos> listaProdutos)
        {
            var query = (from produto in listaProdutos
                         select (produto.Quantidade * produto.Unitario)).Sum();
            return query;
        }
        
        //Media aritimedica
        private double LinqMedia(List<Produtos> listaProdutos)
        {
            double query = (from produtos in listaProdutos
                             select produtos.Quantidade).Average();
            return query;
        }

        private void ValorEstoque(List<Produtos> listaProdutos)
        {
            var query = from produtos in listaProdutos select produtos;

            foreach(var q in query)
            {
                MessageBox.Show($"{q.Descricao} \nValor Unitario: {q.Unitario} \nQuantidade em Estoque: " +
                    $"{q.Quantidade} \nValor em Estoque: {q.Unitario * q.Quantidade}");
            }
        }

        private int LinqCont(List<Produtos> listaProdutos)
        {
            int query = (from produtos in listaProdutos
                         where produtos.Setor == "Alimentos"
                         select produtos).Count();

            return query;
        }

        private List<Produtos> LinqSkip(List<Produtos> listaProduotos, int quant)
        {
            return (from produtos in listaProduotos select produtos).Skip(quant).ToList();
            //return (from produtos in listaProduotos select produtos).Take(quant).ToList();
            //return (from produtos in listaProduotos select produtos).TakeWhile(x => x.Id == quant).ToList();
        }

        private bool LinqContains(List<Produtos> listaProdutos, Produtos item)
        {
            ProdutosComparer comparer = new ProdutosComparer();
            return (from produtos in listaProdutos select produtos).Contains(item, comparer);
        }

        private List<string> LinqExcept(List<Produtos> listaProdutos, List<Produtos> listaProdutos2)
        {
            var lista = (from produtos in listaProdutos //<- O que esse tem 
                         select produtos.Descricao)
                         .Except(listaProdutos2 // <- Que esse não tem
                         .Select(p => p.Descricao))
                         .ToList();
            return lista;
        }

        private List<Produtos> LinqExcept2(List<Produtos> listaProdutos, List<Produtos> listaProdutos2)
        {
            ProdutosComparer produtosComparer = new ProdutosComparer();
            var lista = (from produtos in listaProdutos //<- O que esse tem 
                         select produtos)
                         .Except(listaProdutos2, produtosComparer).ToList();// <- Que esse não tem

            return lista;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<Produtos> listaProdutos = new Produtos().GetAll();
            List<Produtos> listaProdutos2 = new Produtos().GetAll2();

            //var lista = LinqSkip(listaProdutos, 3);
            //dataGridView1.DataSource = lista;

            //O Contains não pode receber um item muito complexo, então ele precisa de um tratamento
            //Produtos item = new Produtos(7, "Óleo de soja 1 litro", 7.23M, 26, "Alimentos");

            //if (LinqContains(listaProdutos, item))
            //{
            //MessageBox.Show("Produto Existe");
            //}
            //else
            //{
            //MessageBox.Show("Produto Não Existe");
            //}

            //var paises = new List<String>() {"Brasil", "Argentina","Chile" };
            //var paises2 = new List<String>() { "Brasil", "Argentina", "Colombia", "Chile" };

            //var listaDePaises = paises2.Except(paises);

            //foreach(var pais in listaDePaises)
            //{
            //MessageBox.Show(pais);
            //}

            //List<string> listaProdutosFaltantes = LinqExcept(listaProdutos,listaProdutos2);

            //foreach (var lista in listaProdutosFaltantes)
            //{
            //MessageBox.Show(lista);
            //}

            List<Produtos> listaProdutosFaltantes = LinqExcept2(listaProdutos, listaProdutos2);

            foreach (var produto in listaProdutosFaltantes)
            {
                MessageBox.Show(produto.Id +" "+ produto.Descricao +" "+ produto.Unitario.ToString("N2"));
            }

        }
    }
}
