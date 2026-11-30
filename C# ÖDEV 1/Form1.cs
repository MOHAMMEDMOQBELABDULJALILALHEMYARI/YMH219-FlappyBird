using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C__ÖDEV_1
{
    public partial class Form1 : Form
    {
        int pipespeed = 8;
        int gravity = 15;
        int score = 0;



        public Form1()
        {
            InitializeComponent();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
          
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            
        }

        private void Form1_Click(object sender, EventArgs e)
        {
          
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void gameTimerEvent(object sender, EventArgs e)
        {
            flappyBird.Top += gravity;
            pipeBottom.Left -= pipespeed;
            pipeTop.Left -= pipespeed;
            scoreText.Text = "score" + score;
            
            if(pipeBottom.Left<-150)
            {
                pipeBottom.Left = 800;
                score++;
            }
            if (pipeTop.Left < -180) 
            {
                pipeTop.Left = 950;
                score++;
            }
            if (flappyBird.Bounds.IntersectsWith(pipeBottom.Bounds) ||
                flappyBird.Bounds.IntersectsWith(pipeTop.Bounds) ||
                flappyBird.Bounds.IntersectsWith(ground.Bounds)
                )
            {
                endGame();
            }

            if(score>5)
            {
                pipespeed = 15;
            }

            if(flappyBird.Top<-25)
            {
                endGame();
            }
            
        }

        private void gamekeyisdown(object sender, KeyEventArgs e)
        {
         if(e.KeyCode==Keys.Space) 
            { gravity = -15; }
            
        }

        private void gamekeyisup(object sender, KeyEventArgs e)
        {
            {
                if (e.KeyCode == Keys.Space)
                { gravity = 15; }

            }
        }
        private void endGame()
        {
            gameTimer.Stop();
            scoreText.Text += "Game Over!!!";
        }

        private void pipeBottom_Click(object sender, EventArgs e)
        {

        }

        private void pipeTop_Click(object sender, EventArgs e)
        {

        }

        private void flappyBird_Click(object sender, EventArgs e)
        {

        }

        private void ground_Click(object sender, EventArgs e)
        {

        }
    }
}
