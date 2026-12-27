namespace go.github.com.emicklei.go_restful.v3;

using bytes = bytes_package;
using gzip = compress.gzip_package;
using zlib = compress.zlib_package;
using sync = sync_package;
using System.Runtime.CompilerServices;
using compress;
using io = io_package;

partial class restful_package {

partial struct SyncPoolCompessors {
    public ж<sync.Pool> GzipWriterPool;
    public ж<sync.Pool> GzipReaderPool;
    public ж<sync.Pool> ZlibWriterPool;
}

public static ж<SyncPoolCompessors> NewSyncPoolCompessors() {
    return Ꮡ(new SyncPoolCompessors(
        GzipWriterPool: Ꮡ(new sync.Pool(
            New: [MethodImpl(MethodImplOptions.NoInlining), GoFunc("NewSyncPoolCompessors.func1")] () => newGzipWriter().OrTypedNil()
        )),
        GzipReaderPool: Ꮡ(new sync.Pool(
            New: [GoFunc("NewSyncPoolCompessors.func2")] () => newGzipReader().OrTypedNil()
        )),
        ZlibWriterPool: Ꮡ(new sync.Pool(
            New: [MethodImpl(MethodImplOptions.NoInlining), GoFunc("NewSyncPoolCompessors.func3")] () => newZlibWriter().OrTypedNil()
        ))
    ));
}

internal static ж<gzip.Writer> AcquireGzipWriter⁔(/*this*/ ref SyncPoolCompessors s) {
    return s.GzipWriterPool.Get()._<ж<gzip.Writer>>();
}

internal static void ReleaseGzipWriter⁔(/*this*/ ref SyncPoolCompessors s, ж<gzip.Writer> w) {
    s.GzipWriterPool.Put(w.OrTypedNil());
}

internal static ж<gzip.Reader> AcquireGzipReader⁔(/*this*/ ref SyncPoolCompessors s) {
    return s.GzipReaderPool.Get()._<ж<gzip.Reader>>();
}

internal static void ReleaseGzipReader⁔(/*this*/ ref SyncPoolCompessors s, ж<gzip.Reader> r) {
    s.GzipReaderPool.Put(r.OrTypedNil());
}

internal static ж<zlib.Writer> AcquireZlibWriter⁔(/*this*/ ref SyncPoolCompessors s) {
    return s.ZlibWriterPool.Get()._<ж<zlib.Writer>>();
}

internal static void ReleaseZlibWriter⁔(/*this*/ ref SyncPoolCompessors s, ж<zlib.Writer> w) {
    s.ZlibWriterPool.Put(w.OrTypedNil());
}

internal static partial ж<gzip.Writer> newGzipWriter() {
    var (writer, err) = gzip.NewWriterLevel(new bytes_BufferжWriter(@new<bytes.Buffer>()), gzip.BestSpeed);
    if (err != nil) {
        throw panic(err.Error());
    }
    return writer;
}

internal static ж<gzip.Reader> newGzipReader() { GoFrame ᒐ = default; try {
    var w = currentCompressorProvider.AcquireGzipWriter();
    defer(currentCompressorProvider.ReleaseGzipWriter, w, ref ᒐ);
    var b = @new<bytes.Buffer>();
    w.Reset(new bytes_BufferжWriter(b));
    w.Flush();
    w.Close();
    var (reader, err) = gzip.NewReader(new bytes_ReaderжReader(bytes.NewReader(b.Bytes())));
    if (err != nil) {
        throw panic(err.Error());
    }
    return reader;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial ж<zlib.Writer> newZlibWriter() {
    var (writer, err) = zlib.NewWriterLevel(new bytes_BufferжWriter(@new<bytes.Buffer>()), gzip.BestSpeed);
    if (err != nil) {
        throw panic(err.Error());
    }
    return writer;
}

} // end restful_package
