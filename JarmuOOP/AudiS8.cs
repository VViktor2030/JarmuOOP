using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JarmuOOP
{
	internal class AudiS8: Jarmu
	{
		private bool lezerblokkolo;

		public AudiS8(int sebesseg, string rendszam,bool lezerblokkolo) : base(sebesseg, rendszam)
		{

			this.lezerblokkolo = lezerblokkolo;
		}

		public override bool GyorshajtottE(int sebessegKorlat)
		{
			if (this.sebesseg > sebessegKorlat && !this.lezerblokkolo)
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
			return "Audi: " + base.ToString();
		}

	}
}
