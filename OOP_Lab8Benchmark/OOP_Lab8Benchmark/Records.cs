using BenchmarkDotNet.Attributes;

namespace OOPRecordsBenchmark {
    public class ProductClass {
        public int Id { get; init; }
        public string Name { get; init; } = "";
        public double Price { get; init; }

        public ProductClass WithPrice(double newPrice) =>
            new() { Id = Id, Name = Name, Price = newPrice };
    }

    public record class ProductRecordClass(int Id, string Name, double Price);

    public readonly record struct ProductRecordStruct(int Id, string Name, double Price);

    [ShortRunJob]
    [MemoryDiagnoser]
    [RankColumn]
    [MarkdownExporter, AsciiDocExporter, HtmlExporter]
    public class RecordsBenchmarkTest {
        [Params(100, 10_000)]
        public int N;

        private ProductClass _sampleClass = null!;
        private ProductRecordClass _sampleRecordClass = null!;
        private ProductRecordStruct _sampleRecordStruct;

        [GlobalSetup]
        public void Setup() {
            _sampleClass = new ProductClass { Id = 1, Name = "Laptop", Price = 1000 };
            _sampleRecordClass = new ProductRecordClass(1, "Laptop", 1000);
            _sampleRecordStruct = new ProductRecordStruct(1, "Laptop", 1000);
        }

        [Benchmark(Baseline = true)]
        public ProductClass Create_Class() {
            ProductClass last = null!;
            for (int i = 0; i < N; i++) {
                last = new ProductClass { Id = i, Name = "Item", Price = 99.9 };
            }
            return last;
        }

        [Benchmark]
        public ProductRecordClass Create_RecordClass() {
            ProductRecordClass last = null!;
            for (int i = 0; i < N; i++) {
                last = new ProductRecordClass(i, "Item", 99.9);
            }
            return last;
        }

        [Benchmark]
        public ProductRecordStruct Create_RecordStruct() {
            ProductRecordStruct last = default;
            for (int i = 0; i < N; i++) {
                last = new ProductRecordStruct(i, "Item", 99.9);
            }
            return last;
        }

        // 2. Копіювання зі зміною одного поля (with-вираз проти ручного копіювання)
        [Benchmark]
        public ProductClass MutateCopy_Class() {
            var current = _sampleClass;
            for (int i = 0; i < N; i++) {
                current = current.WithPrice(i);
            }
            return current;
        }

        [Benchmark]
        public ProductRecordClass MutateCopy_RecordClass() {
            var current = _sampleRecordClass;
            for (int i = 0; i < N; i++) {
                current = current with { Price = i };
            }
            return current;
        }

        [Benchmark]
        public ProductRecordStruct MutateCopy_RecordStruct() {
            var current = _sampleRecordStruct;
            for (int i = 0; i < N; i++) {
                current = current with { Price = i };
            }
            return current;
        }
    }
}