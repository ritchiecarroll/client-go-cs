namespace go.github.com.emicklei.go_restful.v3;

using bufio = bufio_package;
using errors = errors_package;
using net = net_package;
using http = go.net.http_package;
using go.github.com.emicklei.go_restful.v3;
using go.net;

partial class restful_package {

public static readonly ж<@string> ᏑDefaultResponseMimeType = new StaticBox<@string>(default(@string));
public static ref @string DefaultResponseMimeType => ref ((StaticBox<@string>)ᏑDefaultResponseMimeType).ValueSlot;

public static readonly ж<bool> ᏑPrettyPrintResponses = new StaticBox<bool>(true);
public static ref bool PrettyPrintResponses => ref ((StaticBox<bool>)ᏑPrettyPrintResponses).ValueSlot;

partial struct Response {
    /*embed*/ public go.net.http_package.ResponseWriter ResponseWriter;
    internal @string requestAccept;
    internal slice<@string> routeProduces;
    internal nint statusCode;
    internal nint contentLength;
    internal bool prettyPrint;
    internal error err;
    internal http.Hijacker hijacker;
}

// Go method set entry for the promoted 'ResponseWriter.Header()' - provided ONLY by the embedded
// interface field in *Response's method set; see the pointer-only satisfaction record.
internal static http.Header Header⁔(/*this*/ Response recvᴛ) => recvᴛ.ResponseWriter.Header();

public static ж<Response> NewResponse(http.ResponseWriter httpWriter) {
    var (hijacker, _) = httpWriter._<http.Hijacker>(ᐧ);
    return Ꮡ(new Response(ResponseWriter: httpWriter, routeProduces: [], statusCode: http.StatusOK, prettyPrint: PrettyPrintResponses, hijacker: hijacker));
}

public static void DefaultResponseContentType(@string mime) {
    DefaultResponseMimeType = mime;
}

internal static Response InternalServerError⁔(/*this*/ Response r) {
    r.WriteHeader(http.StatusInternalServerError);
    return r;
}

internal static partial (net.Conn, ж<bufio.ReadWriter>, error) Hijack⁔(/*this*/ ref Response r) {
    if (r.hijacker == nil) {
        return (default, default, errors.New("http.Hijacker not implemented by underlying http.ResponseWriter"));
    }
    return r.hijacker.Hijack();
}

internal static void PrettyPrint⁔(/*this*/ ref Response r, bool bePretty) {
    r.prettyPrint = bePretty;
}

internal static Response AddHeader⁔(/*this*/ Response r, @string header, @string value) {
    r.ResponseWriter.Header().Add(header, value);
    return r;
}

internal static void SetRequestAccepts⁔(/*this*/ ref Response r, @string mime) {
    r.requestAccept = mime;
}

internal static (EntityReaderWriter, bool) EntityWriter⁔(/*this*/ ref Response r) {
    var sorted = sortedMimes(r.requestAccept);
    foreach (var (_, eachAccept) in range(sorted)) {
        foreach (var (_, eachProduce) in range(r.routeProduces)) {
            if (eachProduce == eachAccept.media) {
                var (w, okΔ1) = entityAccessRegistry.accessorAt(eachAccept.media); if (okΔ1) {
                    return (w, true);
                }
            }
        }
        if (eachAccept.media == "*/*"u8) {
            foreach (var (_, each) in range(r.routeProduces)) {
                var (w, okΔ2) = entityAccessRegistry.accessorAt(each); if (okΔ2) {
                    return (w, true);
                }
            }
        }
    }
    var (writer, ok) = entityAccessRegistry.accessorAt(r.requestAccept);
    if (!ok) {
        if (DefaultResponseMimeType == MIME_JSON) {
            return entityAccessRegistry.accessorAt(MIME_JSON);
        }
        if (DefaultResponseMimeType == MIME_XML) {
            return entityAccessRegistry.accessorAt(MIME_XML);
        }
        if (DefaultResponseMimeType == MIME_ZIP) {
            return entityAccessRegistry.accessorAt(MIME_ZIP);
        }
        foreach (var (_, each) in range(r.routeProduces)) {
            var (w, okΔ3) = entityAccessRegistry.accessorAt(each); if (okΔ3) {
                return (w, true);
            }
        }
        if (trace) {
            traceLogger.Printf("no registered EntityReaderWriter found for %s", r.requestAccept);
        }
    }
    return (writer, ok);
}

internal static partial error WriteEntity⁔(/*this*/ ж<Response> Ꮡr, any value) {
    return Ꮡr.WriteHeaderAndEntity(http.StatusOK, value);
}

internal static partial error WriteHeaderAndEntity⁔(/*this*/ ж<Response> Ꮡr, nint status, any value) {
    ref var r = ref Ꮡr.DerefOrNull();

    var (writer, ok) = r.EntityWriter();
    if (!ok) {
        r.WriteHeader(http.StatusNotAcceptable);
        return default;
    }
    return writer.Write(Ꮡr, status, value);
}

internal static error WriteAsXml⁔(/*this*/ ж<Response> Ꮡr, any value) {
    return writeXML(Ꮡr, http.StatusOK, MIME_XML, value);
}

internal static error WriteHeaderAndXml⁔(/*this*/ ж<Response> Ꮡr, nint status, any value) {
    return writeXML(Ꮡr, status, MIME_XML, value);
}

internal static partial error WriteAsJson⁔(/*this*/ ж<Response> Ꮡr, any value) {
    return writeJSON(Ꮡr, http.StatusOK, MIME_JSON, value);
}

internal static partial error WriteJson⁔(/*this*/ ж<Response> Ꮡr, any value, @string contentType) {
    return writeJSON(Ꮡr, http.StatusOK, contentType, value);
}

internal static partial error WriteHeaderAndJson⁔(/*this*/ ж<Response> Ꮡr, nint status, any value, @string contentType) {
    return writeJSON(Ꮡr, status, contentType, value);
}

internal static partial error /*writeErr*/ WriteError⁔(/*this*/ ref Response r, nint httpStatus, error err) {
    error writeErr = default;

    r.err = err;
    if (err == nil) {
        writeErr = r.WriteErrorString(httpStatus, "");
    } else {
        writeErr = r.WriteErrorString(httpStatus, err.Error());
    }
    return writeErr;
}

internal static error WriteServiceError⁔(/*this*/ ж<Response> Ꮡr, nint httpStatus, ServiceError err) {
    ref var r = ref Ꮡr.DerefOrNull();

    r.err = err;
    return Ꮡr.WriteHeaderAndEntity(httpStatus, err);
}

internal static error WriteErrorString⁔(/*this*/ ref Response r, nint httpStatus, @string errorReason) {
    if (r.err == nil) {
        r.err = errors.New(errorReason);
    }
    r.WriteHeader(httpStatus);
    var (_, err) = r.Write(slice<byte>(errorReason)); if (err != nil) {
        return err;
    }
    return default;
}

internal static partial void Flush⁔(/*this*/ ж<Response> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    var (f, ok) = r.ResponseWriter._<http.Flusher>(ᐧ); if (ok) {
        f.Flush();
    } else if (trace) {
        traceLogger.Printf("ResponseWriter %v doesn't support Flush", Ꮡr.OrTypedNil());
    }
}

internal static partial void WriteHeader⁔(/*this*/ ref Response r, nint httpStatus) {
    r.statusCode = httpStatus;
    r.ResponseWriter.WriteHeader(httpStatus);
}

internal static nint StatusCode⁔(/*this*/ Response r) {
    if (0 == r.statusCode) {
        return http.StatusOK;
    }
    return r.statusCode;
}

internal static partial (nint, error) Write⁔(/*this*/ ref Response r, slice<byte> bytes) {
    var (written, err) = r.ResponseWriter.Write(bytes);
    r.contentLength += written;
    return (written, err);
}

internal static nint ContentLength⁔(/*this*/ Response r) {
    return r.contentLength;
}

internal static partial /*<-*/channel<bool> CloseNotify⁔(/*this*/ Response r) {
    return r.ResponseWriter._<http.CloseNotifier>().CloseNotify();
}

internal static error Error⁔(/*this*/ Response r) {
    return r.err;
}

} // end restful_package
