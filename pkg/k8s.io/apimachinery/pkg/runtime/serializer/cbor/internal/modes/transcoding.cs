/*
Copyright 2025 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.@internal;

using json = encoding.json_package;
using errors = errors_package;
using io = io_package;
using kjson = sigs.k8s.io.json_package;
using cbor = github.com.fxamacker.cbor.v2.cbor_package;
using encoding;
using github.com.fxamacker.cbor.v2;
using sigs.k8s.io;

partial class modes_package {

public delegate error TranscodeFunc(io.Writer dst, io.Reader src);

internal static partial error Transcode⁔(/*this*/ TranscodeFunc f, io.Writer dst, io.Reader src) {
    return f(dst, src);
}

public static partial error TranscodeFromJSON(io.Writer dst, io.Reader src) {
    ref var tmp = ref heap<any>(out var Ꮡtmp);
    var dec = kjson.NewDecoderCaseSensitivePreserveInts(src);
    {
        var err = dec.Decode(Ꮡtmp); if (err != nil) {
            return err;
        }
    }
    {
        var err = dec.Decode(Ꮡ(new EmptyStruct())); if (!errors.Is(err, io.EOF)) {
            return errors.New("extraneous data");
        }
    }

    return encode.MarshalTo(tmp, dst);
}

public static partial error TranscodeToJSON(io.Writer dst, io.Reader src) {
    ref var tmp = ref heap<any>(out var Ꮡtmp);
    var dec = decode.NewDecoder(src);
    {
        var err = dec.Decode(Ꮡtmp); if (err != nil) {
            return err;
        }
    }
    {
        var err = dec.Decode(Ꮡ(new EmptyStruct())); if (!errors.Is(err, io.EOF)) {
            return errors.New("extraneous data");
        }
    }

    var enc = json.NewEncoder(new trailingLinefeedSuppressorжWriter(Ꮡ(new trailingLinefeedSuppressor(@delegate: dst))));
    enc.SetIndent("", "");
    return enc.Encode(tmp);
}

partial struct trailingLinefeedSuppressor {
    internal bool lf;
    internal io.Writer @delegate;
}

internal static partial (nint, error) Write⁔(/*this*/ ref trailingLinefeedSuppressor w, slice<byte> p) {
    if (len(p) == 0) {
        return (0, default);
    }

    if (w.lf) {
        var (nΔ1, errΔ1) = w.@delegate.Write([(byte)'\n']);
        if (nΔ1 > 0) {
            w.lf = false;
        }
        if (errΔ1 != nil) {
            return (0, errΔ1);
        }
    }

    if (p[len(p) - 1] != '\n') {
        return w.@delegate.Write(p);
    }

    p = p.slice(0, len(p) - 1);

    if (len(p) == 0) {
        w.lf = true;
        return (1, default);
    }

    var (n, err) = w.@delegate.Write(p);
    if (n == len(p)) {
        w.lf = true;
        n++;
    }
    return (n, err);
}

} // end modes_package
