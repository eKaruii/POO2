using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDWpfApp1
{
    internal class Empregado
    {
        public int Matricula {  get; set; } = 0;
        public string? Nome { get; set;} = 0;
        public string? Cpf { get; set; } = 0;
        public string? Endereco { get; set; } = 0;



        public Empregado() { }

        public Empregado(string nome, string cpf, string endereco)
        {
            Nome = nome;
            Cpf = cpf;
            Endereco = endereco;
        }

        public override string ToString()
        {
            return $"Empregado -> Matricula: {Matricula} | CPF: {Cpf}" +
                    $"Nome: {Nome} | Endereco: {Endereco}";
        }


        public void Salvar(SqlConnection conexao)
        {
            Console.WriteLine("== Salvando Empregado ==");

            if (Matricula == 0) {
                var Cmd = conexao.CreateCommand();
                Cmd.CommandText = "INSERT INT Empregado (cpf, nome,endereco) VALUE (@cpf, @nome, @endereco)";

                Cmd.Parameters.Add(new SqlParameter("cpf", Cpf));
                Cmd.Parameters.Add(new SqlParameter("nome", Nome));
                Cmd.Parameters.Add(new SqlParameter("endereco", Endereco));

                Cmd.ExecuteNonQuery();
        }
    }
}
