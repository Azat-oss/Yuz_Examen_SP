using BenchmarkDotNet.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Вывод чисел, делящиеся на 3 и 5 


namespace Examen_benchmark
{
    public class DivisibleBenchmark
    {
        private Random random = new Random(42); 
        private int[] data;
        //private int numCores;

        [Params(1000_000)]
        public int N;

        [GlobalSetup]
    public void Setup()
        {
            data = new int[N];
            for (int i = 0; i < N; i++)
            {
                data[i] = random.Next(1, 10_000); 
            }
        }

        [Benchmark]
        public void FindDivisibleBy3And5()
        {


            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] % 15 == 0)
                {
                    /* Console.WriteLine(data[i]);*/
                }
            }
        }

        [Benchmark]
        public int[] Sequential()
        {
            var result = new System.Collections.Generic.List<int>();
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] % 15 == 0)
                {
                    result.Add(data[i]);
                }
            }
            return result.ToArray();

        }

        [Benchmark]
        public int[] ParallelFor()
        {
            bool[] matches = new bool[data.Length];
            Parallel.For(0, data.Length, i => matches[i] = data[i] % 15 == 0);

            int[] result = new int[data.Length];
            int count = 0;
            for (int i = 0; i < data.Length; i++)
                if (matches[i]) result[count++] = data[i];

            return result.AsSpan(0, count).ToArray();
        }


        [Benchmark]
        public int[] ParallelPLinq()
        {
            return data.AsParallel()
                       .Where(x => x % 15 == 0)
                       .ToArray();
        }

        [Benchmark]

        public int[] TaskFactoryByCores()
        {
            int numCores = Environment.ProcessorCount;
            int cores = numCores;
            int chunkSize = (data.Length + cores - 1) / cores; // Округление вверх

            var tasks = new Task<int[]>[cores];

            // Шаг 1: Запускаем задачи — каждая обрабатывает свой кусок
            for (int core = 0; core < cores; core++)
            {
                int start = core * chunkSize;
                int end = Math.Min(start + chunkSize, data.Length);

                // Захватываем локальные переменные для каждой задачи
                tasks[core] = Task.Run(() =>
                {
                    int localCount = 0;
                    int[] localResult = new int[end - start]; // Локальный массив

                    for (int i = start; i < end; i++)
                    {
                        if (data[i] % 15 == 0)
                            localResult[localCount++] = data[i];
                    }

                    // Возвращаем только найденные элементы
                    return localResult.AsSpan(0, localCount).ToArray();
                });
            }

            // Шаг 2: Ждём завершения всех задач и собираем результаты
            Task.WaitAll(tasks);

            // Подсчитываем общее количество найденных элементов
            int totalFound = tasks.Sum(task => task.Result.Length);
            var results = new int[totalFound];

            int offset = 0;
            for (int core = 0; core < cores; core++)
            {
                int[] taskResult = tasks[core].Result;
                Array.Copy(taskResult, 0, results, offset, taskResult.Length);
                offset += taskResult.Length;
            }

            return results;
        }
        


    }
}
