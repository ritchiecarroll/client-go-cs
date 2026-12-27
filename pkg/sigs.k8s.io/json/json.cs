/*
Copyright 2021 The Kubernetes Authors.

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

namespace go.sigs.k8s.io;

using gojson = encoding.json_package;
using fmt = fmt_package;
using io = io_package;
using internaljson = go.sigs.k8s.io.json.@internal.golang.encoding.json_package;
using go.sigs.k8s.io.json.@internal.golang.encoding;
using ꓸꓸꓸStrictOption = variadic<json_package.StrictOption>;

partial class json_package {

partial interface Decoder {
    error Decode(any v);
    io.Reader Buffered();
    (jsonꓸToken, error) Token();
    bool More();
    int64 InputOffset();
}

public static Decoder NewDecoderCaseSensitivePreserveInts(io.Reader r) {
    var d = internaljson.NewDecoder(r);
    d.CaseSensitive();
    d.PreserveInts();
    return new json_DecoderжDecoder(d);
}

public static error UnmarshalCaseSensitivePreserveInts(slice<byte> data, any v) {
    return internaljson.Unmarshal(
        data,
        v,
        new internaljson.UnmarshalOpt(internaljson.CaseSensitive),
        new internaljson.UnmarshalOpt(internaljson.PreserveInts));
}

partial struct StrictOption /*num:nint*/;

public static StrictOption DisallowDuplicateFields => 1;
public static StrictOption DisallowUnknownFields => 2;

public static (slice<error> strictErrors, error err) UnmarshalStrict(slice<byte> data, any v, params ꓸꓸꓸStrictOption strictOptionsʗp) {
    error err = default;
    var strictOptions = strictOptionsʗp.sslice();

    if (len(strictOptions) == 0) {
        err = internaljson.Unmarshal(data, v,
            new internaljson.UnmarshalOpt(internaljson.CaseSensitive),
            new internaljson.UnmarshalOpt(internaljson.PreserveInts),
            new internaljson.UnmarshalOpt(internaljson.DisallowDuplicateFields),
            new internaljson.UnmarshalOpt(internaljson.DisallowUnknownFields));
    } else {
        var opts = new slice<internaljson.UnmarshalOpt>(0, 2 + len(strictOptions));
        opts = append(opts, new internaljson.UnmarshalOpt(internaljson.CaseSensitive), new internaljson.UnmarshalOpt(internaljson.PreserveInts));
        foreach (var (_, strictOpt) in range(strictOptions)) {
            switch (strictOpt) {
            case var ᴛ when ᴛ == DisallowDuplicateFields: {
                opts = append(opts, new internaljson.UnmarshalOpt(internaljson.DisallowDuplicateFields));
                break;
            }
            case var ᴛ when ᴛ == DisallowUnknownFields: {
                opts = append(opts, new internaljson.UnmarshalOpt(internaljson.DisallowUnknownFields));
                break;
            }
            default: {
                return (default, fmt.Errorf("unknown strict option %d"u8, strictOpt));
            }}

        }
        err = internaljson.Unmarshal(data, v, opts.ꓸꓸꓸ);
    }

    var (strictErr, ok) = err._<ж<internaljson.UnmarshalStrictError>>(ᐧ); if (ok) {
        return (strictErr.Errors, default);
    }
    return (default, err);
}

public static (bool isSyntaxError, int64 offset) SyntaxErrorOffset(error err) {
    switch (err.type()) {
    case ж<gojson.SyntaxError> errΔ1: {
        return (true, errΔ1.Offset);
    }
    case ж<internaljson.SyntaxError> errΔ1: {
        return (true, errΔ1.Offset);
    }
    default: {
        var errΔ1 = err;
        return (false, 0);
    }}
}

partial interface FieldError :
    error
{
    @string FieldPath();
    void SetFieldPath(@string path);
}

} // end json_package
