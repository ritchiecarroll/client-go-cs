/*
Copyright 2014 The Kubernetes Authors.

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

using fmt = fmt_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using ꓸꓸꓸruntimeꓸDecoder = variadic<global::go.k8s.io.apimachinery.pkg.runtime_package.Decoder>;

partial class recognizer_package {

partial interface RecognizingDecoder :
    runtime.Decoder
{
    (bool ok, bool unknown, error err) RecognizesData(slice<byte> peek);
}

public static runtime.Decoder NewDecoder(params ꓸꓸꓸruntimeꓸDecoder decodersʗp) {
    var decoders = decodersʗp.slice();

    return new decoderжDecoder(Ꮡ(new decoder(
        decoders: decoders
    )));
}

partial struct decoder {
    internal slice<runtime.Decoder> decoders;
}

internal static RecognizingDecoder _ᴛ1ʗ = new decoderжRecognizingDecoder(Ꮡ(new decoder()));

internal static (bool, bool, error) RecognizesData⁔(/*this*/ ref decoder d, slice<byte> data) {
    error lastErr = default;
    bool anyUnknown = default;
    foreach (var (_, r) in range(d.decoders)) {
        switch (r.type()) {
        case {} Δt when Δt._<RecognizingDecoder>(out var t): {
            var (ok, unknown, err) = t.RecognizesData(data);
            if (err != nil) {
                lastErr = err;
                continue;
            }
            anyUnknown = anyUnknown || unknown;
            if (!ok) {
                continue;
            }
            return (true, false, default);
        }}
    }
    return (false, anyUnknown, lastErr);
}

internal static (runtime.Object, ж<schema.GroupVersionKind>, error) Decode⁔(/*this*/ ref decoder d, slice<byte> data, ж<schema.GroupVersionKind> gvk, runtime.Object into) {
    error lastErr = default;
    slice<runtime.Decoder> skipped = default;

    foreach (var (_, r) in range(d.decoders)) {
        switch (r.type()) {
        case {} Δt when Δt._<RecognizingDecoder>(out var t): {
            var (ok, unknown, err) = t.RecognizesData(data);
            if (err != nil) {
                lastErr = err;
                continue;
            }
            if (unknown) {
                skipped = append(skipped, (runtime.Decoder)(t));
                continue;
            }
            if (!ok) {
                continue;
            }
            return r.Decode(data, gvk, into);
        }
        default: {
            var t = r;
            skipped = append(skipped, t);
            break;
        }}
    }

    foreach (var (_, r) in range(skipped)) {
        var (@out, actual, err) = r.Decode(data, gvk, into);
        if (err != nil) {
            if (@out == nil || !runtime.IsStrictDecodingError(err)) {
                lastErr = err;
                continue;
            }
        }
        return (@out, actual, err);
    }

    if (lastErr == nil) {
        lastErr = fmt.Errorf("no serialization format matched the provided data"u8);
    }
    return (default, default, lastErr);
}

} // end recognizer_package
