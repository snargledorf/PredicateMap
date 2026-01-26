using BenchmarkDotNet.Running;
using PredicateMap.Benchmarks;

BenchmarkRunner.Run<PredicateMapBenchmarks>();
BenchmarkRunner.Run<ExactMatchBenchmarks>();