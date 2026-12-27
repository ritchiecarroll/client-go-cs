namespace go.github.com.emicklei.go_restful.v3;

using gzip = compress.gzip_package;
using zlib = compress.zlib_package;
using compress;

partial class restful_package {

partial interface CompressorProvider {
    ж<gzip.Writer> AcquireGzipWriter();
    void ReleaseGzipWriter(ж<gzip.Writer> w);
    ж<gzip.Reader> AcquireGzipReader();
    void ReleaseGzipReader(ж<gzip.Reader> w);
    ж<zlib.Writer> AcquireZlibWriter();
    void ReleaseZlibWriter(ж<zlib.Writer> w);
}

internal static CompressorProvider currentCompressorProvider;

internal static void init() {
    currentCompressorProvider = new SyncPoolCompessorsжCompressorProvider(NewSyncPoolCompessors());
}

public static CompressorProvider CurrentCompressorProvider() {
    return currentCompressorProvider;
}

public static void SetCompressorProvider(CompressorProvider p) {
    if (p == nil) {
        throw panic("cannot set compressor provider to nil");
    }
    currentCompressorProvider = p;
}

} // end restful_package
