namespace pryPerezAppSorteo
{
    partial class Form1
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
            lblNombreSorteo = new Label();
            lblFechaSorteo = new Label();
            lblCantidadParticipantes = new Label();
            txtNombreSorteo = new TextBox();
            txtFechaSorteo = new TextBox();
            txtCantidadParticipantes = new TextBox();
            btnRegistrar = new Button();
            SuspendLayout();
            // 
            // lblNombreSorteo
            // 
            lblNombreSorteo.AutoSize = true;
            lblNombreSorteo.Location = new Point(20, 32);
            lblNombreSorteo.Name = "lblNombreSorteo";
            lblNombreSorteo.Size = new Size(106, 15);
            lblNombreSorteo.TabIndex = 0;
            lblNombreSorteo.Text = "Nombre del sorteo";
            // 
            // lblFechaSorteo
            // 
            lblFechaSorteo.AutoSize = true;
            lblFechaSorteo.Location = new Point(20, 62);
            lblFechaSorteo.Name = "lblFechaSorteo";
            lblFechaSorteo.Size = new Size(93, 15);
            lblFechaSorteo.TabIndex = 1;
            lblFechaSorteo.Text = "Fecha del sorteo";
            // 
            // lblCantidadParticipantes
            // 
            lblCantidadParticipantes.AutoSize = true;
            lblCantidadParticipantes.Location = new Point(12, 94);
            lblCantidadParticipantes.Name = "lblCantidadParticipantes";
            lblCantidadParticipantes.Size = new Size(126, 15);
            lblCantidadParticipantes.TabIndex = 2;
            lblCantidadParticipantes.Text = "Cantidad Participantes";
            // 
            // txtNombreSorteo
            // 
            txtNombreSorteo.Location = new Point(148, 25);
            txtNombreSorteo.Name = "txtNombreSorteo";
            txtNombreSorteo.Size = new Size(112, 23);
            txtNombreSorteo.TabIndex = 3;
            txtNombreSorteo.Text = "Ingrese el nombre..";
            // 
            // txtFechaSorteo
            // 
            txtFechaSorteo.Location = new Point(148, 59);
            txtFechaSorteo.Name = "txtFechaSorteo";
            txtFechaSorteo.Size = new Size(112, 23);
            txtFechaSorteo.TabIndex = 4;
            txtFechaSorteo.Text = "ingrese fecha..";
            // 
            // txtCantidadParticipantes
            // 
            txtCantidadParticipantes.Location = new Point(148, 94);
            txtCantidadParticipantes.Name = "txtCantidadParticipantes";
            txtCantidadParticipantes.Size = new Size(112, 23);
            txtCantidadParticipantes.TabIndex = 5;
            txtCantidadParticipantes.Text = "Ingresar cantidad..";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(176, 156);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(126, 47);
            btnRegistrar.TabIndex = 6;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRegistrar);
            Controls.Add(txtCantidadParticipantes);
            Controls.Add(txtFechaSorteo);
            Controls.Add(txtNombreSorteo);
            Controls.Add(lblCantidadParticipantes);
            Controls.Add(lblFechaSorteo);
            Controls.Add(lblNombreSorteo);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombreSorteo;
        private Label lblFechaSorteo;
        private Label lblCantidadParticipantes;
        private TextBox txtNombreSorteo;
        private TextBox txtFechaSorteo;
        private TextBox txtCantidadParticipantes;
        private Button btnRegistrar;
    }
}
