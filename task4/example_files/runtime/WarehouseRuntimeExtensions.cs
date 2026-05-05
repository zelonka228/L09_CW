using Task1.Generated;

namespace Task4.ExampleFiles.Runtime;

public static class WarehouseRuntimeExtensions
{
    public static bool CanHandle(string state, string @event) =>
        GeneratedWarehouseRuntime.TransitionMap.ContainsKey((state, @event));

    public static string TryNextOrCurrent(string state, string @event) =>
        CanHandle(state, @event) ? GeneratedWarehouseRuntime.Next(state, @event) : state;
}
