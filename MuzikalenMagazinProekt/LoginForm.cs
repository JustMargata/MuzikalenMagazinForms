using MuzikalenMagazinProekt.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MuzikalenMagazinProekt
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new MusicStoreDbContext())
                {
                    var user = db.Users.FirstOrDefault(u =>
                        u.Username.ToLower() == txtUsername.Text.ToLower() &&
                        u.Password.ToLower() == txtPass.Text.ToLower());

                    if (user != null)
                    {
                        MainForm main = new MainForm(user.Role);
                        main.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Няма такъв потребител! Опитай пак",
                                        "Грешка",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка: " + ex.Message);
            }
        }
    }
}
