using System;
using System.Drawing; // Necesario para Point, Size, Color, Fonts
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace DbLoginApp
{
    public class Form1 : Form
    {
        private TextBox txtUser, txtPass;
        private Button btnLogin;
        private readonly string dbPath;

        public Form1()
        {
            BuildUI();
            // Define la ruta del archivo SQLite
            dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "login_demo.db");
            EnsureDb();
        }

        private void BuildUI()
        {
            // 1. Configuración de la Ventana (Estilo Dark Corporate)
            Text = "Acceso al Sistema";
            Size = new Size(400, 450); // Más alto para dar aire
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(30, 30, 35); // Gris casi negro
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            // Fuentes
            var titleFont = new Font("Segoe UI", 18, FontStyle.Bold);
            var labelFont = new Font("Segoe UI", 10);
            var textFont = new Font("Segoe UI", 11);

            // 2. Título Grande
            var lblTitle = new Label
            {
                Text = "INICIAR SESIÓN",
                ForeColor = Color.White,
                Font = titleFont,
                AutoSize = true,
                Location = new Point(100, 40) // Centrado aprox
            };
            // Ajuste fino para centrar horizontalmente
            lblTitle.Location = new Point((this.ClientSize.Width - lblTitle.PreferredWidth) / 2, 40);

            // 3. Usuario (Label + TextBox)
            var lblUser = new Label
            {
                Text = "USUARIO",
                ForeColor = Color.Silver,
                Font = labelFont,
                Location = new Point(50, 100),
                AutoSize = true
            };

            txtUser = new TextBox
            {
                Location = new Point(50, 125),
                Width = 280,
                Height = 30, // Visualmente más alto
                Font = textFont,
                BackColor = Color.FromArgb(50, 50, 55), // Input oscuro
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle // Borde plano
            };

            // 4. Contraseña (Label + TextBox)
            var lblPass = new Label
            {
                Text = "CONTRASEÑA",
                ForeColor = Color.Silver,
                Font = labelFont,
                Location = new Point(50, 180),
                AutoSize = true
            };

            txtPass = new TextBox
            {
                Location = new Point(50, 205),
                Width = 280,
                Font = textFont,
                UseSystemPasswordChar = true,
                BackColor = Color.FromArgb(50, 50, 55),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // 5. Botón Login (Estilo Moderno)
            btnLogin = new Button
            {
                Text = "ACCEDER",
                Location = new Point(50, 280),
                Width = 280,
                Height = 45,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.RoyalBlue, // Azul corporativo
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            // 6. Pie de página (Decorativo)
            var lblFooter = new Label
            {
                Text = "Secure Database Connection © 2024",
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 8),
                AutoSize = true,
                Location = new Point(100, 380)
            };
            lblFooter.Location = new Point((this.ClientSize.Width - lblFooter.PreferredWidth) / 2, 380);


            // Añadir Controles
            Controls.AddRange(new Control[] { lblTitle, lblUser, txtUser, lblPass, txtPass, btnLogin, lblFooter });
        }

        // --- LÓGICA (Intacta) ---

        private void EnsureDb()
        {
            if (File.Exists(dbPath)) return;

            try
            {
                using var conn = new SqliteConnection($"Data Source={dbPath}");
                conn.Open();

                using var cmd = conn.CreateCommand();
                cmd.CommandText =
                    "CREATE TABLE Users(Id INTEGER PRIMARY KEY, Username TEXT UNIQUE, Password TEXT);" +
                    "INSERT INTO Users(Username, Password) VALUES('admin', '1234');";

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error DB: {ex.Message}");
            }
        }

        private void BtnLogin_Click(object? s, EventArgs e)
        {
            try
            {
                using var conn = new SqliteConnection($"Data Source={dbPath}");
                conn.Open();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT COUNT(1) FROM Users WHERE Username = @u AND Password = @p";
                cmd.Parameters.AddWithValue("@u", txtUser.Text);
                cmd.Parameters.AddWithValue("@p", txtPass.Text);

                var result = cmd.ExecuteScalar();
                int count = Convert.ToInt32(result);

                if (count > 0)
                {
                    MessageBox.Show($"Bienvenido, {txtUser.Text}.", "Acceso Autorizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Error de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPass.Clear();
                    txtPass.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error de conexión: {ex.Message}", "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}