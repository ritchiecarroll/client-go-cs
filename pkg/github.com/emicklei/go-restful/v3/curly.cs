namespace go.github.com.emicklei.go_restful.v3;

using http = go.net.http_package;
using regexp = regexp_package;
using sort = sort_package;
using strings = strings_package;
using sync = sync_package;
using go.github.com.emicklei.go_restful.v3;
using go.net;

partial class restful_package {

partial struct CurlyRouter {
}

internal static readonly ж<sync.Map> ᏑregexCache = new StaticBox<sync.Map>(default(sync.Map));
internal static ref sync.Map regexCache => ref ((StaticBox<sync.Map>)ᏑregexCache).ValueSlot;
internal static bool pathTokenCacheEnabled = true;

public static void SetPathTokenCacheEnabled(bool enabled) {
    pathTokenCacheEnabled = enabled;
}

internal static (ж<regexp.Regexp>, bool) getCachedRegexp(ж<sync.Map> cache, @string pattern) {
    var (cached, found) = cache.Load(pattern); if (found) {
        var (regex, ok) = cached._<ж<regexp.Regexp>>(ᐧ); if (ok) {
            return (regex, true);
        }
    }
    return (default, false);
}

internal static partial (ж<WebService> selectedService, ж<Route> selected, error err) SelectRoute⁔(/*this*/ CurlyRouter c, slice<ж<WebService>> webServices, ж<http.Request> ᏑhttpRequest) {
    error err = default;
    ref var httpRequest = ref ᏑhttpRequest.DerefOrNull();

    var requestTokens = tokenizePath(httpRequest.URL.Path);

    var detectedService = c.detectWebService(requestTokens, webServices);
    if (detectedService == nil) {
        if (trace) {
            traceLogger.Printf("no WebService was found to match URL path:%s\n", httpRequest.URL.Path);
        }
        return (default, default, NewError(http.StatusNotFound, "404: Page Not Found"));
    }
    var candidateRoutes = c.selectRoutes(detectedService, requestTokens);
    if (len(candidateRoutes) == 0) {
        if (trace) {
            traceLogger.Printf("no Route in WebService with path %s was found to match URL path:%s\n", detectedService.rootPath, httpRequest.URL.Path);
        }
        return (detectedService, default, NewError(http.StatusNotFound, "404: Page Not Found"));
    }
    (var selectedRoute, err) = c.detectRoute(candidateRoutes, ᏑhttpRequest);
    if (selectedRoute == nil) {
        return (detectedService, default, err);
    }
    return (detectedService, selectedRoute, default);
}

internal static sortableCurlyRoutes selectRoutes⁔(/*this*/ CurlyRouter c, ж<WebService> Ꮡws, slice<@string> requestTokens) {
    ref var ws = ref Ꮡws.DerefOrNull();

    var candidates = new sortableCurlyRoutes(new slice<curlyRoute>(0, () => new(), 8));
    foreach (var (_, eachRoute) in range(ws.routes)) {
        var (matches, paramCount, staticCount) = c.matchesRouteByPathTokens(eachRoute.pathParts, requestTokens, eachRoute.hasCustomVerb);
        if (matches) {
            candidates.add(new curlyRoute(eachRoute, paramCount, staticCount));
        }
    }
    sort.Sort(candidates);
    return candidates;
}

internal static (bool matches, nint paramCount, nint staticCount) matchesRouteByPathTokens⁔(/*this*/ CurlyRouter c, slice<@string> routeTokens, slice<@string> requestTokens, bool routeHasCustomVerb) {
    nint paramCount = default;
    nint staticCount = default;

    if (len(routeTokens) < len(requestTokens)) {
        nint count = len(routeTokens);
        if (count == 0 || !strings.HasSuffix(routeTokens[count - 1], "*}")) {
            return (false, 0, 0);
        }
    }
    foreach (var (i, vᴛ1) in range(routeTokens)) {
        var routeToken = vᴛ1;

        if (i == len(requestTokens)) {
            return (false, 0, 0);
        }
        @string requestToken = requestTokens[i];
        if (routeHasCustomVerb && hasCustomVerb(routeToken)) {
            if (!isMatchCustomVerb(routeToken, requestToken)) {
                return (false, 0, 0);
            }
            staticCount++;
            requestToken = removeCustomVerb(requestToken);
            routeToken = removeCustomVerb(routeToken);
        }

        if (strings.HasPrefix(routeToken, "{")) {
            paramCount++;
            nint colon = strings.Index(routeToken, ":"); if (colon != -1) {
                var (matchesToken, matchesRemainder) = c.regularMatchesPathToken(routeToken, colon, requestToken);
                if (!matchesToken) {
                    return (false, 0, 0);
                }
                if (matchesRemainder) {
                    break;
                }
            }
        } else {
            if (requestToken != routeToken) {
                return (false, 0, 0);
            }
            staticCount++;
        }
    }
    return (true, paramCount, staticCount);
}

internal static partial (bool matchesToken, bool matchesRemainder) regularMatchesPathToken⁔(/*this*/ CurlyRouter c, @string routeToken, nint colon, @string requestToken) {
    @string regPart = routeToken.slice(colon + 1, len(routeToken) - 1);
    if (regPart == "*"u8) {
        if (trace) {
            traceLogger.Printf("wildcard parameter detected in route token %s that matches %s\n", routeToken, requestToken);
        }
        return (true, true);
    }

    if (pathTokenCacheEnabled) {
        var (regexΔ1, found) = getCachedRegexp(ᏑregexCache, regPart); if (found) {
            var matchedΔ1 = regexΔ1.MatchString(requestToken);
            return (matchedΔ1, false);
        }
    }

    var (regex, err) = regexp.Compile(regPart);
    if (err != nil) {
        return (false, false);
    }

    if (pathTokenCacheEnabled) {
        ᏑregexCache.Store(regPart, regex.OrTypedNil());
    }

    var matched = regex.MatchString(requestToken);
    return (matched, false);
}

internal static RouterJSR311 jsr311Router = new RouterJSR311();

internal static (ж<Route>, error) detectRoute⁔(/*this*/ CurlyRouter c, sortableCurlyRoutes candidateRoutes, ж<http.Request> httpRequest) {
    var evalᴛ1 = candidateRoutes.routes();
    return jsr311Router.detectRoute(evalᴛ1, httpRequest);
}

internal static ж<WebService> detectWebService⁔(/*this*/ CurlyRouter c, slice<@string> requestTokens, slice<ж<WebService>> webServices) {
    ж<WebService> bestWs = default;
    nint score = -1;
    foreach (var (_, eachWS) in range(webServices)) {
        var (matches, eachScore) = c.computeWebserviceScore(requestTokens, eachWS.pathExpr.tokens);
        if (matches && (eachScore > score)) {
            bestWs = eachWS;
            score = eachScore;
        }
    }
    return bestWs;
}

internal static (bool, nint) computeWebserviceScore⁔(/*this*/ CurlyRouter c, slice<@string> requestTokens, slice<@string> routeTokens) {
    if (len(routeTokens) > len(requestTokens)) {
        return (false, 0);
    }
    nint score = 0;
    for (nint i = 0; i < len(routeTokens); i++) {
        @string eachRequestToken = requestTokens[i];
        @string eachRouteToken = routeTokens[i];
        if (len(eachRequestToken) == 0 && len(eachRouteToken) == 0) {
            score++;
            continue;
        }
        if (len(eachRouteToken) > 0 && strings.HasPrefix(eachRouteToken, "{")) {
            if (len(eachRequestToken) == 0) {
                return (false, score);
            }
            score++;

            nint colon = strings.Index(eachRouteToken, ":"); if (colon != -1) {
                var (matchesToken, _) = c.regularMatchesPathToken(eachRouteToken, colon, eachRequestToken);
                if (matchesToken) {
                    score++;
                }
            }
        } else {
            if (eachRequestToken != eachRouteToken) {
                return (false, score);
            }
            score += (len(routeTokens) - i) * 10;
        }
    }
    return (true, score);
}

} // end restful_package
