namespace go.github.com.emicklei.go_restful.v3;

using gzip = compress.gzip_package;
using zlib = compress.zlib_package;
using compress;

partial class restful_package {

partial struct BoundedCachedCompressors {
    internal channel<ж<gzip.Writer>> gzipWriters;
    internal channel<ж<gzip.Reader>> gzipReaders;
    internal channel<ж<zlib.Writer>> zlibWriters;
    internal nint writersCapacity;
    internal nint readersCapacity;
}

public static ж<BoundedCachedCompressors> NewBoundedCachedCompressors(nint writersCapacity, nint readersCapacity) {
    var b = Ꮡ(new BoundedCachedCompressors(
        gzipWriters: new channel<ж<gzip.Writer>>(writersCapacity),
        gzipReaders: new channel<ж<gzip.Reader>>(readersCapacity),
        zlibWriters: new channel<ж<zlib.Writer>>(writersCapacity),
        writersCapacity: writersCapacity,
        readersCapacity: readersCapacity
    ));
    for (nint ix = 0; ix < writersCapacity; ix++) {
        var evalᴛ1 = newGzipWriter();
        b.gzipWriters.ᐸꟷ(evalᴛ1);
        var evalᴛ2 = newZlibWriter();
        b.zlibWriters.ᐸꟷ(evalᴛ2);
    }
    for (nint ix = 0; ix < readersCapacity; ix++) {
        var evalᴛ3 = newGzipReader();
        b.gzipReaders.ᐸꟷ(evalᴛ3);
    }
    return b;
}

internal static ж<gzip.Writer> AcquireGzipWriter⁔(/*this*/ ref BoundedCachedCompressors b) {
    ж<gzip.Writer> writer = default;
    var selᴛ1 = b.gzipWriters;
    switch (builtin.trySelect(ᐸꟷ(selᴛ1, ꓸꓸꓸ))) {
    case 0 when selᴛ1.ꟷᐳ(out writer, out _): {
        break;
    }
    default: {
        writer = newGzipWriter();
        break;
    }}
    return writer;
}

internal static void ReleaseGzipWriter⁔(/*this*/ ref BoundedCachedCompressors b, ж<gzip.Writer> w) {
    if (len(b.gzipWriters) < b.writersCapacity) {
        b.gzipWriters.ᐸꟷ(w);
    }
}

internal static ж<gzip.Reader> AcquireGzipReader⁔(/*this*/ ref BoundedCachedCompressors b) {
    ж<gzip.Reader> reader = default;
    var selᴛ2 = b.gzipReaders;
    switch (builtin.trySelect(ᐸꟷ(selᴛ2, ꓸꓸꓸ))) {
    case 0 when selᴛ2.ꟷᐳ(out reader, out _): {
        break;
    }
    default: {
        reader = newGzipReader();
        break;
    }}
    return reader;
}

internal static void ReleaseGzipReader⁔(/*this*/ ref BoundedCachedCompressors b, ж<gzip.Reader> r) {
    if (len(b.gzipReaders) < b.readersCapacity) {
        b.gzipReaders.ᐸꟷ(r);
    }
}

internal static ж<zlib.Writer> AcquireZlibWriter⁔(/*this*/ ref BoundedCachedCompressors b) {
    ж<zlib.Writer> writer = default;
    var selᴛ3 = b.zlibWriters;
    switch (builtin.trySelect(ᐸꟷ(selᴛ3, ꓸꓸꓸ))) {
    case 0 when selᴛ3.ꟷᐳ(out writer, out _): {
        break;
    }
    default: {
        writer = newZlibWriter();
        break;
    }}
    return writer;
}

internal static void ReleaseZlibWriter⁔(/*this*/ ref BoundedCachedCompressors b, ж<zlib.Writer> w) {
    if (len(b.zlibWriters) < b.writersCapacity) {
        b.zlibWriters.ᐸꟷ(w);
    }
}

} // end restful_package
