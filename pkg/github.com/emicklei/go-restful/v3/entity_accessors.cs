namespace go.github.com.emicklei.go_restful.v3;

using json = encoding.json_package;
using xml = encoding.xml_package;
using strings = strings_package;
using sync = sync_package;
using encoding;
using go.net;
using http = go.net.http_package;
using io = io_package;

partial class restful_package {

public static readonly ж<Func<any, @string, @string, (slice<byte>, error)>> ᏑMarshalIndent = new StaticBox<Func<any, @string, @string, (slice<byte>, error)>>(json.MarshalIndent);
public static ref Func<any, @string, @string, (slice<byte>, error)> MarshalIndent => ref ((StaticBox<Func<any, @string, @string, (slice<byte>, error)>>)ᏑMarshalIndent).ValueSlot;
public static readonly ж<Func<io.Reader, ж<json.Decoder>>> ᏑNewDecoder = new StaticBox<Func<io.Reader, ж<json.Decoder>>>(json.NewDecoder);
public static ref Func<io.Reader, ж<json.Decoder>> NewDecoder => ref ((StaticBox<Func<io.Reader, ж<json.Decoder>>>)ᏑNewDecoder).ValueSlot;
public static readonly ж<Func<io.Writer, ж<json.Encoder>>> ᏑNewEncoder = new StaticBox<Func<io.Writer, ж<json.Encoder>>>(json.NewEncoder);
public static ref Func<io.Writer, ж<json.Encoder>> NewEncoder => ref ((StaticBox<Func<io.Writer, ж<json.Encoder>>>)ᏑNewEncoder).ValueSlot;

partial interface EntityReaderWriter {
    error Read(ж<Request> req, any v);
    error Write(ж<Response> resp, nint status, any v);
}

internal static ж<entityReaderWriters> entityAccessRegistry = Ꮡ(new entityReaderWriters(
    protection: @new<sync.RWMutex>(),
    accessors: new map<@string, EntityReaderWriter>{}
));

partial struct entityReaderWriters {
    internal ж<sync.RWMutex> protection;
    internal map<@string, EntityReaderWriter> accessors;
}

internal static void initΔ1() {
    RegisterEntityAccessor(MIME_JSON, NewEntityAccessorJSON(MIME_JSON));
    RegisterEntityAccessor(MIME_XML, NewEntityAccessorXML(MIME_XML));
}

public static void RegisterEntityAccessor(@string mime, EntityReaderWriter erw) { GoFrame ᒐ = default; try {
    entityAccessRegistry.protection.Lock();
    defer(entityAccessRegistry.protection.Unlock, ref ᒐ);
    entityAccessRegistry.accessors[mime] = erw;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static EntityReaderWriter NewEntityAccessorJSON(@string contentType) {
    return new entityJSONAccess(ContentType: contentType);
}

public static EntityReaderWriter NewEntityAccessorXML(@string contentType) {
    return new entityXMLAccess(ContentType: contentType);
}

internal static (EntityReaderWriter, bool) accessorAt⁔(/*this*/ ж<entityReaderWriters> Ꮡr, @string mime) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    r.protection.RLock();
    defer(Ꮡr.Value.protection.RUnlock, ref ᒐ);
    var (er, ok) = r.accessors[mime, ꟷ];
    if (!ok) {
        foreach (var (k, v) in r.accessors) {
            if (strings.Contains(mime, k)) {
                return (v, true);
            }
        }
    }
    return (er, ok);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

partial struct entityXMLAccess {
    public @string ContentType;
}

internal static error Read⁔(/*this*/ entityXMLAccess e, ж<Request> Ꮡreq, any v) {
    ref var req = ref Ꮡreq.DerefOrNull();

    return xml.NewDecoder(req.ΔRequest.Body).Decode(v);
}

internal static error Write⁔(/*this*/ entityXMLAccess e, ж<Response> resp, nint status, any v) {
    return writeXML(resp, status, e.ContentType, v);
}

internal static error writeXML(ж<Response> Ꮡresp, nint status, @string contentType, any v) {
    ref var resp = ref Ꮡresp.DerefOrNull();

    if (v == nil) {
        resp.WriteHeader(status);
        return default;
    }
    if (resp.prettyPrint) {
        var (output, err) = xml.MarshalIndent(v, " ", " ");
        if (err != nil) {
            return err;
        }
        resp.ResponseWriter.Header().Set(HEADER_ContentType, contentType);
        resp.WriteHeader(status);
        (_, err) = resp.Write(slice<byte>(xml.Header));
        if (err != nil) {
            return err;
        }
        (_, err) = resp.Write(output);
        return err;
    }
    resp.ResponseWriter.Header().Set(HEADER_ContentType, contentType);
    resp.WriteHeader(status);
    return xml.NewEncoder(new ResponseжWriter(Ꮡresp)).Encode(v);
}

partial struct entityJSONAccess {
    public @string ContentType;
}

internal static partial error Read⁔(/*this*/ entityJSONAccess e, ж<Request> Ꮡreq, any v) {
    ref var req = ref Ꮡreq.DerefOrNull();

    var decoder = NewDecoder(req.ΔRequest.Body);
    decoder.UseNumber();
    return decoder.Decode(v);
}

internal static partial error Write⁔(/*this*/ entityJSONAccess e, ж<Response> resp, nint status, any v) {
    return writeJSON(resp, status, e.ContentType, v);
}

internal static partial error writeJSON(ж<Response> Ꮡresp, nint status, @string contentType, any v) {
    ref var resp = ref Ꮡresp.DerefOrNull();

    if (v == nil) {
        resp.WriteHeader(status);
        return default;
    }
    if (resp.prettyPrint) {
        var (output, err) = MarshalIndent(v, "", " ");
        if (err != nil) {
            return err;
        }
        resp.ResponseWriter.Header().Set(HEADER_ContentType, contentType);
        resp.WriteHeader(status);
        (_, err) = resp.Write(output);
        return err;
    }
    resp.ResponseWriter.Header().Set(HEADER_ContentType, contentType);
    resp.WriteHeader(status);
    return NewEncoder(new ResponseжWriter(Ꮡresp)).Encode(v);
}

} // end restful_package
