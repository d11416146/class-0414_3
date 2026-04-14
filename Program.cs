using System.Security.Cryptography.X509Certificates;

namespace class_0414_3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Caller c = new Caller();
            
            person p = new Student();
            

            c.CallGetName(new person());

            c.CallGetName(new Student());

            c.CallGetName(new Teacher());

            //c.GetName(p);



        }
    }
}
