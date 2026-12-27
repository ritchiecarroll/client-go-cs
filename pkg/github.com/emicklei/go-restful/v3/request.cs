namespace go.github.com.emicklei.go_restful.v3;

using zlib = compress.zlib_package;
using http = go.net.http_package;
using compress;
using go.net;
using gzip = compress.gzip_package;
using io = io_package;
using url = go.net.url_package;

partial class restful_package {

internal static @string defaultRequestContentType;

partial struct Request {
    public ж<http.Request> ΔRequest;
    internal map<@string, @string> pathParameters;
    internal map<@string, any> attributes;
    internal ж<Route> selectedRoute;
}

public static ж<Request> NewRequest(ж<http.Request> httpRequest) {
    return Ꮡ(new Request(
        ΔRequest: httpRequest,
        pathParameters: new map<@string, @string>{},
        attributes: new map<@string, any>{}
    ));
}

public static void DefaultRequestContentType(@string mime) {
    defaultRequestContentType = mime;
}

internal static @string PathParameter⁔(/*this*/ ref Request r, @string name) {
    return r.pathParameters[name];
}

internal static map<@string, @string> PathParameters⁔(/*this*/ ref Request r) {
    return r.pathParameters;
}

internal static @string QueryParameter⁔(/*this*/ ref Request r, @string name) {
    return r.ΔRequest.URL.Query().Get(name);
}

internal static slice<@string> QueryParameters⁔(/*this*/ ref Request r, @string name) {
    return r.ΔRequest.URL.Query()[name];
}

internal static (@string, error) BodyParameter⁔(/*this*/ ref Request r, @string name) {
    var err = r.ΔRequest.ParseForm();
    if (err != nil) {
        return ("", err);
    }
    return (r.ΔRequest.PostFormValue(name), default);
}

internal static @string HeaderParameter⁔(/*this*/ ref Request r, @string name) {
    return r.ΔRequest.Header.Get(name);
}

internal static error /*err*/ ReadEntity⁔(/*this*/ ж<Request> Ꮡr, any entityPointer) { error err = default; GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    @string contentType = r.ΔRequest.Header.Get(HEADER_ContentType);
    @string contentEncoding = r.ΔRequest.Header.Get(HEADER_ContentEncoding);

    if (ENCODING_GZIP == contentEncoding) {
        var gzipReader = currentCompressorProvider.AcquireGzipReader();
        defer(currentCompressorProvider.ReleaseGzipReader, gzipReader, ref ᒐ);
        gzipReader.Reset(r.ΔRequest.Body);
        r.ΔRequest.Body = new gzip_ReaderжReadCloser(gzipReader);
    } else if (ENCODING_DEFLATE == contentEncoding) {
        var (zlibReader, errΔ1) = zlib.NewReader(r.ΔRequest.Body);
        if (errΔ1 != nil) {
            err = errΔ1; goto ᒐdone;
        }
        r.ΔRequest.Body = zlibReader;
    }

    var (entityReader, ok) = entityAccessRegistry.accessorAt(contentType);
    if (!ok) {
        if (len(defaultRequestContentType) != 0) {
            (entityReader, ok) = entityAccessRegistry.accessorAt(defaultRequestContentType);
        }
        if (!ok) {
            err = NewError(http.StatusBadRequest, "Unable to unmarshal content of type:"u8 + contentType); goto ᒐdone;
        }
    }
    err = entityReader.Read(Ꮡr, entityPointer);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return err; }

internal static void SetAttribute⁔(/*this*/ ref Request r, @string name, any value) {
    r.attributes[name] = value;
}

internal static any Attribute⁔(/*this*/ Request r, @string name) {
    return r.attributes[name];
}

internal static @string SelectedRoutePath⁔(/*this*/ Request r) {
    if (r.selectedRoute == nil) {
        return "";
    }
    return r.selectedRoute.Path;
}

internal static RouteReader SelectedRoute⁔(/*this*/ Request r) {
    if (r.selectedRoute == nil) {
        return default;
    }
    return new routeAccessor(route: r.selectedRoute);
}

} // end restful_package
