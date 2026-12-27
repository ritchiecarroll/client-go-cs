namespace go.github.com.emicklei.go_restful.v3;

using strings = strings_package;
using go.net;

partial class restful_package {

internal static void OPTIONSFilter⁔(/*this*/ ж<Container> Ꮡc, ж<Request> Ꮡreq, ж<Response> resp, ж<FilterChain> chain) {
    ref var req = ref Ꮡreq.DerefOrNull();

    if ("OPTIONS"u8 != req.ΔRequest.Method) {
        chain.ProcessFilter(Ꮡreq, resp);
        return;
    }

    @string archs = req.ΔRequest.Header.Get(HEADER_AccessControlRequestHeaders);
    @string methods = strings.Join(Ꮡc.computeAllowedMethods(Ꮡreq), ",");
    @string origin = req.ΔRequest.Header.Get(HEADER_Origin);

    resp.AddHeader(HEADER_Allow, methods);
    resp.AddHeader(HEADER_AccessControlAllowOrigin, origin);
    resp.AddHeader(HEADER_AccessControlAllowHeaders, archs);
    resp.AddHeader(HEADER_AccessControlAllowMethods, methods);
}

public static FilterFunction OPTIONSFilter() {
    return DefaultContainer.OPTIONSFilter;
}

} // end restful_package
