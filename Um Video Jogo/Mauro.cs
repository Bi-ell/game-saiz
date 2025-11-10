using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Um_Video_Jogo
{
	public class Mauro : Personagem
	{
		public Mauro()
		{
			Width = 100;
			Height = 100;
			Left = 0;
			Top = MainForm.Background.Height + this.Height;
			Load("Respirando.gif");
			direcao = -1;
		}
		
		public void Dir()
		{
			if(direcao == -1)
			{
				Load("Respirando.gif");
				direcao = 1;
			}
		}
		
		public void Esq()
		{
			if(direcao == 1)
			{
				Load("RespirandoESQ.gif");
				direcao = -1;
			}
		}
	}
}
