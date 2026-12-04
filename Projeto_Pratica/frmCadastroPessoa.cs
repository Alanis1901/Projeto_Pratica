using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Projeto_Pratica
{
    public partial class frmCadastroPessoa : Projeto_Pratica.frmCadastro
    {
        protected bool isFisica;

        public frmCadastroPessoa() : base()
        {
            InitializeComponent();
            dtpDataNascimentoCriacao.MaxDate = DateTime.Today;
            this.isFisica = true;
        }

        public override void CamposRestricoes()
        {
            base.CamposRestricoes();

            txtNomeRazaoSocial.MaxLength = 40;
            txtApelidoNomeFantasia.MaxLength = 40;
            txtCpfCnpj.MaxLength = 14;
            txtRgInscEstadual.MaxLength = 10;
            txtEmail.MaxLength = 40;
            txtTelefone.MaxLength = 20;
            txtEndereco.MaxLength = 40;
            txtNumeroEndereco.MaxLength = 20;
            txtComplementoEndereco.MaxLength = 40;
            txtBairro.MaxLength = 40;
            txtCep.MaxLength = 8;


            txtCpfCnpj.KeyPress -= ApenasNumeros;
            txtCpfCnpj.KeyPress += ApenasNumeros;

            txtRgInscEstadual.CharacterCasing = CharacterCasing.Upper;
            txtRgInscEstadual.KeyPress -= ApenasNumerosOuIsento;
            txtRgInscEstadual.KeyPress += ApenasNumerosOuIsento;

            txtTelefone.KeyPress -= ApenasNumeros;
            txtTelefone.KeyPress += ApenasNumeros;

            txtCep.KeyPress -= ApenasNumeros;
            txtCep.KeyPress += ApenasNumeros;
        }

        // RG / Inscrição Estadual: aceita só números, ou a palavra ISENTO (somente Pessoa Jurídica)
        public void ApenasNumerosOuIsento(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            string texto = txtRgInscEstadual.Text;
            bool comecaComLetra = texto.Length > 0 && char.IsLetter(texto[0]);

            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = comecaComLetra; // não mistura números com ISENTO
                return;
            }

            if (!isFisica && char.IsLetter(e.KeyChar))
            {
                char letra = char.ToUpper(e.KeyChar);
                string novoTexto = texto.Remove(txtRgInscEstadual.SelectionStart, txtRgInscEstadual.SelectionLength)
                                        .Insert(txtRgInscEstadual.SelectionStart, letra.ToString());

                if ("ISENTO".StartsWith(novoTexto))
                {
                    e.KeyChar = letra;
                    return;
                }
            }

            e.Handled = true;
        }
        public override bool ValidacaoCampos()
        {
            base.ValidacaoCampos();

            // --- RG / Inscrição Estadual ---
            string rgIe = txtRgInscEstadual.Text.Trim();
            if (rgIe.Length > 0 && char.IsLetter(rgIe[0]) && (isFisica || rgIe != "ISENTO"))
            {
                MessageBox.Show(isFisica ? "O RG deve conter apenas números." : "Inscrição Estadual inválida. Informe apenas números ou ISENTO.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRgInscEstadual.Focus();
                return false;
            }

            // --- CPF ou CNPJ ---
            string doc = txtCpfCnpj.Text.Trim();
            if (!string.IsNullOrEmpty(doc))
            {
                if (isFisica) // Se for Pessoa Física (CPF)
                {
                    if (doc.Length != 11)
                    {
                        MessageBox.Show("CPF deve conter 11 dígitos.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtCpfCnpj.Focus();
                        return false;
                    }
                    if (!validaCPF.IsCpf(doc))
                    {
                        MessageBox.Show("CPF inválido.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtCpfCnpj.Focus();
                        return false;
                    }
                }
                else // Se for Pessoa Jurídica (CNPJ)
                {
                    if (doc.Length != 14)
                    {
                        MessageBox.Show("CNPJ deve conter 14 dígitos.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtCpfCnpj.Focus();
                        return false;
                    }
                    if (!validaCNPJ.IsCnpj(doc))
                    {
                        MessageBox.Show("CNPJ inválido.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtCpfCnpj.Focus();
                        return false;
                    }
                }
            }

            // --- Data de Nascimento/Criação ---
            if (dtpDataNascimentoCriacao.Value > DateTime.Today)
            {
                MessageBox.Show("A Data de Nascimento/Criação não pode ser uma data futura.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDataNascimentoCriacao.Focus();
                return false;
            }

            // --- E-mail ---
            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !System.Text.RegularExpressions.Regex.IsMatch(txtEmail.Text, @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$"))
            {
                MessageBox.Show("E-mail inválido. Informe um endereço de e-mail no formato correto (ex: nome@dominio.com).", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            // --- CEP ---
            if (!string.IsNullOrWhiteSpace(txtCep.Text) && txtCep.Text.Length < 8)
            {
                MessageBox.Show("CEP inválido.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCep.Focus();
                return false;
            }

            return true;
        }
    }
}
