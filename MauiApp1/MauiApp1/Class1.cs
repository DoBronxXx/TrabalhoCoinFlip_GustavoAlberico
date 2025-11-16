using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp1
{
    public class Class1
    {
        private string ladoSorteado = "cara";

        public string LadoSorteado { get => ladoSorteado; set => ladoSorteado = value; }

        public Class1()
        {

        }

        public string Flip()
        {
            Random sortear = new Random();
            if (sortear.Next(2) == 0)
            {
                LadoSorteado = "cara";
            }
            else
            {
                LadoSorteado = "coroa";
            }

            return ladoSorteado;
        }
    }
}