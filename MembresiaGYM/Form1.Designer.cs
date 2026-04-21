namespace MembresiaGYM
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.TextbEdad = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.RbtnBasico = new System.Windows.Forms.RadioButton();
            this.RbtnPremium = new System.Windows.Forms.RadioButton();
            this.RbtnEstandar = new System.Windows.Forms.RadioButton();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.CheckbAlberca = new System.Windows.Forms.CheckBox();
            this.ChechbEstacionamiento = new System.Windows.Forms.CheckBox();
            this.CheckbNutriologo = new System.Windows.Forms.CheckBox();
            this.ChechbGuardarropa = new System.Windows.Forms.CheckBox();
            this.BtnCalcular = new System.Windows.Forms.Button();
            this.BtnLimpiar = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.DarkGray;
            this.label1.Font = new System.Drawing.Font("Tahoma", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.GrayText;
            this.label1.Location = new System.Drawing.Point(357, -3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 57);
            this.label1.TabIndex = 0;
            this.label1.Text = "GYM";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.DarkGray;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Location = new System.Drawing.Point(340, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(155, 21);
            this.label2.TabIndex = 1;
            this.label2.Text = "Costos membresias";
            // 
            // TextbEdad
            // 
            this.TextbEdad.Location = new System.Drawing.Point(351, 108);
            this.TextbEdad.Name = "TextbEdad";
            this.TextbEdad.Size = new System.Drawing.Size(127, 22);
            this.TextbEdad.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(348, 86);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(131, 19);
            this.label3.TabIndex = 3;
            this.label3.Text = "Edad del cliente";
            // 
            // RbtnBasico
            // 
            this.RbtnBasico.AutoSize = true;
            this.RbtnBasico.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.RbtnBasico.Location = new System.Drawing.Point(57, 201);
            this.RbtnBasico.Name = "RbtnBasico";
            this.RbtnBasico.Size = new System.Drawing.Size(109, 20);
            this.RbtnBasico.TabIndex = 4;
            this.RbtnBasico.TabStop = true;
            this.RbtnBasico.Text = "Basico ($300)";
            this.RbtnBasico.UseVisualStyleBackColor = false;
            // 
            // RbtnPremium
            // 
            this.RbtnPremium.AutoSize = true;
            this.RbtnPremium.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.RbtnPremium.Location = new System.Drawing.Point(57, 278);
            this.RbtnPremium.Name = "RbtnPremium";
            this.RbtnPremium.Size = new System.Drawing.Size(120, 20);
            this.RbtnPremium.TabIndex = 5;
            this.RbtnPremium.TabStop = true;
            this.RbtnPremium.Text = "Premium ($800)";
            this.RbtnPremium.UseVisualStyleBackColor = false;
            // 
            // RbtnEstandar
            // 
            this.RbtnEstandar.AutoSize = true;
            this.RbtnEstandar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.RbtnEstandar.Location = new System.Drawing.Point(57, 238);
            this.RbtnEstandar.Name = "RbtnEstandar";
            this.RbtnEstandar.Size = new System.Drawing.Size(121, 20);
            this.RbtnEstandar.TabIndex = 6;
            this.RbtnEstandar.TabStop = true;
            this.RbtnEstandar.Text = "Estandar ($500)";
            this.RbtnEstandar.UseVisualStyleBackColor = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(55, 165);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(149, 19);
            this.label4.TabIndex = 7;
            this.label4.Text = "Tipo de Membresia";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(582, 165);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(167, 19);
            this.label5.TabIndex = 8;
            this.label5.Text = "Servicios Adicionales";
            // 
            // CheckbAlberca
            // 
            this.CheckbAlberca.AutoSize = true;
            this.CheckbAlberca.BackColor = System.Drawing.Color.Thistle;
            this.CheckbAlberca.Location = new System.Drawing.Point(586, 201);
            this.CheckbAlberca.Name = "CheckbAlberca";
            this.CheckbAlberca.Size = new System.Drawing.Size(181, 20);
            this.CheckbAlberca.TabIndex = 9;
            this.CheckbAlberca.Text = "Acceso a la alberca (+80)";
            this.CheckbAlberca.UseVisualStyleBackColor = false;
            // 
            // ChechbEstacionamiento
            // 
            this.ChechbEstacionamiento.AutoSize = true;
            this.ChechbEstacionamiento.BackColor = System.Drawing.Color.Thistle;
            this.ChechbEstacionamiento.Location = new System.Drawing.Point(586, 318);
            this.ChechbEstacionamiento.Name = "ChechbEstacionamiento";
            this.ChechbEstacionamiento.Size = new System.Drawing.Size(161, 20);
            this.ChechbEstacionamiento.TabIndex = 10;
            this.ChechbEstacionamiento.Text = "Estacionamiento (+50)";
            this.ChechbEstacionamiento.UseVisualStyleBackColor = false;
            // 
            // CheckbNutriologo
            // 
            this.CheckbNutriologo.AutoSize = true;
            this.CheckbNutriologo.BackColor = System.Drawing.Color.Thistle;
            this.CheckbNutriologo.Location = new System.Drawing.Point(586, 238);
            this.CheckbNutriologo.Name = "CheckbNutriologo";
            this.CheckbNutriologo.Size = new System.Drawing.Size(130, 20);
            this.CheckbNutriologo.TabIndex = 11;
            this.CheckbNutriologo.Text = "Nutriologo (+100)";
            this.CheckbNutriologo.UseVisualStyleBackColor = false;
            // 
            // ChechbGuardarropa
            // 
            this.ChechbGuardarropa.AutoSize = true;
            this.ChechbGuardarropa.BackColor = System.Drawing.Color.Thistle;
            this.ChechbGuardarropa.Location = new System.Drawing.Point(586, 278);
            this.ChechbGuardarropa.Name = "ChechbGuardarropa";
            this.ChechbGuardarropa.Size = new System.Drawing.Size(138, 20);
            this.ChechbGuardarropa.TabIndex = 12;
            this.ChechbGuardarropa.Text = "Guardarropa (+40)";
            this.ChechbGuardarropa.UseVisualStyleBackColor = false;
            // 
            // BtnCalcular
            // 
            this.BtnCalcular.BackColor = System.Drawing.Color.RosyBrown;
            this.BtnCalcular.Location = new System.Drawing.Point(344, 343);
            this.BtnCalcular.Name = "BtnCalcular";
            this.BtnCalcular.Size = new System.Drawing.Size(150, 48);
            this.BtnCalcular.TabIndex = 13;
            this.BtnCalcular.Text = "Calcular Total";
            this.BtnCalcular.UseVisualStyleBackColor = false;
            this.BtnCalcular.Click += new System.EventHandler(this.BtnCalcular_Click);
            // 
            // BtnLimpiar
            // 
            this.BtnLimpiar.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.BtnLimpiar.Location = new System.Drawing.Point(367, 425);
            this.BtnLimpiar.Name = "BtnLimpiar";
            this.BtnLimpiar.Size = new System.Drawing.Size(90, 33);
            this.BtnLimpiar.TabIndex = 14;
            this.BtnLimpiar.Text = "Limpiar";
            this.BtnLimpiar.UseVisualStyleBackColor = false;
            this.BtnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(484, 108);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(45, 19);
            this.label6.TabIndex = 15;
            this.label6.Text = "Años";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGray;
            this.ClientSize = new System.Drawing.Size(841, 508);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.BtnLimpiar);
            this.Controls.Add(this.BtnCalcular);
            this.Controls.Add(this.ChechbGuardarropa);
            this.Controls.Add(this.CheckbNutriologo);
            this.Controls.Add(this.ChechbEstacionamiento);
            this.Controls.Add(this.CheckbAlberca);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.RbtnEstandar);
            this.Controls.Add(this.RbtnPremium);
            this.Controls.Add(this.RbtnBasico);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TextbEdad);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TextbEdad;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton RbtnBasico;
        private System.Windows.Forms.RadioButton RbtnPremium;
        private System.Windows.Forms.RadioButton RbtnEstandar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox CheckbAlberca;
        private System.Windows.Forms.CheckBox ChechbEstacionamiento;
        private System.Windows.Forms.CheckBox CheckbNutriologo;
        private System.Windows.Forms.CheckBox ChechbGuardarropa;
        private System.Windows.Forms.Button BtnCalcular;
        private System.Windows.Forms.Button BtnLimpiar;
        private System.Windows.Forms.Label label6;
    }
}

