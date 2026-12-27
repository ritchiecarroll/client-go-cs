namespace go.github.com.emicklei.go_restful.v3;

using errors = errors_package;
using fmt = fmt_package;
using http = go.net.http_package;
using sort = sort_package;
using strings = strings_package;
using go.github.com.emicklei.go_restful.v3;
using go.net;

partial class restful_package {

partial struct RouterJSR311 {
}

internal static (ж<WebService> selectedService, ж<Route> selectedRoute, error err) SelectRoute⁔(/*this*/ RouterJSR311 r, slice<ж<WebService>> webServices, ж<http.Request> ᏑhttpRequest) {
    error err = default;
    ref var httpRequest = ref ᏑhttpRequest.DerefOrNull();

    (var dispatcher, var finalMatch, err) = r.detectDispatcher(httpRequest.URL.Path, webServices);
    if (err != nil) {
        return (default, default, NewError(http.StatusNotFound, ""));
    }
    var routes = r.selectRoutes(dispatcher, finalMatch);
    if (len(routes) == 0) {
        return (dispatcher, default, NewError(http.StatusNotFound, "404: Page Not Found"));
    }

    var (route, ok) = r.detectRoute(routes, ᏑhttpRequest);
    return (dispatcher, route, ok);
}

internal static map<@string, @string> ExtractParameters⁔(/*this*/ RouterJSR311 r, ж<Route> Ꮡroute, ж<WebService> ᏑwebService, @string urlPath) {
    ref var route = ref Ꮡroute.DerefOrNull();
    ref var webService = ref ᏑwebService.DerefOrNull();

    var webServiceExpr = webService.pathExpr;
    var webServiceMatches = webServiceExpr.Matcher.FindStringSubmatch(urlPath);
    var pathParameters = r.extractParams(webServiceExpr, webServiceMatches);
    var routeExpr = route.pathExpr;
    var routeMatches = routeExpr.Matcher.FindStringSubmatch(webServiceMatches[len(webServiceMatches) - 1]);
    var routeParams = r.extractParams(routeExpr, routeMatches);
    foreach (var (key, value) in routeParams) {
        pathParameters[key] = value;
    }
    return pathParameters;
}

internal static map<@string, @string> extractParams⁔(/*this*/ RouterJSR311 _, ж<pathExpression> ᏑpathExpr, slice<@string> matches) {
    ref var pathExpr = ref ᏑpathExpr.DerefOrNull();

    var @params = new map<@string, @string>{};
    for (nint i = 1; i < len(matches); i++) {
        if (len(pathExpr.VarNames) >= i) {
            @params[pathExpr.VarNames[i - 1]] = matches[i];
        }
    }
    return @params;
}

internal static (ж<Route>, error) detectRoute⁔(/*this*/ RouterJSR311 r, slice<Route> routes, ж<http.Request> ᏑhttpRequest) {
    ref var httpRequest = ref ᏑhttpRequest.DerefOrNull();

    var candidates = new slice<ж<Route>>(0, 8);
    foreach (var (i, each) in range(routes)) {
        var ok = true;
        foreach (var (_, fn) in range(each.If)) {
            if (!fn(ᏑhttpRequest)) {
                ok = false;
                break;
            }
        }
        if (ok) {
            candidates = append(candidates, Ꮡ(routes, i));
        }
    }
    if (len(candidates) == 0) {
        if (trace) {
            traceLogger.Printf("no Route found (from %d) that passes conditional checks", len(routes));
        }
        return (default, NewError(http.StatusNotFound, "404: Not Found"));
    }

    var previous = candidates;
    candidates = candidates[..0];
    foreach (var (_, each) in range(previous)) {
        if (httpRequest.Method == each.Method) {
            candidates = append(candidates, each);
        }
    }
    if (len(candidates) == 0) {
        if (trace) {
            traceLogger.Printf("no Route found (in %d routes) that matches HTTP method %s\n", len(previous), httpRequest.Method);
        }
        var allowed = slice<@string>([]);
allowedLoop:
        foreach (var (_, candidate) in range(previous)) {
            foreach (var (_, method) in range(allowed)) {
                if (method == candidate.Method) {
                    goto continue_allowedLoop;
                }
            }
            allowed = append(allowed, candidate.Method);
continue_allowedLoop:;
        }
break_allowedLoop:;
        var header = new http.Header(new map<@string, slice<@string>>{["Allow"] = slice<@string>([strings.Join(allowed, ", ")])});
        return (default, NewErrorWithHeader(http.StatusMethodNotAllowed, "405: Method Not Allowed", header));
    }

    @string contentType = httpRequest.Header.Get(HEADER_ContentType);
    previous = candidates;
    candidates = candidates[..0];
    foreach (var (_, each) in range(previous)) {
        if (each.matchesContentType(contentType)) {
            candidates = append(candidates, each);
        }
    }
    if (len(candidates) == 0) {
        if (trace) {
            traceLogger.Printf("no Route found (from %d) that matches HTTP Content-Type: %s\n", len(previous), contentType);
        }
        return (default, NewError(http.StatusUnsupportedMediaType, "415: Unsupported Media Type"));
    }

    previous = candidates;
    candidates = candidates[..0];
    @string accept = httpRequest.Header.Get(HEADER_Accept);
    if (len(accept) == 0) {
        accept = "*/*";
    }
    foreach (var (_, each) in range(previous)) {
        if (each.matchesAccept(accept)) {
            candidates = append(candidates, each);
        }
    }
    if (len(candidates) == 0) {
        if (trace) {
            traceLogger.Printf("no Route found (from %d) that matches HTTP Accept: %s\n", len(previous), accept);
        }
        var available = slice<@string>([]);
        foreach (var (_, candidate) in range(previous)) {
            available = appendꓸꓸꓸ(available, candidate.Produces);
        }
        return (default, NewError(
            http.StatusNotAcceptable,
            fmt.Sprintf("406: Not Acceptable\n\nAvailable representations: %s"u8, strings.Join(available, ", "))));
    }
    return (candidates[0], default);
}

internal static ж<Route> bestMatchByMedia⁔(/*this*/ RouterJSR311 r, slice<Route> routes, @string contentType, @string accept) {
    return Ꮡ(routes, 0);
}

internal static slice<Route> selectRoutes⁔(/*this*/ RouterJSR311 r, ж<WebService> Ꮡdispatcher, @string pathRemainder) {
    ref var dispatcher = ref Ꮡdispatcher.DerefOrNull();

    var filtered = Ꮡ(new sortableRouteCandidates());
    foreach (var (_, each) in range(Ꮡdispatcher.Routes())) {
        var pathExpr = each.pathExpr;
        var matches = pathExpr.Matcher.FindStringSubmatch(pathRemainder);
        if (matches != nil) {
            @string lastMatch = matches[len(matches) - 1];
            if (len(lastMatch) == 0 || lastMatch == "/"u8) {
                filtered.candidates = append(filtered.candidates,
                    new routeCandidate(each, len(matches) - 1, pathExpr.LiteralCount, pathExpr.VarCount));
            }
        }
    }
    if (len(filtered.candidates) == 0) {
        if (trace) {
            traceLogger.Printf("WebService on path %s has no routes that match URL path remainder:%s\n", dispatcher.rootPath, pathRemainder);
        }
        return [];
    }
    sort.Sort(sort.Reverse(new sortableRouteCandidatesжInterface(filtered)));

    var matchingRoutes = slice<Route>([filtered.candidates[0].route]);
    for (nint c = 1; c < len(filtered.candidates); c++) {
        var each = filtered.candidates[c];
        if (each.route.pathExpr.Matcher.MatchString(pathRemainder)) {
            matchingRoutes = append(matchingRoutes, each.route);
        }
    }
    return matchingRoutes;
}

internal static (ж<WebService>, @string, error) detectDispatcher⁔(/*this*/ RouterJSR311 r, @string requestPath, slice<ж<WebService>> dispatchers) {
    var filtered = Ꮡ(new sortableDispatcherCandidates());
    foreach (var (_, each) in range(dispatchers)) {
        var matches = each.pathExpr.Matcher.FindStringSubmatch(requestPath);
        if (matches != nil) {
            filtered.candidates = append(filtered.candidates,
                new dispatcherCandidate(each, matches[len(matches) - 1], len(matches), each.pathExpr.LiteralCount, each.pathExpr.VarCount));
        }
    }
    if (len(filtered.candidates) == 0) {
        if (trace) {
            traceLogger.Printf("no WebService was found to match URL path:%s\n", requestPath);
        }
        return (default, "", errors.New("not found"));
    }
    sort.Sort(sort.Reverse(new sortableDispatcherCandidatesжInterface(filtered)));
    return (filtered.candidates[0].dispatcher, filtered.candidates[0].finalMatch, default);
}

partial struct routeCandidate {
    internal Route route;
    internal nint matchesCount;
    internal nint literalCount;
    internal nint nonDefaultCount;
}

internal static @string expressionToMatch⁔(/*this*/ routeCandidate r) {
    return r.route.pathExpr.Source;
}

internal static @string String⁔(/*this*/ routeCandidate r) {
    return fmt.Sprintf("(m=%d,l=%d,n=%d)"u8, r.matchesCount, r.literalCount, r.nonDefaultCount);
}

partial struct sortableRouteCandidates {
    internal slice<routeCandidate> candidates;
}

internal static nint Len⁔(/*this*/ ref sortableRouteCandidates rcs) {
    return len(rcs.candidates);
}
internal static void Swap⁔(/*this*/ ref sortableRouteCandidates rcs, nint i, nint j) {
    (rcs.candidates[i], rcs.candidates[j]) = (rcs.candidates[j], rcs.candidates[i]);
}
internal static bool Less⁔(/*this*/ ref sortableRouteCandidates rcs, nint i, nint j) {
    var ci = rcs.candidates[i];
    var cj = rcs.candidates[j];
    if (ci.literalCount < cj.literalCount) {
        return true;
    }
    if (ci.literalCount > cj.literalCount) {
        return false;
    }
    if (ci.matchesCount < cj.matchesCount) {
        return true;
    }
    if (ci.matchesCount > cj.matchesCount) {
        return false;
    }
    if (ci.nonDefaultCount < cj.nonDefaultCount) {
        return true;
    }
    if (ci.nonDefaultCount > cj.nonDefaultCount) {
        return false;
    }
    return ci.route.Path < cj.route.Path;
}

partial struct dispatcherCandidate {
    internal ж<WebService> dispatcher;
    internal @string finalMatch;
    internal nint matchesCount;
    internal nint literalCount;
    internal nint nonDefaultCount;
}
partial struct sortableDispatcherCandidates {
    internal slice<dispatcherCandidate> candidates;
}

internal static nint Len⁔(/*this*/ ref sortableDispatcherCandidates dc) {
    return len(dc.candidates);
}
internal static void Swap⁔(/*this*/ ref sortableDispatcherCandidates dc, nint i, nint j) {
    (dc.candidates[i], dc.candidates[j]) = (dc.candidates[j], dc.candidates[i]);
}
internal static bool Less⁔(/*this*/ ref sortableDispatcherCandidates dc, nint i, nint j) {
    var ci = dc.candidates[i];
    var cj = dc.candidates[j];
    if (ci.matchesCount < cj.matchesCount) {
        return true;
    }
    if (ci.matchesCount > cj.matchesCount) {
        return false;
    }
    if (ci.literalCount < cj.literalCount) {
        return true;
    }
    if (ci.literalCount > cj.literalCount) {
        return false;
    }
    return ci.nonDefaultCount < cj.nonDefaultCount;
}

} // end restful_package
