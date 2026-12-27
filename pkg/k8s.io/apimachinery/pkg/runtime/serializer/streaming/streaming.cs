/*
Copyright 2015 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.apimachinery.pkg.runtime.serializer;

using bytes = bytes_package;
using fmt = fmt_package;
using io = io_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class streaming_package {

partial interface Encoder {
    error Encode(runtime.Object obj);
}

partial interface Decoder :
    io.Closer
{
    (runtime.Object, ж<schema.GroupVersionKind>, error) Decode(ж<schema.GroupVersionKind> defaults, runtime.Object into);
}

partial interface Serializer {
    Encoder NewEncoder(io.Writer w);
    Decoder NewDecoder(io.ReadCloser r);
}

partial struct decoder {
    internal io.ReadCloser reader;
    internal runtime.Decoder Δdecoder;
    internal slice<byte> buf;
    internal nint maxBytes;
    internal bool resetRead;
}

public static Decoder NewDecoder(io.ReadCloser r, runtime.Decoder d) {
    return new decoderжDecoder(Ꮡ(new decoder(
        reader: r,
        Δdecoder: d,
        buf: new slice<byte>(1024),
        maxBytes: 16 * 1024 * 1024
    )));
}

public static error ErrObjectTooLarge = fmt.Errorf("object to decode was longer than maximum allowed size"u8);

internal static (runtime.Object, ж<schema.GroupVersionKind>, error) Decode⁔(/*this*/ ref decoder d, ж<schema.GroupVersionKind> defaults, runtime.Object into) {
    nint @base = 0;
    for (;;) {
        var (n, err) = d.reader.Read(d.buf.slice(@base));
        if (AreEqual(err, io.ErrShortBuffer)) {
            if (n == 0) {
                return (default, default, fmt.Errorf("got short buffer with n=0, base=%d, cap=%d"u8, @base, cap(d.buf)));
            }
            if (d.resetRead) {
                continue;
            }
            if (len(d.buf) < d.maxBytes) {
                @base += n;
                d.buf = appendꓸꓸꓸ(d.buf, makeꓸꓸꓸ<byte>(len(d.buf)));
                continue;
            }
            d.resetRead = true;
            return (default, default, ErrObjectTooLarge);
        }
        if (err != nil) {
            return (default, default, err);
        }
        if (d.resetRead) {
            d.resetRead = false;
            continue;
        }
        @base += n;
        break;
    }
    return d.Δdecoder.Decode(d.buf.slice(0, @base), defaults, into);
}

internal static partial error Close⁔(/*this*/ ref decoder d) {
    return d.reader.Close();
}

partial struct encoder {
    internal io.Writer writer;
    internal runtime.Encoder Δencoder;
    internal ж<bytes.Buffer> buf;
}

public static Encoder NewEncoder(io.Writer w, runtime.Encoder e) {
    return new encoderжEncoder(Ꮡ(new encoder(
        writer: w,
        Δencoder: e,
        buf: Ꮡ(new bytes.Buffer())
    )));
}

internal static partial error Encode⁔(/*this*/ ref encoder e, runtime.Object obj) {
    var errΔ1 = e.Δencoder.Encode(obj, new bytes_BufferжWriter(e.buf)); if (errΔ1 != nil) {
        return errΔ1;
    }
    var evalᴛ1 = e.buf.Bytes();
    var (_, err) = e.writer.Write(evalᴛ1);
    e.buf.Reset();
    return err;
}

} // end streaming_package
