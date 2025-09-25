using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Examen_benchmark
{
     class Program
    {
        static void Main(string[] args)
        {
            BenchmarkRunner.Run<DivisibleBenchmark>();


        }

        
    }




       
}
