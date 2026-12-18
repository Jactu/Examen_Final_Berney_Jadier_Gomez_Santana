namespace Control_de_Inventario
{
    public partial class frmInventario : Form
    {
      
        string Codigo;
        string Producto;
        decimal Costo;
        decimal Valor;
        int Existencia;
        int Minimo;

        public frmInventario()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show
                ("Estas seguro de que desea salir?",
                "Confirmar Salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Close();
            }

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            bool valido = true;

            if (txtCodigo.Text.Length != 3 || !int.TryParse(txtCodigo.Text, out _))
            {
                errorProvider1.SetError(txtCodigo, "Debe tener 3 digitos.");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtProducto.Text))
            {
                errorProvider1.SetError(txtProducto, " Ingrese el producto.");
                valido = false;
            }

            if (!decimal.TryParse(txtCosto.Text, out Costo) || Costo <= 0)
            {
                errorProvider1.SetError(txtCosto, "Ingrese un costo mayor que 0.");
                valido = false;
            }

            if (!int.TryParse(txtExistencia.Text, out Existencia) || Existencia < 0)
            {
                errorProvider1.SetError(txtExistencia, "Ingrese un entero de 0 en adelante.");
                valido = false;
            }
            if (!int.TryParse(txtMinimo.Text, out Minimo) || Minimo <= 0)
            {
                errorProvider1.SetError(txtMinimo, "Ingrese un entero mayor que 0.");
                valido = false;
            }
            if (!valido)
            {
                MessageBox.Show("Hay campos invalidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Codigo = txtCodigo.Text;
            Producto = txtProducto.Text;

            Valor = Existencia * Costo;



            lblResultado.Text = "Existencia actual: " + Existencia.ToString("N2") + "Valor del inventario: RD$" + Valor.ToString("N2");


            txtCodigo.Enabled = false;
            txtCosto.Enabled = false;
            txtExistencia.Enabled = false;
            txtMinimo.Enabled = false;
            txtMovimiento.Enabled = false;
            txtProducto.Enabled = false;

            MessageBox.Show("Producto registrado correctamente.", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnNuevoproducto_Click(object sender, EventArgs e)
        {
            txtCodigo.Clear();
            txtCosto.Clear();
            txtExistencia.Clear();
            txtMinimo.Clear();
            txtMovimiento.Clear();
            txtProducto.Clear();

            rbtEntrada.Checked = false;
            rbtSalida.Checked = false;

            Codigo = "";
            Producto = "";
            Costo = 0;
            Existencia = 0;
            Minimo = 0;
            Valor = 0;

            lblResultado.Text = "Existencia actual: 0" + "Valor del Inventario: RD$ 0.00";
            errorProvider1.Clear();
            txtCodigo.Enabled = true;
            txtCosto.Enabled = true;
            txtExistencia.Enabled = true;
            txtMinimo.Enabled = true;
            txtMovimiento.Enabled = true;
            txtProducto.Enabled = true;
            txtCodigo.Focus();
            MessageBox.Show("Listo para registrar un nuevo producto.", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void frmInventario_Load(object sender, EventArgs e)
        {
            lblResultado.Text = "";

        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            int movimiento;

           if (string.IsNullOrEmpty(Codigo))
            {
                MessageBox.Show("Primero debe registrar un producto.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
           if (!int.TryParse(txtMovimiento.Text, out movimiento) || movimiento <= 0)
            {
                errorProvider1.SetError(txtMovimiento, "Ingrese un entero mayor que 0.");

                MessageBox.Show("Hay campos invalidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (rbtSalida.Checked)
            {
                if (movimiento > Existencia)
                {
                    errorProvider1.SetError(txtMovimiento, "La salida supera la existencia.");

                    MessageBox.Show("No hay suficiente existencia.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;

                }
                Existencia -= movimiento;
            }
            else if (rbtEntrada.Checked)
            {
                Existencia += movimiento;
            }
            else
            {
                MessageBox.Show("Selecione Entrada o salida.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Valor = Existencia * Costo;

            lblResultado.Text = "Existencia actual: " + Existencia + "Valor del Inventario: RD$ " + Valor.ToString("N2");

            MessageBox.Show("Movimiento aplicado correctamente.", "Informacion ", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            if (Existencia <= Minimo)
            {
                MessageBox.Show("Debe reponer este producto. La existencia alcanzo el minimo.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            txtMovimiento.Clear();
            errorProvider1.Clear();
        }
        
    }
}
