using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Guia5Marjory_10266464
{
    public partial class Form4 : Form
    {
        private SqlConnection conn;
        private SqlCommand insert1;
        private string sCn;
        public Form4()
        {
            InitializeComponent();
            // Inicializamos la conexión usando tu clase 'conexion'
            conexion cn = new conexion();
            cn.conec();
            sCn = cn.cadena;
            conn = new SqlConnection(sCn);
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                // Consulta simplificada: solo insertamos el nombre
                string insertLibro = "INSERT INTO LIBROS(NombreLibro) VALUES (@nombre)";

                insert1 = new SqlCommand(insertLibro, conn);

                // Solo un parámetro
                insert1.Parameters.Add(new SqlParameter("@nombre", SqlDbType.VarChar)).Value = textBox1.Text;

                insert1.ExecuteNonQuery();

                // Limpiar el campo
                textBox1.Clear();

                MessageBox.Show("Libro registrado con éxito...", "Sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }
    }
}
