using System;
using System.Linq.Expressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace CRUD
{
    public partial class Form1 : Form
    {

        MySqlConnection Conexao;
        string connString = "datasource=localhost;username=root;" +
        "password=; database = agenda";

        public Form1()
        {
            InitializeComponent();

            txtListView.View = View.Details;
            txtListView.Columns.Add("ID", 50);
            txtListView.Columns.Add("Nome", 150);
            txtListView.Columns.Add("Email", 150);
            txtListView.Columns.Add("Telefone", 100);

        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            try
            {


                Conexao = new MySqlConnection(connString);

                string sql = "UPDATE contatos SET nome = @nome, email = @email,telefone = @telefone WHERE id = @id";

                MySqlCommand comando = new MySqlCommand(sql, Conexao);

                comando.Parameters.AddWithValue("@nome", txtNome.Text);
                comando.Parameters.AddWithValue("@email", txtEmail.Text);
                comando.Parameters.AddWithValue("@telefone", txtTelefone.Text);

                Conexao.Open();

                comando.ExecuteNonQuery();

                MessageBox.Show("Contato atualizado com sucesso!!!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Question);

            }

            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar o contato!" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Conexao.Close();

            }


        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {

                //Criar a conexão com o MySQL
                Conexao = new MySqlConnection(connString);
                //Cria a conexão para inserir os dados
                string sql = "INSERT INTO contatos (nome,email,telefone) " +
                "VALUES ('" + txtNome.Text + "','" + txtEmail.Text + "'," +
                "'" + txtTelefone.Text + "')";
                //Cria o comando SQL
                MySqlCommand comando = new MySqlCommand(sql, Conexao);
                //Abre a conexão
                Conexao.Open();
                comando.ExecuteNonQuery();
                MessageBox.Show("Contato salvo com sucesso!!!",
                "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Question);

            }
            catch (Exception ex)

            {
                MessageBox.Show("Erro ao salvar o contato!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                //fechando a conexão
                Conexao.Close();
            }
        }


        

        private void btnDeletar_Click(object sender, EventArgs e)
        {
            try
            {


                Conexao = new MySqlConnection(connString);

                string sql = "DELETE FROM contatos WHERE  id = @id";
                MySqlCommand comando = new MySqlCommand(sql, Conexao);
              comando.Parameters.AddWithValue("@id", txtId.Text);


                Conexao.Open();

                comando.ExecuteNonQuery();

                MessageBox.Show("Contato deletado com sucesso!!!","Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Question);

            }

            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar o contato!" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Conexao.Close();

            }


           }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            try
            {
                //Cria a string SQL para consultar os dados

                string query = "'" + txtLocalizar.Text + "'";
                //cria a conexão com o mysql
                Conexao = new MySqlConnection(connString);
                //cria a string SQL para inserir dados
                string sql = "SELECT * FROM contatos WHERE nome LIKE " + query + "OR email like" + query;
                //CRIA O COMANDO SQL
                MySqlCommand comando = new MySqlCommand(sql, Conexao);
                //Abre a conexão
                Conexao.Open();

                //Executa o comando
                MySqlDataReader reader = comando.ExecuteReader();
                //limpa a lista
                txtListView.Items.Clear();
                //lê os dados retornados
                while (reader.Read())
                {
                    string[] row =
                    {
reader[0].ToString(),
reader[1].ToString(),
reader[2].ToString(),
reader[3].ToString(),

};
                    //Cria um novo ListView com os dados lidos
                    var linha_listview = new ListViewItem(row);

                    //adiciona o listViewItem à lista
                    txtListView.Items.Add(linha_listview);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao consultar registro no banco" + ex.Message);

            }
            finally
            {
                //fecha a conexão
                if (Conexao != null)
                {
                    Conexao.Close();
                }

            }
        }

    }
}
