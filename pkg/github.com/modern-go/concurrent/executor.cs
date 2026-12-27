namespace go.github.com.modern_go;

using context = context_package;

partial class concurrent_package {

partial interface Executor {
    void Go(Action<context.Context> handler);
}

} // end concurrent_package
