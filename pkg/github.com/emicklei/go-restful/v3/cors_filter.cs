namespace go.github.com.emicklei.go_restful.v3;

using regexp = regexp_package;
using strconv = strconv_package;
using strings = strings_package;
using go.github.com.emicklei.go_restful.v3;
using go.net;

partial class restful_package {

partial struct CrossOriginResourceSharing {
    public slice<@string> ExposeHeaders;
    public slice<@string> AllowedHeaders;
    public slice<@string> AllowedDomains;
    public Func<@string, bool> AllowedDomainFunc;
    public slice<@string> AllowedMethods;
    public nint MaxAge;
    public bool CookiesAllowed;
    public ж<Container> Container;
    internal slice<ж<regexp.Regexp>> allowedOriginPatterns;
}

internal static partial void Filter⁔(/*this*/ CrossOriginResourceSharing cʗp, ж<Request> Ꮡreq, ж<Response> resp, ж<FilterChain> chain) {
    ref var req = ref Ꮡreq.DerefOrNull();
    ref var c = ref heap(cʗp, out var Ꮡc);

    @string origin = req.ΔRequest.Header.Get(HEADER_Origin);
    if (len(origin) == 0) {
        if (trace) {
            traceLogger.Print("no Http header Origin set");
        }
        chain.ProcessFilter(Ꮡreq, resp);
        return;
    }
    if (!c.isOriginAllowed(origin)) {
        if (trace) {
            traceLogger.Printf("HTTP Origin:%s is not part of %v, neither matches any part of %v", origin, c.AllowedDomains, c.allowedOriginPatterns);
        }
        chain.ProcessFilter(Ꮡreq, resp);
        return;
    }
    if (req.ΔRequest.Method != "OPTIONS"u8) {
        c.doActualRequest(Ꮡreq, resp);
        chain.ProcessFilter(Ꮡreq, resp);
        return;
    }
    @string acrm = req.ΔRequest.Header.Get(HEADER_AccessControlRequestMethod); if (acrm != ""u8) {
        Ꮡc.doPreflightRequest(Ꮡreq, resp);
    } else {
        c.doActualRequest(Ꮡreq, resp);
        chain.ProcessFilter(Ꮡreq, resp);
        return;
    }
}

internal static void doActualRequest⁔(/*this*/ CrossOriginResourceSharing c, ж<Request> req, ж<Response> resp) {
    c.setOptionsHeaders(req, resp);
}

internal static void doPreflightRequest⁔(/*this*/ ж<CrossOriginResourceSharing> Ꮡc, ж<Request> Ꮡreq, ж<Response> resp) {
    ref var c = ref Ꮡc.DerefOrNull();
    ref var req = ref Ꮡreq.DerefOrNull();

    if (len(c.AllowedMethods) == 0) {
        if (c.Container == nil) {
            c.AllowedMethods = DefaultContainer.computeAllowedMethods(Ꮡreq);
        } else {
            c.AllowedMethods = c.Container.computeAllowedMethods(Ꮡreq);
        }
    }

    @string acrm = req.ΔRequest.Header.Get(HEADER_AccessControlRequestMethod);
    if (!Ꮡc.isValidAccessControlRequestMethod(acrm, c.AllowedMethods)) {
        if (trace) {
            traceLogger.Printf("Http header %s:%s is not in %v",
                HEADER_AccessControlRequestMethod,
                acrm,
                c.AllowedMethods);
        }
        return;
    }
    @string acrhs = req.ΔRequest.Header.Get(HEADER_AccessControlRequestHeaders);
    if (len(acrhs) > 0) {
        foreach (var (_, each) in range(strings.Split(acrhs, ","))) {
            if (!Ꮡc.isValidAccessControlRequestHeader(strings.Trim(each, " "))) {
                if (trace) {
                    traceLogger.Printf("Http header %s:%s is not in %v",
                        HEADER_AccessControlRequestHeaders,
                        acrhs,
                        c.AllowedHeaders);
                }
                return;
            }
        }
    }
    resp.AddHeader(HEADER_AccessControlAllowMethods, strings.Join(c.AllowedMethods, ","));
    resp.AddHeader(HEADER_AccessControlAllowHeaders, acrhs);
    Ꮡc.setOptionsHeaders(Ꮡreq, resp);
}

internal static void setOptionsHeaders⁔(/*this*/ CrossOriginResourceSharing c, ж<Request> req, ж<Response> resp) {
    c.checkAndSetExposeHeaders(resp);
    c.setAllowOriginHeader(req, resp);
    c.checkAndSetAllowCredentials(resp);
    if (c.MaxAge > 0) {
        resp.AddHeader(HEADER_AccessControlMaxAge, strconv.Itoa(c.MaxAge));
    }
}

internal static bool isOriginAllowed⁔(/*this*/ CrossOriginResourceSharing c, @string origin) {
    if (len(origin) == 0) {
        return false;
    }
    @string lowerOrigin = strings.ToLower(origin);
    if (len(c.AllowedDomains) == 0) {
        if (c.AllowedDomainFunc != nil) {
            return c.AllowedDomainFunc(lowerOrigin);
        }
        return true;
    }

    foreach (var (_, domain) in range(c.AllowedDomains)) {
        if (domain == ".*"u8 || strings.ToLower(domain) == lowerOrigin) {
            return true;
        }
    }
    if (c.AllowedDomainFunc != nil) {
        return c.AllowedDomainFunc(origin);
    }
    return false;
}

internal static void setAllowOriginHeader⁔(/*this*/ CrossOriginResourceSharing c, ж<Request> Ꮡreq, ж<Response> resp) {
    ref var req = ref Ꮡreq.DerefOrNull();

    @string origin = req.ΔRequest.Header.Get(HEADER_Origin);
    if (c.isOriginAllowed(origin)) {
        resp.AddHeader(HEADER_AccessControlAllowOrigin, origin);
    }
}

internal static void checkAndSetExposeHeaders⁔(/*this*/ CrossOriginResourceSharing c, ж<Response> resp) {
    if (len(c.ExposeHeaders) > 0) {
        resp.AddHeader(HEADER_AccessControlExposeHeaders, strings.Join(c.ExposeHeaders, ","));
    }
}

internal static void checkAndSetAllowCredentials⁔(/*this*/ CrossOriginResourceSharing c, ж<Response> resp) {
    if (c.CookiesAllowed) {
        resp.AddHeader(HEADER_AccessControlAllowCredentials, "true");
    }
}

internal static bool isValidAccessControlRequestMethod⁔(/*this*/ CrossOriginResourceSharing c, @string method, slice<@string> allowedMethods) {
    foreach (var (_, each) in range(allowedMethods)) {
        if (each == method) {
            return true;
        }
    }
    return false;
}

internal static bool isValidAccessControlRequestHeader⁔(/*this*/ CrossOriginResourceSharing c, @string header) {
    foreach (var (_, each) in range(c.AllowedHeaders)) {
        if (strings.ToLower(each) == strings.ToLower(header)) {
            return true;
        }
        if (each == "*"u8) {
            return true;
        }
    }
    return false;
}

} // end restful_package
