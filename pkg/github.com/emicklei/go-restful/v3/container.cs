namespace go.github.com.emicklei.go_restful.v3;

using bytes = bytes_package;
using errors = errors_package;
using fmt = fmt_package;
using http = go.net.http_package;
using os = os_package;
using runtime = runtime_package;
using strings = strings_package;
using sync = sync_package;
using log = go.github.com.emicklei.go_restful.v3.log_package;
using go.github.com.emicklei.go_restful.v3;
using go.net;

partial class restful_package {

partial struct Container {
    internal sync.RWMutex webServicesLock;
    internal slice<ж<WebService>> webServices;
    public ж<http.ServeMux> ServeMux;
    internal bool isRegisteredOnRoot;
    internal slice<FilterFunction> containerFilters;
    internal bool doNotRecover;
    internal RecoverHandleFunction recoverHandleFunc;
    internal ServiceErrorHandleFunction serviceErrorHandleFunc;
    internal RouteSelector router;
    internal bool contentEncodingEnabled;
}

public static ж<Container> NewContainer() {
    return Ꮡ(new Container(
        webServices: [],
        ServeMux: http.NewServeMux(),
        isRegisteredOnRoot: false,
        containerFilters: [],
        doNotRecover: true,
        recoverHandleFunc: new RecoverHandleFunction(logStackOnRecover),
        serviceErrorHandleFunc: new ServiceErrorHandleFunction(writeServiceError),
        router: new CurlyRouter(),
        contentEncodingEnabled: false));
}

public delegate void RecoverHandleFunction(any _Δp0, http.ResponseWriter _Δp1);

internal static void RecoverHandler⁔(/*this*/ ref Container c, RecoverHandleFunction handler) {
    c.recoverHandleFunc = handler;
}

public delegate void ServiceErrorHandleFunction(ServiceError _Δp0, ж<Request> _Δp1, ж<Response> _Δp2);

internal static void ServiceErrorHandler⁔(/*this*/ ref Container c, ServiceErrorHandleFunction handler) {
    c.serviceErrorHandleFunc = handler;
}

internal static void DoNotRecover⁔(/*this*/ ref Container c, bool doNot) {
    c.doNotRecover = doNot;
}

internal static void Router⁔(/*this*/ ref Container c, RouteSelector aRouter) {
    c.router = aRouter;
}

internal static void EnableContentEncoding⁔(/*this*/ ref Container c, bool enabled) {
    c.contentEncodingEnabled = enabled;
}

internal static ж<Container> Add⁔(/*this*/ ж<Container> Ꮡc, ж<WebService> Ꮡservice) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();
    ref var service = ref Ꮡservice.DerefOrNull();

    Ꮡc.ᏑwebServicesLock.Lock();
    defer(Ꮡc.ᏑwebServicesLock.Unlock, ref ᒐ);

    if (len(service.rootPath) == 0) {
        Ꮡservice.Path("/");
    }

    foreach (var (_, each) in range(c.webServices)) {
        if (each.RootPath() == service.RootPath()) {
            log.Printf("WebService with duplicate root path detected:['%v']", each.OrTypedNil());
            os.Exit(1);
        }
    }

    if (!c.isRegisteredOnRoot) {
        c.isRegisteredOnRoot = Ꮡc.addHandler(Ꮡservice, c.ServeMux);
    }
    c.webServices = append(c.webServices, Ꮡservice);
    return Ꮡc;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static bool addHandler⁔(/*this*/ ж<Container> Ꮡc, ж<WebService> Ꮡservice, ж<http.ServeMux> serveMux) {
    ref var c = ref Ꮡc.DerefOrNull();
    ref var service = ref Ꮡservice.DerefOrNull();

    @string pattern = fixedPrefixPath(service.RootPath());
    if ("/"u8 == pattern || ""u8 == pattern) {
        serveMux.HandleFunc("/", Ꮡc.dispatch);
        return true;
    }
    var alreadyMapped = false;
    foreach (var (_, each) in range(c.webServices)) {
        if (each.RootPath() == service.RootPath()) {
            alreadyMapped = true;
            break;
        }
    }
    if (!alreadyMapped) {
        serveMux.HandleFunc(pattern, Ꮡc.dispatch);
        if (!strings.HasSuffix(pattern, "/")) {
            serveMux.HandleFunc(pattern + "/"u8, Ꮡc.dispatch);
        }
    }
    return false;
}

internal static error Remove⁔(/*this*/ ж<Container> Ꮡc, ж<WebService> Ꮡws) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();
    ref var ws = ref Ꮡws.DerefOrNull();

    if (c.ServeMux == http.DefaultServeMux) {
        @string errMsg = fmt.Sprintf("cannot remove a WebService from a Container using the DefaultServeMux: ['%v']"u8, Ꮡws.OrTypedNil());
        log.Print(errMsg);
        return errors.New(errMsg);
    }
    Ꮡc.ᏑwebServicesLock.Lock();
    /* defer c.webServicesLock.Unlock() */ ᒐd1 = true;
    var newServeMux = http.NewServeMux();
    var newServices = slice<ж<WebService>>([]);
    var newIsRegisteredOnRoot = false;
    foreach (var (_, each) in range(c.webServices)) {
        if (each.rootPath != ws.rootPath) {
            if (!newIsRegisteredOnRoot) {
                newIsRegisteredOnRoot = Ꮡc.addHandler(each, newServeMux);
            }
            newServices = append(newServices, each);
        }
    }
    (c.webServices, c.ServeMux, c.isRegisteredOnRoot) = (newServices, newServeMux, newIsRegisteredOnRoot);
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.ᏑwebServicesLock.Unlock(); ᒐ.Run(); } }

internal static partial void logStackOnRecover(any panicReason, http.ResponseWriter httpWriter) {
    ref var buffer = ref heap(new bytes.Buffer(), out var Ꮡbuffer);
    buffer.WriteString(fmt.Sprintf("recover from panic situation: - %v\r\n"u8, panicReason));
    for (nint i = 2; ; i += 1) {
        var (_, @file, line, ok) = runtime.Caller(i);
        if (!ok) {
            break;
        }
        buffer.WriteString(fmt.Sprintf("    %s:%d\r\n"u8, @file, line));
    }
    log.Print(Ꮡbuffer.String());
    httpWriter.WriteHeader(http.StatusInternalServerError);
    httpWriter.Write(buffer.Bytes());
}

internal static void writeServiceError(ServiceError err, ж<Request> req, ж<Response> Ꮡresp) {
    ref var resp = ref Ꮡresp.DerefOrNull();

    foreach (var (header, values) in err.Header) {
        foreach (var (_, value) in range(values)) {
            resp.ResponseWriter.Header().Add(header, value);
        }
    }
    resp.WriteErrorString(err.Code, err.Message);
}

internal static void Dispatch⁔(/*this*/ ж<Container> Ꮡc, http.ResponseWriter httpWriter, ж<http.Request> httpRequest) {
    if (httpWriter == nil) {
        throw panic("httpWriter cannot be nil");
    }
    if (httpRequest == nil) {
        throw panic("httpRequest cannot be nil");
    }
    Ꮡc.dispatch(httpWriter, httpRequest);
}

internal static void dispatch⁔(/*this*/ ж<Container> Ꮡc, http.ResponseWriter httpWriter, ж<http.Request> ᏑhttpRequest) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();
    ref var httpRequest = ref ᏑhttpRequest.DerefOrNull();

    ref var writer = ref heap<http.ResponseWriter>(httpWriter, out var Ꮡwriter);

    defer([GoFunc("(*Container).dispatch.func1")] () => {
        var (compressWriter, ok) = Ꮡwriter.ValueSlot._<ж<CompressingResponseWriter>>(ᐧ); if (ok) {
            compressWriter.Close();
        }
    }, ref ᒐ);

    if (!c.doNotRecover) {
        defer([GoFunc("(*Container).dispatch.func2")] () => {
            var r = recover(); if (r != nil) {
                Ꮡc.Value.recoverHandleFunc(r, Ꮡwriter.ValueSlot);
                return;
            }
        }, ref ᒐ);
    }

    ref var webService = ref heap<ж<WebService>>(out var ᏑwebService);
    ref var route = ref heap<ж<Route>>(out var Ꮡroute);
    ref var err = ref heap<error>(out var Ꮡerr);
    func([GoFunc("(*Container).dispatch.func3")] () => { GoFrame ᒐ = default; try {
        Ꮡc.ᏑwebServicesLock.RLock();
        defer(Ꮡc.ᏑwebServicesLock.RUnlock, ref ᒐ);
        (ᏑwebService.ValueSlot, Ꮡroute.ValueSlot, Ꮡerr.ValueSlot) = Ꮡc.Value.router.SelectRoute(
            Ꮡc.Value.webServices,
            ᏑhttpRequest);
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } })();
    if (err != nil) {
        ref var chain = ref heap<FilterChain>(new FilterChain(Filters: c.containerFilters, Target: [GoFunc("(*Container).dispatch.func4")] (ж<Request> req, ж<Response> resp) => {
            switch (Ꮡerr.ValueSlot.type()) {
            case ServiceError: {
                var ser = Ꮡerr.ValueSlot._<ServiceError>();
                Ꮡc.Value.serviceErrorHandleFunc(ser, req, resp);
                break;
            }}

        }
        ), out var Ꮡchain);
        Ꮡchain.ProcessFilter(NewRequest(ᏑhttpRequest), NewResponse(writer));
        return;
    }

    var (_, isCompressing) = httpWriter._<ж<CompressingResponseWriter>>(ᐧ); if (!isCompressing) {
        var contentEncodingEnabled = c.contentEncodingEnabled;
        if (route != nil && route.contentEncodingEnabled != nil) {
            contentEncodingEnabled = route.contentEncodingEnabled.Value;
        }
        if (contentEncodingEnabled) {
            var (doCompress, encoding) = wantsCompressedResponse(ref (ᏑhttpRequest).DerefOrNull(), httpWriter);
            if (doCompress) {
                error errΔ1 = default;
                var (ᴛ2, ᴛ3) = NewCompressingResponseWriter(httpWriter, encoding);
                (writer, errΔ1) = (new CompressingResponseWriterжResponseWriter(ᴛ2), ᴛ3);
                if (errΔ1 != nil) {
                    log.Print("unable to install compressor: ", errΔ1);
                    httpWriter.WriteHeader(http.StatusInternalServerError);
                    return;
                }
            }
        }
    }

    var (pathProcessor, routerProcessesPath) = c.router._<PathProcessor>(ᐧ);
    if (!routerProcessesPath) {
        pathProcessor = new defaultPathProcessor();
    }
    var pathParams = pathProcessor.ExtractParameters(route, webService, httpRequest.URL.Path);
    var (wrappedRequest, wrappedResponse) = route.wrapRequestResponse(writer, ᏑhttpRequest, pathParams);
    nint size = len(c.containerFilters) + len(webService.filters) + len(route.Filters); if (size > 0) {
        var allFilters = new slice<FilterFunction>(0, size);
        allFilters = appendꓸꓸꓸ(allFilters, c.containerFilters);
        allFilters = appendꓸꓸꓸ(allFilters, webService.filters);
        allFilters = appendꓸꓸꓸ(allFilters, route.Filters);
        ref var chain = ref heap<FilterChain>(new FilterChain(
            Filters: allFilters,
            Target: route.Function,
            ParameterDocs: route.ParameterDocs,
            Operation: route.Operation
        ), out var Ꮡchain);
        Ꮡchain.ProcessFilter(wrappedRequest, wrappedResponse);
    } else {
        route.Function(wrappedRequest, wrappedResponse);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static @string fixedPrefixPath(@string pathspec) {
    nint varBegin = strings.Index(pathspec, "{");
    if (-1 == varBegin) {
        return pathspec;
    }
    return pathspec.slice(0, varBegin);
}

internal static void ServeHTTP⁔(/*this*/ ж<Container> Ꮡc, http.ResponseWriter httpWriter, ж<http.Request> httpRequest) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    if (!c.contentEncodingEnabled) {
        c.ServeMux.ServeHTTP(httpWriter, httpRequest);
        return;
    }

    if (httpWriter._<ж<CompressingResponseWriter>>(out _)) {
        c.ServeMux.ServeHTTP(httpWriter, httpRequest);
        return;
    }

    ref var writer = ref heap<http.ResponseWriter>(httpWriter, out var Ꮡwriter);
    defer([GoFunc("(*Container).ServeHTTP.func1")] () => {
        var (compressWriter, ok) = Ꮡwriter.ValueSlot._<ж<CompressingResponseWriter>>(ᐧ); if (ok) {
            compressWriter.Close();
        }
    }, ref ᒐ);

    var (doCompress, encoding) = wantsCompressedResponse(ref (httpRequest).DerefOrNull(), httpWriter);
    if (doCompress) {
        error err = default;
        var (ᴛ4, ᴛ5) = NewCompressingResponseWriter(httpWriter, encoding);
        (writer, err) = (new CompressingResponseWriterжResponseWriter(ᴛ4), ᴛ5);
        if (err != nil) {
            log.Print("unable to install compressor: ", err);
            httpWriter.WriteHeader(http.StatusInternalServerError);
            return;
        }
    }

    c.ServeMux.ServeHTTP(writer, httpRequest);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial void Handle⁔(/*this*/ ж<Container> Ꮡc, @string pattern, http.Handler handler) {
    ref var c = ref Ꮡc.DerefOrNull();

    c.ServeMux.Handle(pattern, new http_HandlerFuncᴠHandler(new http.HandlerFunc([GoFunc("(*Container).Handle.func1")] (http.ResponseWriter httpWriter, ж<http.Request> httpRequest) => { GoFrame ᒐ = default; try {
        if (httpWriter._<ж<CompressingResponseWriter>>(out _)) {
            handler.ServeHTTP(httpWriter, httpRequest);
            return;
        }

        ref var writer = ref heap<http.ResponseWriter>(httpWriter, out var Ꮡwriter);

        defer([GoFunc("(*Container).Handle.func1.1")] () => {
            var (compressWriter, ok) = Ꮡwriter.ValueSlot._<ж<CompressingResponseWriter>>(ᐧ); if (ok) {
                compressWriter.Close();
            }
        }, ref ᒐ);

        if (Ꮡc.Value.contentEncodingEnabled) {
            var (doCompress, encoding) = wantsCompressedResponse(ref (httpRequest).DerefOrNull(), httpWriter);
            if (doCompress) {
                error err = default;
                var (ᴛ6, ᴛ7) = NewCompressingResponseWriter(httpWriter, encoding);
                (Ꮡwriter.ValueSlot, err) = (new CompressingResponseWriterжResponseWriter(ᴛ6), ᴛ7);
                if (err != nil) {
                    log.Print("unable to install compressor: ", err);
                    httpWriter.WriteHeader(http.StatusInternalServerError);
                    return;
                }
            }
        }

        handler.ServeHTTP(Ꮡwriter.ValueSlot, httpRequest);
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } })));
}

internal static void HandleWithFilter⁔(/*this*/ ж<Container> Ꮡc, @string pattern, http.Handler handler) {
    var f = [GoFunc("(*Container).HandleWithFilter.func1")] (http.ResponseWriter httpResponse, ж<http.Request> httpRequest) => {
        if (len(Ꮡc.Value.containerFilters) == 0) {
            handler.ServeHTTP(httpResponse, httpRequest);
            return;
        }

        ref var chain = ref heap<FilterChain>(new FilterChain(Filters: Ꮡc.Value.containerFilters, Target: [GoFunc("(*Container).HandleWithFilter.func1.1")] (ж<Request> req, ж<Response> resp) => {
            handler.ServeHTTP(new ResponseжResponseWriter(resp), req.ΔRequest);
        }
        ), out var Ꮡchain);
        Ꮡchain.ProcessFilter(NewRequest(httpRequest), NewResponse(httpResponse));
    };

    Ꮡc.Handle(pattern, new http_HandlerFuncᴠHandler((f is {} fnᴛ1 ? new http.HandlerFunc(fnᴛ1) : null)));
}

internal static void Filter⁔(/*this*/ ref Container c, FilterFunction filter) {
    c.containerFilters = append(c.containerFilters, filter);
}

internal static slice<ж<WebService>> RegisteredWebServices⁔(/*this*/ ж<Container> Ꮡc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.ᏑwebServicesLock.RLock();
    /* defer c.webServicesLock.RUnlock() */ ᒐd1 = true;
    var result = new slice<ж<WebService>>(len(c.webServices));
    foreach (var ix in range(len(c.webServices))) {
        result[ix] = c.webServices[ix];
    }
    return result;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.ᏑwebServicesLock.RUnlock(); ᒐ.Run(); } }

internal static slice<@string> computeAllowedMethods⁔(/*this*/ ж<Container> Ꮡc, ж<Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    var methods = slice<@string>([]);
    @string requestPath = req.ΔRequest.URL.Path;
    foreach (var (_, ws) in range(Ꮡc.RegisteredWebServices())) {
        var matches = ws.pathExpr.Matcher.FindStringSubmatch(requestPath);
        if (matches != nil) {
            @string finalMatch = matches[len(matches) - 1];
            foreach (var (_, rt) in range(ws.Routes())) {
                var matchesΔ1 = rt.pathExpr.Matcher.FindStringSubmatch(finalMatch);
                if (matchesΔ1 != nil) {
                    @string lastMatch = matchesΔ1[len(matchesΔ1) - 1];
                    if (lastMatch == ""u8 || lastMatch == "/"u8) {
                        methods = append(methods, rt.Method);
                    }
                }
            }
        }
    }
    return methods;
}

internal static (ж<Request>, ж<Response>) newBasicRequestResponse(http.ResponseWriter httpWriter, ж<http.Request> ᏑhttpRequest) {
    ref var httpRequest = ref ᏑhttpRequest.DerefOrNull();

    var resp = NewResponse(httpWriter);
    resp.requestAccept = httpRequest.Header.Get(HEADER_Accept);
    return (NewRequest(ᏑhttpRequest), resp);
}

} // end restful_package
