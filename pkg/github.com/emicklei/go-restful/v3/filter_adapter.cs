namespace go.github.com.emicklei.go_restful.v3;

using http = go.net.http_package;
using go.net;

partial class restful_package {

public delegate http.Handler HttpMiddlewareHandler(http.Handler _);

public static FilterFunction HttpMiddlewareHandlerToFilter(HttpMiddlewareHandler middleware) {
    return [GoFunc("HttpMiddlewareHandlerToFilter.func1")] (ж<Request> req, ж<Response> resp, ж<FilterChain> chain) => {
        var next = new http.HandlerFunc([GoFunc("HttpMiddlewareHandlerToFilter.func1.1")] (http.ResponseWriter rw, ж<http.Request> r) => {
            req.ΔRequest = r;
            resp.ResponseWriter = rw;
            chain.ProcessFilter(req, resp);
        });

        middleware(new http_HandlerFuncᴠHandler(next)).ServeHTTP(resp.ResponseWriter, req.ΔRequest);
    };
}

} // end restful_package
