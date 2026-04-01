using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prakt15_Vysotskiy
{
    public partial class Form1 : Form
    {
        string check = "";
        Address a = new Address();
        public Form1()
        {
            InitializeComponent();
        }
        
        
        private void buttonCreate_Click(object sender, EventArgs e)
        {
            
 
            if ((textBoxIndex.Text != "Введите индекс" && textBoxIndex.Text != "")
                && (textBoxCity.Text != "Введите страну" && textBoxCity.Text != "")
                && (textBoxCity.Text != "Введите город" && textBoxCity.Text != "")
                && (textBoxStreet.Text != "Введите улицу" && textBoxStreet.Text != "")
                && (textBoxHome.Text != "Введите дом" && textBoxHome.Text != ""))
            {
                a.SetIndex(textBoxIndex.Text);
                a.SetCountry(textBoxCountry.Text);
                a.SetCity(textBoxCity.Text);
                a.SetStreet(textBoxStreet.Text);
                a.SetHome(textBoxHome.Text);
                a.SetCorpus(textBoxCorpus.Text);
                a.SetOffice(textBoxOffice.Text);
                label1.Text = $"Результат:\nАдрес занесён";


                buttonCreate.Enabled = false;
                buttonDelete.Enabled = true;
                buttonEdit.Enabled = true;
                buttonGet.Enabled = true;
                
            }
            else
            {
                label1.Text = $"Введите данные";
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (a != null && a.GetAddress() != labelResult.Text)
            {
                a.SetIndex(textBoxIndex.Text);
                a.SetCountry(textBoxCountry.Text);
                a.SetCity(textBoxCity.Text);
                a.SetStreet(textBoxStreet.Text);
                a.SetHome(textBoxHome.Text);
                a.SetCorpus(textBoxCorpus.Text);
                a.SetOffice(textBoxOffice.Text);
                label1.Text = $"Результат:\nАдрес изменён";
            }
            else
            {
                label1.Text = $"Нечего менять";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonGet_Click(object sender, EventArgs e)
        {
            if (a != null)
            {
                labelResult.Text = $"Адрес: {a.GetAddress()}"; 
            }
            else
            {
                label1.Text = $"Нечего вывести";
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (a != null)
            {
                a = null;
                buttonCreate.Enabled = true;
                buttonDelete.Enabled = false;
                buttonEdit.Enabled = false;
                buttonGet.Enabled = false;
                labelResult.Text = "";
            }
            else
            {
                label1.Text = "Нечего очищать";
            }
        }
    }
}
