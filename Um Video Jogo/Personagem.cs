using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Um_Video_Jogo
{
	public class Personagem : PictureBox
	{
		public Personagem()
		{
			SizeMode = PictureBoxSizeMode.StretchImage;
			BackColor = Color.Transparent;
			Parent = MainForm.Background;
		}
		public int hp = 10;
		public int atq = 3;
		public int speed = 25;
		public int direcao;
		
	}
}
