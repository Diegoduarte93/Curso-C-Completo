using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio1
{
    internal class Retangulo
    {
        public double Largura;
        public double altura;



        public double Area()
        {
            return Largura * altura;
        }
        public double Perimetro()
        {
            return 2 * (Largura + altura);
        }
        public double Diagonal()
        {
            return Math.Sqrt(Largura * Largura + altura * altura);
        }
    }
}
 