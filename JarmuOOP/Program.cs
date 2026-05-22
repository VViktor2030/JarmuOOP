namespace JarmuOOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Orszagut o = new Orszagut();
            o.JarmuvekJottek();
            foreach(var i in o.Jarmuvek)
            {
				Console.WriteLine(i);
            }
            o.kikerMertunkBe();
        }
    }
}
