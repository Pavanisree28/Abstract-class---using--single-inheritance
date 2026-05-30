using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_class___using__single_inheritance
{
    abstract class vechicle
    {
        protected string vehiclename;
        public vechicle(string vehiclename)
        {
            this.vehiclename = vehiclename;
            Console.WriteLine("vechicle is calling");
        }
        public void showvechicledetails()
        {
            Console.WriteLine("vechicle namae is :"+ vehiclename);
        }
        public abstract void vechicletype();
    }

    abstract class vechicleModel: vechicle
    {
        protected string modelname;
        public vechicleModel(string vechiclename,string modelname):base(vechiclename)
        {
            this.modelname = modelname;
            Console.WriteLine("Vechicle num is calling ");
        }
        public void Displayname()
        {
            Console.WriteLine("model name is :"+modelname);
        }
        public abstract void modeltype();

    }
    class vechicledata: vechicleModel
    {
        protected int vechiclenum;
        public vechicledata(string vechiclename,string modelname,int vechiclenum):base(vechiclename,modelname)
        {
            this.vechiclenum=vechiclenum;
            Console.WriteLine("vechical data is calling");
        }
        public override void vechicletype()
        {
            Console.WriteLine("car");
        }
        public override void modeltype()
        {
            Console.WriteLine("Electric");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            vechicledata ve = new vechicledata("Audi", "A8", 99999);
            ve.showvechicledetails();
            ve.vechicletype();
            ve.Displayname();
            ve.modeltype();
        }
    }
}
