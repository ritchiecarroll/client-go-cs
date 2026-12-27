namespace go.github.com.emicklei.go_restful.v3;

using bufio = bufio_package;
using gzip = compress.gzip_package;
using zlib = compress.zlib_package;
using errors = errors_package;
using io = io_package;
using net = net_package;
using http = go.net.http_package;
using strings = strings_package;
using compress;
using go.net;

partial class restful_package {

public static readonly ж<bool> ᏑEnableContentEncoding = new StaticBox<bool>(false);
public static ref bool EnableContentEncoding => ref ((StaticBox<bool>)ᏑEnableContentEncoding).ValueSlot;

partial struct CompressingResponseWriter {
    internal http.ResponseWriter writer;
    internal io.WriteCloser compressor;
    internal @string encoding;
}

internal static partial http.Header Header⁔(/*this*/ ref CompressingResponseWriter c) {
    return c.writer.Header();
}

internal static partial void WriteHeader⁔(/*this*/ ref CompressingResponseWriter c, nint status) {
    c.writer.WriteHeader(status);
}

internal static partial (nint, error) Write⁔(/*this*/ ref CompressingResponseWriter c, slice<byte> bytes) {
    if (c.isCompressorClosed()) {
        return (-1, errors.New("Compressing error: tried to write data using closed compressor"));
    }
    return c.compressor.Write(bytes);
}

internal static partial /*<-*/channel<bool> CloseNotify⁔(/*this*/ ref CompressingResponseWriter c) {
    return c.writer._<http.CloseNotifier>().CloseNotify();
}

internal static partial void Flush⁔(/*this*/ ref CompressingResponseWriter c) {
    var (flusher, ok) = c.writer._<http.Flusher>(ᐧ);
    if (!ok) {
        return;
    }
    flusher.Flush();
}

internal static partial error Close⁔(/*this*/ ref CompressingResponseWriter c) {
    if (c.isCompressorClosed()) {
        return errors.New("Compressing error: tried to close already closed compressor");
    }

    c.compressor.Close();
    if (ENCODING_GZIP == c.encoding) {
        currentCompressorProvider.ReleaseGzipWriter(c.compressor._<ж<gzip.Writer>>());
    }
    if (ENCODING_DEFLATE == c.encoding) {
        currentCompressorProvider.ReleaseZlibWriter(c.compressor._<ж<zlib.Writer>>());
    }
    c.compressor = default;
    return default;
}

internal static bool isCompressorClosed⁔(/*this*/ ref CompressingResponseWriter c) {
    return nil == c.compressor;
}

internal static partial (net.Conn, ж<bufio.ReadWriter>, error) Hijack⁔(/*this*/ ref CompressingResponseWriter c) {
    var (hijacker, ok) = c.writer._<http.Hijacker>(ᐧ);
    if (!ok) {
        return (default, default, errors.New("ResponseWriter doesn't support Hijacker interface"));
    }
    return hijacker.Hijack();
}

internal static partial (bool, @string) wantsCompressedResponse(ref http.Request httpRequest, http.ResponseWriter httpWriter) {
    @string contentEncoding = httpWriter.Header().Get(HEADER_ContentEncoding); if (contentEncoding != ""u8) {
        return (false, "");
    }
    @string header = httpRequest.Header.Get(HEADER_AcceptEncoding);
    nint gi = strings.Index(header, ENCODING_GZIP);
    nint zi = strings.Index(header, ENCODING_DEFLATE);
    if (gi == -1) {
        return (zi != -1, ENCODING_DEFLATE);
    } else if (zi == -1) {
        return (gi != -1, ENCODING_GZIP);
    } else {
        if (gi < zi) {
            return (true, ENCODING_GZIP);
        }
        return (true, ENCODING_DEFLATE);
    }
}

public static partial (ж<CompressingResponseWriter>, error) NewCompressingResponseWriter(http.ResponseWriter httpWriter, @string encoding) {
    httpWriter.Header().Set(HEADER_ContentEncoding, encoding);
    var c = @new<CompressingResponseWriter>();
    c.writer = httpWriter;
    error err = default;
    if (ENCODING_GZIP == encoding) {
        var w = currentCompressorProvider.AcquireGzipWriter();
        w.Reset(http_ResponseWriterᴠWriter.ᐧFrom(httpWriter));
        c.compressor = new gzip_WriterжWriteCloser(w);
        c.encoding = ENCODING_GZIP;
    } else if (ENCODING_DEFLATE == encoding) {
        var w = currentCompressorProvider.AcquireZlibWriter();
        w.Reset(http_ResponseWriterᴠWriter.ᐧFrom(httpWriter));
        c.compressor = new zlib_WriterжWriteCloser(w);
        c.encoding = ENCODING_DEFLATE;
    } else {
        return (default, errors.New("Unknown encoding:"u8 + encoding));
    }
    return (c, err);
}

} // end restful_package
