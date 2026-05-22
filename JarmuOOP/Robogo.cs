using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JarmuOOP
{
	internal class Robogo: Jarmu, IKisGepjarmu
	{
		private int maxSebesseg;

		public Robogo(int sebesseg, int maxSebesseg, string rendszam) : base(sebesseg, rendszam)
		{
			this.maxSebesseg = maxSebesseg;
		}

		public int MaxSebesseg { get => maxSebesseg; set => maxSebesseg = value; }


		public bool HaladhatItt(int sebesseg)
		{
			if (sebesseg > this.maxSebesseg)
			{
				return false;
			}
			else
			{
				return true;
			}
		}

		public override bool GyorshajtottE(int sebessegKorlat)
		{
			if(this.sebesseg > sebessegKorlat)
			{
				return true;
			}
			else
			{
				return false;
			}
		}
		public override string ToString()
		{
			return "Robogo: " + base.ToString();
		}
	}
}
