namespace go.github.com.emicklei.go_restful.v3;

using http = go.net.http_package;
using strings = strings_package;
using go.net;

partial class restful_package {

public delegate void RouteFunction(ж<Request> _Δp0, ж<Response> _Δp1);

public delegate bool RouteSelectionConditionFunction(ж<http.Request> httpRequest);

partial struct Route {
    /*embed*/ public ExtensionProperties ExtensionProperties;
    public @string Method;
    public slice<@string> Produces;
    public slice<@string> Consumes;
    public @string Path;
    public RouteFunction Function;
    public slice<FilterFunction> Filters;
    public slice<RouteSelectionConditionFunction> If;
    internal @string relativePath;
    internal slice<@string> pathParts;
    internal ж<pathExpression> pathExpr;
    public @string Doc;
    public @string Notes;
    public @string Operation;
    public slice<ж<Parameter>> ParameterDocs;
    public map<nint, ResponseError> ResponseErrors;
    public ж<ResponseError> DefaultResponse;
    public any ReadSample, WriteSample;
    public slice<any> WriteSamples;
    public map<@string, any> Metadata;
    public bool Deprecated;
    internal ж<bool> contentEncodingEnabled;
    internal bool hasCustomVerb;
    internal slice<@string> allowedMethodsWithoutContentType;
}

internal static void postBuild⁔(/*this*/ ref Route r) {
    r.pathParts = tokenizePath(r.Path);
    r.hasCustomVerb = hasCustomVerb(r.Path);
}

internal static (ж<Request>, ж<Response>) wrapRequestResponse⁔(/*this*/ ж<Route> Ꮡr, http.ResponseWriter httpWriter, ж<http.Request> ᏑhttpRequest, map<@string, @string> pathParams) {
    ref var r = ref Ꮡr.DerefOrNull();
    ref var httpRequest = ref ᏑhttpRequest.DerefOrNull();

    var wrappedRequest = NewRequest(ᏑhttpRequest);
    wrappedRequest.pathParameters = pathParams;
    wrappedRequest.selectedRoute = Ꮡr;
    var wrappedResponse = NewResponse(httpWriter);
    wrappedResponse.requestAccept = httpRequest.Header.Get(HEADER_Accept);
    wrappedResponse.routeProduces = r.Produces;
    return (wrappedRequest, wrappedResponse);
}

internal static bool stringTrimSpaceCutset(rune r) {
    return r == ' ';
}

internal static bool matchesAccept⁔(/*this*/ Route r, @string mimeTypesWithQuality) {
    @string remaining = mimeTypesWithQuality;
    for (;;) {
        @string mimeType = default;
        nint end = strings.Index(remaining, ","); if (end == -1) {
            (mimeType, remaining) = (remaining, "");
        } else {
            (mimeType, remaining) = (remaining.slice(0, end), remaining.slice(end + 1));
        }
        nint quality = strings.Index(mimeType, ";"); if (quality != -1) {
            mimeType = mimeType.slice(0, quality);
        }
        mimeType = strings.TrimFunc(mimeType, stringTrimSpaceCutset);
        if (mimeType == "*/*"u8) {
            return true;
        }
        foreach (var (_, producibleType) in range(r.Produces)) {
            if (producibleType == "*/*"u8 || producibleType == mimeType) {
                return true;
            }
        }
        if (len(remaining) == 0) {
            return false;
        }
    }
}

internal static bool matchesContentType⁔(/*this*/ Route r, @string mimeTypes) {
    if (len(r.Consumes) == 0) {
        return true;
    }

    if (len(mimeTypes) == 0) {
        @string m = r.Method;
        if (len(r.allowedMethodsWithoutContentType) > 0) {
            foreach (var (_, each) in range(r.allowedMethodsWithoutContentType)) {
                if (m == each) {
                    return true;
                }
            }
        } else {
            if (m == "GET"u8 || m == "HEAD"u8 || m == "OPTIONS"u8 || m == "DELETE"u8 || m == "TRACE"u8) {
                return true;
            }
        }
        mimeTypes = MIME_OCTET;
    }

    @string remaining = mimeTypes;
    for (;;) {
        @string mimeType = default;
        nint end = strings.Index(remaining, ","); if (end == -1) {
            (mimeType, remaining) = (remaining, "");
        } else {
            (mimeType, remaining) = (remaining.slice(0, end), remaining.slice(end + 1));
        }
        nint quality = strings.Index(mimeType, ";"); if (quality != -1) {
            mimeType = mimeType.slice(0, quality);
        }
        mimeType = strings.TrimFunc(mimeType, stringTrimSpaceCutset);
        foreach (var (_, consumeableType) in range(r.Consumes)) {
            if (consumeableType == "*/*"u8 || consumeableType == mimeType) {
                return true;
            }
        }
        if (len(remaining) == 0) {
            return false;
        }
    }
}

internal static slice<@string> tokenizePath(@string path) {
    if ("/"u8 == path) {
        return default;
    }
    if (TrimRightSlashEnabled) {
        return strings.Split(strings.Trim(path, "/"), "/");
    } else {
        return strings.Split(strings.TrimLeft(path, "/"), "/");
    }
}

internal static @string String⁔(/*this*/ ref Route r) {
    return r.Method + " "u8 + r.Path;
}

internal static void EnableContentEncoding⁔(/*this*/ ref Route r, bool enabledʗp) {
    ref var enabled = ref heap(enabledʗp, out var Ꮡenabled);

    r.contentEncodingEnabled = Ꮡenabled;
}

public static readonly ж<bool> ᏑTrimRightSlashEnabled = new StaticBox<bool>(true);
public static ref bool TrimRightSlashEnabled => ref ((StaticBox<bool>)ᏑTrimRightSlashEnabled).ValueSlot;

} // end restful_package
