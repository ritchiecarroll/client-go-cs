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

namespace go.k8s.io.apimachinery.pkg;

using bytes = bytes_package;
using errors = errors_package;
using fmt = fmt_package;
using cbor = global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.direct_package;
using json = global::go.k8s.io.apimachinery.pkg.util.json_package;
using global::go.k8s.io.apimachinery.pkg.util;

partial class runtime_package {

internal static (any, error) rawToUnstructured(slice<byte> raw, @string contentType) {
    switch (ᐧ) {
    case {} when contentType == ContentTypeJSON: {
        ref var u = ref heap<any>(out var Ꮡu);
        {
            var err = json.Unmarshal(raw, Ꮡu); if (err != nil) {
                return (default, fmt.Errorf("failed to parse RawExtension bytes as JSON: %w"u8, err));
            }
        }
        return (u, default);
    }
    case {} when contentType == ContentTypeCBOR: {
        ref var u = ref heap<any>(out var Ꮡu);
        {
            var err = cbor.Unmarshal(raw, Ꮡu); if (err != nil) {
                return (default, fmt.Errorf("failed to parse RawExtension bytes as CBOR: %w"u8, err));
            }
        }
        return (u, default);
    }
    default: {
        return (default, fmt.Errorf("cannot convert RawExtension with unrecognized content type to unstructured"u8));
    }}

}

internal static @string guessContentType⁔(/*this*/ RawExtension re) {
    switch (ᐧ) {
    case {} when bytes.HasPrefix(re.Raw, cborSelfDescribed): {
        return ContentTypeCBOR;
    }
    case {} when len(re.Raw) is > 0: {
        switch (re.Raw[0]) {
        case (byte)'\t' or (byte)'\r' or (byte)'\n' or (byte)' ' or (byte)'{' or (byte)'[' or (byte)'n' or (byte)'t' or (byte)'f' or (byte)'"' or (byte)'-' or (byte)'0' or (byte)'1' or (byte)'2' or (byte)'3' or (byte)'4' or (byte)'5' or (byte)'6' or (byte)'7' or (byte)'8' or (byte)'9': {
            return ContentTypeJSON;
        }}

        break;
    }}

    return "";
}

internal static error UnmarshalJSON⁔(/*this*/ ж<RawExtension> Ꮡre, slice<byte> @in) {
    ref var re = ref Ꮡre.DerefOrNull();

    if (Ꮡre == nil) {
        return errors.New("runtime.RawExtension: UnmarshalJSON on nil pointer");
    }
    if (bytes.Equal(@in, slice<byte>("null"u8))) {
        return default;
    }
    re.Raw = appendꓸꓸꓸ(re.Raw[0..0], @in);
    return default;
}

internal static slice<byte> cborNull = [0xf6];
internal static slice<byte> cborSelfDescribed = [0xd9, 0xd9, 0xf7];

internal static error UnmarshalCBOR⁔(/*this*/ ж<RawExtension> Ꮡre, slice<byte> @in) {
    ref var re = ref Ꮡre.DerefOrNull();

    if (Ꮡre == nil) {
        return errors.New("runtime.RawExtension: UnmarshalCBOR on nil pointer");
    }
    if (!bytes.Equal(@in, cborNull)) {
        if (!bytes.HasPrefix(@in, cborSelfDescribed)) {
            re.Raw = appendꓸꓸꓸ(re.Raw[..0], cborSelfDescribed);
        }
        re.Raw = appendꓸꓸꓸ(re.Raw, @in);
    }
    return default;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ RawExtension re) {
    if (re.Raw == nil) {
        if (re.Object != nil) {
            return json.Marshal(re.Object);
        }
        return (slice<byte>("null"u8), default);
    }

    @string contentType = re.guessContentType();
    if (contentType == ContentTypeJSON) {
        return (re.Raw, default);
    }

    var (u, err) = rawToUnstructured(re.Raw, contentType);
    if (err != nil) {
        return (default, err);
    }
    return json.Marshal(u);
}

internal static (slice<byte>, error) MarshalCBOR⁔(/*this*/ RawExtension re) {
    if (re.Raw == nil) {
        if (re.Object != nil) {
            return cbor.Marshal(re.Object);
        }
        return cbor.Marshal(default);
    }

    @string contentType = re.guessContentType();
    if (contentType == ContentTypeCBOR) {
        return (re.Raw, default);
    }

    var (u, err) = rawToUnstructured(re.Raw, contentType);
    if (err != nil) {
        return (default, err);
    }
    return cbor.Marshal(u);
}

} // end runtime_package
