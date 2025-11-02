using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Resources.ResXFileRef;

namespace palindroma
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            string textoOriginal = txtPalabra.Text;
            string textoSinEspacios = textoOriginal.Replace(" ", "").ToLower(); // Elimina espacios y convierte a minúsculas

            // Invierte el texto
            char[] caracteres = textoSinEspacios.ToCharArray();
            Array.Reverse(caracteres);
            string textoInvertido = new string(caracteres);

            // Compara el texto original (sin espacios y en minúsculas) con el invertido
            if (textoSinEspacios == textoInvertido)
            {
                MessageBox.Show($"'{textoOriginal}' es un palíndromo.", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"'{textoOriginal}' no es un palíndromo.", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
