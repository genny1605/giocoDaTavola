using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace giocoDaTavola
{
    public partial class Form1 : Form
    {
        Random generatore = new Random();
        int turno;
        int posizioneGiocatore1 = 0;
        int posizioneGiocatore2 = 0;
        Point[] caselle = new Point[]
        {
            new Point(12,31),
            new Point(124,31),
            new Point(178,34),
            new Point(),
            new Point(55,36),
            new Point(401,341),
            new Point(


        };
        public Form1()
        {
            InitializeComponent();
            pictureBox4.Parent = pictureBox1;
        }
        

        private void btn_dado_Click(object sender, EventArgs e)
        {
            int numeroDado = generatore.Next(1, 7);

            switch (numeroDado)
            {
                case 1:
                    pictureBox2.Image = Properties.Resources.dado1;
                    break;
                case 2:
                    pictureBox2.Image = Properties.Resources.dado2;
                    break;
                case 3:
                    pictureBox2.Image = Properties.Resources.dado3;
                    break;
                case 4:
                    pictureBox2.Image = Properties.Resources.dado4;
                    break;
                case 5:
                    pictureBox2.Image = Properties.Resources.dado5;
                    break;
                case 6:
                    pictureBox2.Image = Properties.Resources.dado6;
                    break;
            }
            if (turno == 1)
            {
                
                posizioneGiocatore1 += numeroDado;

                if (posizioneGiocatore1 >= caselle.Length)
                {
                    posizioneGiocatore1 = caselle.Length - 1;
                    MessageBox.Show("Ha vinto il Giocatore 1!");
                }

                pictureBox4.Location = caselle[posizioneGiocatore1];

                
                turno = 2;
                lbl_turno.Text = "Tocca al Giocatore 2";
            }
            else
            {
                
                posizioneGiocatore2 += numeroDado;

                if (posizioneGiocatore2 >= caselle.Length)
                {
                    posizioneGiocatore2 = caselle.Length - 1;
                    MessageBox.Show("Ha vinto il Giocatore 2!");
                }

                pictureBox3.Location = caselle[posizioneGiocatore2]; 

                
                turno = 1;
            lbl_turno.Text = "Tocca al Giocatore 1"; 
            }
            int passo = 10;
            int nuovaX = pictureBox4.Left + (passo * numeroDado);

            if (nuovaX + pictureBox4.Width <= this.ClientSize.Width)
            {
                pictureBox4.Left = nuovaX;
            }
            else
            {
                pictureBox4.Left = this.ClientSize.Width - pictureBox4.Width;
            }
        }

        
       
            }
        }
    

            
    
    

