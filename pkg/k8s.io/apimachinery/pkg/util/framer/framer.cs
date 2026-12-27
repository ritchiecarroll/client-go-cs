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

namespace go.k8s.io.apimachinery.pkg.util;

using binary = encoding.binary_package;
using json = encoding.json_package;
using io = io_package;
using encoding;

partial class framer_package {

partial struct lengthDelimitedFrameWriter {
    internal io.Writer w;
    internal array<byte> h = new(4);
}

public static io.Writer NewLengthDelimitedFrameWriter(io.Writer w) {
    return new lengthDelimitedFrameWriterжWriter(Ꮡ(new lengthDelimitedFrameWriter(w: w)));
}

internal static partial (nint, error) Write⁔(/*this*/ ref lengthDelimitedFrameWriter w, slice<byte> data) {
    binary.BigEndian.PutUint32(w.h[..], (uint32)len(data));
    var (n, err) = w.w.Write(w.h[..]);
    if (err != nil) {
        return (0, err);
    }
    if (n != len(w.h)) {
        return (0, io.ErrShortWrite);
    }
    return w.w.Write(data);
}

partial struct lengthDelimitedFrameReader {
    internal io.ReadCloser r;
    internal nint remaining;
}

public static io.ReadCloser NewLengthDelimitedFrameReader(io.ReadCloser r) {
    return new lengthDelimitedFrameReaderжReadCloser(Ꮡ(new lengthDelimitedFrameReader(r: r)));
}

internal static (nint, error) Read⁔(/*this*/ ref lengthDelimitedFrameReader r, slice<byte> data) {
    if (r.remaining <= 0) {
        var header = new byte[]{}.array(4);
        var (nΔ1, errΔ1) = io.ReadAtLeast(r.r, header[..4], 4);
        if (errΔ1 != nil) {
            return (0, errΔ1);
        }
        if (nΔ1 != 4) {
            return (0, io.ErrUnexpectedEOF);
        }
        nint frameLength = (nint)binary.BigEndian.Uint32(header[..]);
        r.remaining = frameLength;
    }

    nint expect = r.remaining;
    nint max = expect;
    if (max > len(data)) {
        max = len(data);
    }
    var (n, err) = io.ReadAtLeast(r.r, data.slice(0, max), (nint)max);
    r.remaining -= n;
    if (err != nil) {
        return (n, err);
    }
    if (r.remaining > 0) {
        return (n, io.ErrShortBuffer);
    }
    if (n != expect) {
        return (n, io.ErrUnexpectedEOF);
    }

    return (n, default);
}

internal static partial error Close⁔(/*this*/ ref lengthDelimitedFrameReader r) {
    return r.r.Close();
}

partial struct jsonFrameReader {
    internal io.ReadCloser r;
    internal ж<json.Decoder> decoder;
    internal slice<byte> remaining;
}

public static io.ReadCloser NewJSONFramedReader(io.ReadCloser r) {
    return new jsonFrameReaderжReadCloser(Ꮡ(new jsonFrameReader(
        r: r,
        decoder: json.NewDecoder(r)
    )));
}

internal static (nint, error) Read⁔(/*this*/ ref jsonFrameReader r, slice<byte> data) {
    nint n = len(r.remaining); if (n > 0) {
        if (n <= len(data)) {
            data = appendꓸꓸꓸ(data[0..0], r.remaining);
            r.remaining = default;
            return (n, default);
        }

        n = len(data);
        data = appendꓸꓸꓸ(data[0..0], r.remaining.slice(0, n));
        r.remaining = r.remaining.slice(n);
        return (n, io.ErrShortBuffer);
    }

    ref var m = ref heap<json.RawMessage>((json.RawMessage)(data[..0]), out var Ꮡm);
    var err = r.decoder.Decode(Ꮡm); if (err != nil) {
        return (0, err);
    }

    if (len(m) > cap(data)) {
        copy(data, m);
        r.remaining = m.slice(len(data));
        return (len(data), io.ErrShortBuffer);
    }

    if (len(m) > len(data)) {
        r.remaining = appendꓸꓸꓸ(slice<byte>(default), m.slice(len(data)));
        return (len(data), io.ErrShortBuffer);
    }

    return (len(m), default);
}

internal static partial error Close⁔(/*this*/ ref jsonFrameReader r) {
    return r.r.Close();
}

} // end framer_package
