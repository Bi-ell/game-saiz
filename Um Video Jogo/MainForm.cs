using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Um_Video_Jogo
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		
		public static PictureBox Background = new PictureBox();
		public static PictureBox chao = new PictureBox();
		public Mauro Mario = new Mauro();
		
		void MainFormLoad(object sender, EventArgs e)
		{
			Background.Parent = this;
			Background.SizeMode = PictureBoxSizeMode.StretchImage;
			Background.Height = (this.Height - (this.Height / 3));
			Background.Width = this.Width;
			Background.Load("FUNDI.png");
			
			chao.Parent = this;
			chao.Width = this.Width;
			chao.Height = (this.Height / 3);
			chao.Top = Background.Bottom;
			chao.BackgroundImage = Image.FromFile("Chão.jpeg");
			chao.BackgroundImageLayout = ImageLayout.Tile;
		}
		void MainFormKeyDown(object sender, KeyEventArgs e)
		{
			if(e.KeyCode == Keys.A)
			{
				Mario.Esq();
			}
			if(e.KeyCode == Keys.D)
			{
				Mario.Dir();
			}
		}
	}
}
