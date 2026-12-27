namespace go.github.com.emicklei.go_restful.v3;

using go.net;
using http = go.net.http_package;

partial class restful_package {

partial struct FilterChain {
    public slice<FilterFunction> Filters;
    public nint Index;
    public RouteFunction Target;
    public slice<ж<Parameter>> ParameterDocs;
    public @string Operation;
}

internal static partial void ProcessFilter⁔(/*this*/ ж<FilterChain> Ꮡf, ж<Request> request, ж<Response> response) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (f.Index < len(f.Filters)) {
        f.Index++;
        f.Filters[f.Index - 1](request, response, Ꮡf);
    } else {
        f.Target(request, response);
    }
}

public delegate void FilterFunction(ж<Request> _Δp0, ж<Response> _Δp1, ж<FilterChain> _Δp2);

public static void NoBrowserCacheFilter(ж<Request> req, ж<Response> Ꮡresp, ж<FilterChain> chain) {
    ref var resp = ref Ꮡresp.DerefOrNull();

    resp.ResponseWriter.Header().Set("Cache-Control", "no-cache, no-store, must-revalidate");
    resp.ResponseWriter.Header().Set("Pragma", "no-cache");
    resp.ResponseWriter.Header().Set("Expires", "0");
    chain.ProcessFilter(req, Ꮡresp);
}

} // end restful_package
