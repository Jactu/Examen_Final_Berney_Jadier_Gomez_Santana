namespace Control_de_Inventario
{
    partial class frmInventario
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnRegistrar = new Button();
            btnNuevoproducto = new Button();
            btnAplicar = new Button();
            btnSalir = new Button();
            txtCodigo = new TextBox();
            txtMinimo = new TextBox();
            txtExistencia = new TextBox();
            txtProducto = new TextBox();
            txtMovimiento = new TextBox();
            txtCosto = new TextBox();
            rbtEntrada = new RadioButton();
            rbtSalida = new RadioButton();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            errorProvider1 = new ErrorProvider(components);
            lblResultado = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(36, 312);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(94, 29);
            btnRegistrar.TabIndex = 0;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnNuevoproducto
            // 
            btnNuevoproducto.Location = new Point(297, 312);
            btnNuevoproducto.Name = "btnNuevoproducto";
            btnNuevoproducto.Size = new Size(136, 29);
            btnNuevoproducto.TabIndex = 1;
            btnNuevoproducto.Text = "Nuevo Producto";
            btnNuevoproducto.UseVisualStyleBackColor = true;
            btnNuevoproducto.Click += btnNuevoproducto_Click;
            // 
            // btnAplicar
            // 
            btnAplicar.Location = new Point(176, 312);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(94, 29);
            btnAplicar.TabIndex = 2;
            btnAplicar.Text = "Aplicar";
            btnAplicar.UseVisualStyleBackColor = true;
            btnAplicar.Click += btnAplicar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(644, 312);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(94, 29);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(117, 61);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(125, 27);
            txtCodigo.TabIndex = 4;
            // 
            // txtMinimo
            // 
            txtMinimo.Location = new Point(589, 114);
            txtMinimo.Name = "txtMinimo";
            txtMinimo.Size = new Size(125, 27);
            txtMinimo.TabIndex = 5;
            // 
            // txtExistencia
            // 
            txtExistencia.Location = new Point(389, 117);
            txtExistencia.Name = "txtExistencia";
            txtExistencia.Size = new Size(125, 27);
            txtExistencia.TabIndex = 6;
            // 
            // txtProducto
            // 
            txtProducto.Location = new Point(375, 62);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(327, 27);
            txtProducto.TabIndex = 7;
            // 
            // txtMovimiento
            // 
            txtMovimiento.Location = new Point(137, 220);
            txtMovimiento.Name = "txtMovimiento";
            txtMovimiento.Size = new Size(125, 27);
            txtMovimiento.TabIndex = 8;
            // 
            // txtCosto
            // 
            txtCosto.Location = new Point(117, 110);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(125, 27);
            txtCosto.TabIndex = 9;
            // 
            // rbtEntrada
            // 
            rbtEntrada.AutoSize = true;
            rbtEntrada.Location = new Point(308, 223);
            rbtEntrada.Name = "rbtEntrada";
            rbtEntrada.Size = new Size(81, 24);
            rbtEntrada.TabIndex = 10;
            rbtEntrada.TabStop = true;
            rbtEntrada.Text = "Entrada";
            rbtEntrada.UseVisualStyleBackColor = true;
            // 
            // rbtSalida
            // 
            rbtSalida.AutoSize = true;
            rbtSalida.Location = new Point(395, 223);
            rbtSalida.Name = "rbtSalida";
            rbtSalida.Size = new Size(71, 24);
            rbtSalida.TabIndex = 11;
            rbtSalida.TabStop = true;
            rbtSalida.Text = "Salida";
            rbtSalida.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(520, 117);
            label1.Name = "label1";
            label1.Size = new Size(63, 20);
            label1.TabIndex = 12;
            label1.Text = "Minimo:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(48, 65);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 13;
            label2.Text = "Codigo:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(47, 117);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 14;
            label3.Text = "Costo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(39, 223);
            label4.Name = "label4";
            label4.Size = new Size(92, 20);
            label4.TabIndex = 15;
            label4.Text = "Movimiento:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(297, 65);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 16;
            label5.Text = "Producto:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(292, 120);
            label6.Name = "label6";
            label6.Size = new Size(77, 20);
            label6.TabIndex = 17;
            label6.Text = "Existencia:";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(69, 272);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(50, 20);
            lblResultado.TabIndex = 19;
            lblResultado.Text = "label8";
            // 
            // frmInventario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 347);
            Controls.Add(lblResultado);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(rbtSalida);
            Controls.Add(rbtEntrada);
            Controls.Add(txtCosto);
            Controls.Add(txtMovimiento);
            Controls.Add(txtProducto);
            Controls.Add(txtExistencia);
            Controls.Add(txtMinimo);
            Controls.Add(txtCodigo);
            Controls.Add(btnSalir);
            Controls.Add(btnAplicar);
            Controls.Add(btnNuevoproducto);
            Controls.Add(btnRegistrar);
            Name = "frmInventario";
            Text = "Almacen La Economica - Inventario";
            Load += frmInventario_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegistrar;
        private Button btnNuevoproducto;
        private Button btnAplicar;
        private Button btnSalir;
        private TextBox txtCodigo;
        private TextBox txtMinimo;
        private TextBox txtExistencia;
        private TextBox txtProducto;
        private TextBox txtMovimiento;
        private TextBox txtCosto;
        private RadioButton rbtEntrada;
        private RadioButton rbtSalida;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private ErrorProvider errorProvider1;
        private Label lblResultado;
    }
}
