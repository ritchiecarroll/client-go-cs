/*
Copyright 2024 The Kubernetes Authors.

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

using io = io_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using Δcbor = github.com.fxamacker.cbor.v2.cbor_package;
using github.com.fxamacker.cbor.v2;
using global::go.k8s.io.apimachinery.pkg;

partial class cbor_package {

public static runtime.Framer NewFramer() {
    return new framer();
}

internal static runtime.Framer _ᴛ2ʗ = new framer();

partial struct framer {
}

internal static io.ReadCloser NewFrameReader⁔(/*this*/ framer _, io.ReadCloser rc) {
    return new frameReaderжReadCloser(Ꮡ(new frameReader(
        decoder: Δcbor.NewDecoder(rc),
        closer: rc
    )));
}

internal static io.Writer NewFrameWriter⁔(/*this*/ framer _, io.Writer w) {
    return w;
}

partial struct frameReader {
    internal ж<Δcbor.Decoder> decoder;
    internal io.Closer closer;
    internal slice<byte> overflow;
}

internal static (nint, error) Read⁔(/*this*/ ref frameReader fr, slice<byte> dst) {
    if (len(fr.overflow) > 0) {
        nint n = copy(dst, fr.overflow);
        if (n < len(fr.overflow)) {
            fr.overflow = fr.overflow.slice(n);
            return (n, io.ErrShortBuffer);
        }
        fr.overflow = default;
        return (n, default);
    }

    ref var m = ref heap<Δcbor.RawMessage>((Δcbor.RawMessage)(dst.slice(0, 0, len(dst))), out var Ꮡm);
    var err = fr.decoder.Decode(Ꮡm); if (err != nil) {
        return (0, err);
    }

    if (len(m) > len(dst)) {
        fr.overflow = m.slice(len(dst));
        return (copy(dst, m), io.ErrShortBuffer);
    }

    return (len(m), default);
}

internal static partial error Close⁔(/*this*/ ref frameReader fr) {
    return fr.closer.Close();
}

} // end cbor_package
