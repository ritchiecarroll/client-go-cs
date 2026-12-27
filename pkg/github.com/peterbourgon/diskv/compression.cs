namespace go.github.com.peterbourgon;

using flate = compress.flate_package;
using gzip = compress.gzip_package;
using zlib = compress.zlib_package;
using io = io_package;
using compress;

partial class diskv_package {

partial interface Compression {
    (io.WriteCloser, error) Writer(io.Writer dst);
    (io.ReadCloser, error) Reader(io.Reader src);
}

public static Compression NewGzipCompression() {
    return NewGzipCompressionLevel(flate.DefaultCompression);
}

public static Compression NewGzipCompressionLevel(nint level) {
    return new genericCompressionжCompression(Ꮡ(new genericCompression(
        wf: [GoFunc("NewGzipCompressionLevel.func1")] (io.Writer w) => {
            var (ᴛ1, ᴛ2) = gzip.NewWriterLevel(w, level);
            return (new gzip_WriterжWriteCloser(ᴛ1), ᴛ2);
        },
        rf: [GoFunc("NewGzipCompressionLevel.func2")] (io.Reader r) => {
            var (ᴛ3, ᴛ4) = gzip.NewReader(r);
            return (new gzip_ReaderжReadCloser(ᴛ3), ᴛ4);
        }
    )));
}

public static Compression NewZlibCompression() {
    return NewZlibCompressionLevel(flate.DefaultCompression);
}

public static Compression NewZlibCompressionLevel(nint level) {
    return NewZlibCompressionLevelDict(level, default);
}

public static Compression NewZlibCompressionLevelDict(nint level, slice<byte> dict) {
        var dictʗ1 = dict;

        var dictʗ2 = dict;
    return new genericCompressionжCompression(Ꮡ(new genericCompression(
        [GoFunc("NewZlibCompressionLevelDict.func1")] (io.Writer w) => {
            var (ᴛ5, ᴛ6) = zlib.NewWriterLevelDict(w, level, dictʗ1);
            return (new zlib_WriterжWriteCloser(ᴛ5), ᴛ6);
        },
        [GoFunc("NewZlibCompressionLevelDict.func2")] (io.Reader r) => zlib.NewReaderDict(r, dictʗ2)
    )));
}

partial struct genericCompression {
    internal Func<io.Writer, (io.WriteCloser, error)> wf;
    internal Func<io.Reader, (io.ReadCloser, error)> rf;
}

internal static partial (io.WriteCloser, error) Writer⁔(/*this*/ ref genericCompression g, io.Writer dst) {
    return g.wf(dst);
}

internal static partial (io.ReadCloser, error) Reader⁔(/*this*/ ref genericCompression g, io.Reader src) {
    return g.rf(src);
}

} // end diskv_package
