using System;
using System.Collections.Generic;
using System.Text;

namespace TrabalhoEsteban2bimestre
{
    internal class ChamadodeTi
    {
        public string Cliente { get; set; }
        public string Problema { get; set; }
        public bool Status { get; set; }
        public int Prioridade { get; set; }
        int NumeroChamado { get; set; }

        public class Chamada
        {
            public int NumeroChamado { get; set; }
            public string Nome { get; set; }
            public string Problema { get; set; }
            public bool Status { get; set; }
            public int Prioridade { get; set; }
        }
    }
}

