
using System;
using System.Collections.Generic;

namespace TarryAlgorithmLab
{
    public class TarryMove
    {
        public int From { get; }
        public int To { get; }
        public bool FirstVisit { get; }
        public bool ReturnToParent { get; }

        public TarryMove(int from, int to,
            bool firstVisit, bool returnToParent)
        {
            From = from;
            To = to;
            FirstVisit = firstVisit;
            ReturnToParent = returnToParent;
        }
    }

    public class TarryAlgorithm
    {
        public const int VertexCount = 6;

        // Неориентированный связный граф
        public static readonly (int From, int To)[] Edges =
        {
            (0, 1), // A - B
            (0, 2), // A - C
            (1, 2), // B - C
            (1, 3), // B - D
            (2, 4), // C - E
            (3, 4), // D - E
            (3, 5), // D - F
            (4, 5)  // E - F
        };

        private readonly List<int>[] neighbors =
            new List<int>[VertexCount];

        private readonly List<TarryMove> moves =
            new List<TarryMove>();

        public IReadOnlyList<TarryMove> Moves => moves;

        public int Start { get; private set; }

        public TarryAlgorithm()
        {
            for (int i = 0; i < VertexCount; i++)
                neighbors[i] = new List<int>();

            foreach (var edge in Edges)
            {
                neighbors[edge.From].Add(edge.To);
                neighbors[edge.To].Add(edge.From);
            }

            // Делаем порядок выбора соседей постоянным
            foreach (var list in neighbors)
                list.Sort();

            Run(0);
        }

        public void Run(int start)
        {
            if (start < 0 || start >= VertexCount)
                throw new ArgumentOutOfRangeException(
                    nameof(start));

            Start = start;
            moves.Clear();

            // Вершина, из которой маркер пришёл впервые
            int[] parent = new int[VertexCount];
            Array.Fill(parent, -1);
            parent[start] = start;

            // Запоминаем использованные направления
            var used =
                new HashSet<(int From, int To)>();

            // Следующий сосед, которого нужно проверить
            int[] nextIndex = new int[VertexCount];

            int current = start;

            while (true)
            {
                int target = -1;
                var list = neighbors[current];

                // Ищем неиспользованный канал,
                // исключая возврат к предшественнику
                while (nextIndex[current] < list.Count)
                {
                    int candidate =
                        list[nextIndex[current]++];

                    if (candidate == parent[current])
                        continue;

                    if (!used.Contains((current, candidate)))
                    {
                        target = candidate;
                        break;
                    }
                }

                // Других направлений нет:
                // возвращаемся к предшественнику
                if (target == -1 &&
                    current != start &&
                    !used.Contains((current, parent[current])))
                {
                    target = parent[current];
                }

                // Завершить обход можно только в корне
                if (target == -1)
                {
                    if (current != start)
                        throw new InvalidOperationException(
                            "Маркер остановился вне стартовой вершины.");

                    break;
                }

                bool returning =
                    current != start &&
                    target == parent[current];

                bool firstVisit = parent[target] == -1;

                used.Add((current, target));

                if (firstVisit)
                    parent[target] = current;

                moves.Add(new TarryMove(
                    current, target, firstVisit, returning));

                current = target;
            }

            // Проверяем результат для связного графа
            if (moves.Count != 2 * Edges.Length)
                throw new InvalidOperationException(
                    "Не все направления рёбер пройдены.");
        }
    }
}
