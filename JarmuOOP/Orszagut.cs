using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JarmuOOP
{
	internal class Orszagut
	{
		private List<Jarmu> jarmuvek = new List<Jarmu>();
		private StreamReader sr = new StreamReader("jarmuvek.txt");
		private StreamWriter sw = new StreamWriter("buntetesek.txt");

		internal List<Jarmu> Jarmuvek { get => jarmuvek; set => jarmuvek = value; }
		

		public void JarmuvekJottek()
		{
			jarmuvek.Clear();
			while (!sr.EndOfStream)
			{
			string[] sor = sr.ReadLine().Split(";");
			if (sor[0] == "audi")
			{
				jarmuvek.Add(new AudiS8(Convert.ToInt32(sor[2]), sor[1], Convert.ToBoolean(sor[3])));
			}
			else
			{
				jarmuvek.Add(new Robogo(Convert.ToInt32(sor[2]), Convert.ToInt32(sor[3]), sor[1]));
			}

			}

		}
		public void kikerMertunkBe()
		{
			foreach(Jarmu j in jarmuvek)
			{
				if(j.GetType() is AudiS8)
				{
					if (j.GyorshajtottE(90))
					{
						sw.WriteLine(j.ToString + " Gyorshajtott");
					}
				}
				if (j.GetType() is Robogo)
				{
					
					if (j.GyorshajtottE(90))
					{
						sw.WriteLine(j.ToString + " Gyorshajtott");
					}
				}
			}
			sw.Close();
		}
	
	}
}
