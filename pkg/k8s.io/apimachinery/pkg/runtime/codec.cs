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
using base64 = encoding.base64_package;
using json = encoding.json_package;
using fmt = fmt_package;
using io = io_package;
using url = net.url_package;
using reflect = reflect_package;
using strconv = strconv_package;
using strings = strings_package;
using queryparams = global::go.k8s.io.apimachinery.pkg.conversion.queryparams_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg.conversion;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.klog.v2;
using net;
using ꓸꓸꓸschemaꓸGroupKind = variadic<global::go.k8s.io.apimachinery.pkg.runtime.schema_package.GroupKind>;

partial class runtime_package {

partial struct codec {
    /*embed*/ public Encoder Encoder;
    /*embed*/ public Decoder Decoder;
}

public static Codec NewCodec(Encoder e, Decoder d) {
    return new codec(e, d);
}

public static partial (slice<byte>, error) Encode(Encoder e, Object obj) {
    var buf = Ꮡ(new bytes.Buffer());
    var err = e.Encode(obj, new bytes_BufferжWriter(buf)); if (err != nil) {
        return (default, err);
    }
    return (buf.Bytes(), default);
}

public static partial (Object, error) Decode(Decoder d, slice<byte> data) {
    var (obj, _, err) = d.Decode(data, nil, default);
    return (obj, err);
}

public static partial error DecodeInto(Decoder d, slice<byte> data, Object into) {
    var (@out, gvk, err) = d.Decode(data, nil, into);
    if (err != nil) {
        return err;
    }
    if (!AreEqual(@out, into)) {
        return fmt.Errorf("unable to decode %s into %v"u8, gvk.OrTypedNil(), reflect.TypeOf(into));
    }
    return default;
}

public static @string EncodeOrDie(Encoder e, Object obj) {
    var (bytes, err) = Encode(e, obj);
    if (err != nil) {
        throw panic(err);
    }
    return (@string)bytes;
}

public static (Object, error) UseOrCreateObject(ObjectTyper t, ObjectCreater c, schema.GroupVersionKind gvk, Object obj) {
    if (obj != nil) {
        var (kinds, _, err) = t.ObjectKinds(obj);
        if (err != nil) {
            return (default, err);
        }
        foreach (var (_, kind) in range(kinds)) {
            if (gvk == kind) {
                return (obj, default);
            }
        }
    }
    return c.New(gvk);
}

partial struct NoopEncoder {
    /*embed*/ public Decoder Decoder;
}

internal static Serializer _ᴛ3ʗ = new NoopEncoder();

internal static readonly Identifier noopEncoderIdentifier = "noop"u8;

internal static error Encode⁔(/*this*/ NoopEncoder n, Object obj, io.Writer w) {
    return fmt.Errorf("encoding is not allowed for this codec: %v"u8, reflect.TypeOf(n.Decoder));
}

internal static Identifier Identifier⁔(/*this*/ NoopEncoder n) {
    return noopEncoderIdentifier;
}

partial struct NoopDecoder {
    /*embed*/ public Encoder Encoder;
}

internal static Serializer _ᴛ4ʗ = new NoopDecoder();

internal static (Object, ж<schema.GroupVersionKind>, error) Decode⁔(/*this*/ NoopDecoder n, slice<byte> data, ж<schema.GroupVersionKind> gvk, Object into) {
    return (default, default, fmt.Errorf("decoding is not allowed for this codec: %v"u8, reflect.TypeOf(n.Encoder)));
}

public static ParameterCodec NewParameterCodec(ж<Scheme> scheme) {
    return new parameterCodecжParameterCodec(Ꮡ(new parameterCodec(
        typer: new SchemeжObjectTyper(scheme),
        convertor: new SchemeжObjectConvertor(scheme),
        creator: new SchemeжObjectCreater(scheme),
        defaulter: new SchemeжObjectDefaulter(scheme)
    )));
}

partial struct parameterCodec {
    internal ObjectTyper typer;
    internal ObjectConvertor convertor;
    internal ObjectCreater creator;
    internal ObjectDefaulter defaulter;
}

internal static ParameterCodec _ᴛ5ʗ = new parameterCodecжParameterCodec(Ꮡ(new parameterCodec()));

internal static error DecodeParameters⁔(/*this*/ ref parameterCodec c, url.Values parametersʗp, schema.GroupVersion from, Object into) {
    ref var parameters = ref heap(parametersʗp, out var Ꮡparameters);

    if (len(parameters) == 0) {
        return default;
    }
    var (targetGVKs, _, err) = c.typer.ObjectKinds(into);
    if (err != nil) {
        return err;
    }
    foreach (var i in range(len(targetGVKs))) {
        if (targetGVKs[i].GroupVersion() == from) {
            var errΔ1 = c.convertor.Convert(Ꮡparameters, into, default); if (errΔ1 != nil) {
                return errΔ1;
            }
            if (c.defaulter != nil) {
                c.defaulter.Default(into);
            }
            return default;
        }
    }

    var evalᴛ1 = from.WithKind(targetGVKs[0].Kind);
    (var input, err) = c.creator.New(evalᴛ1);
    if (err != nil) {
        return err;
    }
    var errΔ2 = c.convertor.Convert(Ꮡparameters, input, default); if (errΔ2 != nil) {
        return errΔ2;
    }
    if (c.defaulter != nil) {
        c.defaulter.Default(input);
    }
    return c.convertor.Convert(input, into, default);
}

internal static partial (url.Values, error) EncodeParameters⁔(/*this*/ ref parameterCodec c, Object obj, schema.GroupVersion to) {
    var (gvks, _, err) = c.typer.ObjectKinds(obj);
    if (err != nil) {
        return (default, err);
    }
    var gvk = gvks[0];
    if (to != gvk.GroupVersion()) {
        var (@out, errΔ1) = c.convertor.ConvertToVersion(obj, new schema_GroupVersionᴠGroupVersioner(to));
        if (errΔ1 != nil) {
            return (default, errΔ1);
        }
        obj = @out;
    }
    return queryparams.Convert(obj);
}

partial struct base64Serializer {
    /*embed*/ public Encoder Encoder;
    /*embed*/ public Decoder Decoder;
    internal Identifier identifier;
}

public static Serializer NewBase64Serializer(Encoder e, Decoder d) {
    return new base64SerializerжSerializer(Ꮡ(new base64Serializer(
        Encoder: e,
        Decoder: d,
        identifier: identifier(e)
    )));
}

internal static partial Identifier identifier(Encoder e) {
    var result = new map<@string, @string>{
        ["name"] = "base64"
    };
    if (e != nil) {
        result["encoder"] = (@string)e.Identifier();
    }
    var (identifier, err) = json.Marshal(result);
    if (err != nil) {
        klog.Fatalf("Failed marshaling identifier for base64Serializer: %v", err);
    }
    return (Identifier)identifier;
}

internal static partial error Encode⁔(/*this*/ base64Serializer s, Object obj, io.Writer stream) {
    {
        var (co, ok) = obj._<CacheableObject>(ᐧ); if (ok) {
            var evalᴛ1 = s.Identifier();
            var sʗ1 = s;
            return co.CacheEncode(evalᴛ1, [GoWrapper("base64Serializer.doEncode-fm")] (Object p1, io.Writer p2) => sʗ1.doEncode(p1, p2), stream);
        }
    }
    return s.doEncode(obj, stream);
}

internal static partial error doEncode⁔(/*this*/ base64Serializer s, Object obj, io.Writer stream) {
    var e = base64.NewEncoder(base64.StdEncoding, stream);
    var err = s.Encoder.Encode(obj, e);
    e.Close();
    return err;
}

internal static Identifier Identifier⁔(/*this*/ base64Serializer s) {
    return s.identifier;
}

internal static partial (Object, ж<schema.GroupVersionKind>, error) Decode⁔(/*this*/ base64Serializer s, slice<byte> data, ж<schema.GroupVersionKind> defaults, Object into) {
    var @out = new slice<byte>(base64.StdEncoding.DecodedLen(len(data)));
    var (n, err) = base64.StdEncoding.Decode(@out, data);
    if (err != nil) {
        return (default, default, err);
    }
    return s.Decoder.Decode(@out.slice(0, n), defaults, into);
}

public static (SerializerInfo, bool) SerializerInfoForMediaType(slice<SerializerInfo> types, @string mediaType) {
    foreach (var (_, info) in range(types)) {
        if (info.MediaType == mediaType) {
            return (info, true);
        }
    }
    foreach (var (_, info) in range(types)) {
        if (len(info.MediaType) == 0) {
            return (info, true);
        }
    }
    return (new SerializerInfo(), false);
}

public static GroupVersioner InternalGroupVersioner = new internalGroupVersioner();
public static GroupVersioner DisabledGroupVersioner = new disabledGroupVersioner();

internal static readonly @string internalGroupVersionerIdentifier = "internal"u8;
internal static readonly @string disabledGroupVersionerIdentifier = "disabled"u8;

partial struct internalGroupVersioner {
}

internal static (schema.GroupVersionKind, bool) KindForGroupVersionKinds⁔(/*this*/ internalGroupVersioner _, slice<schema.GroupVersionKind> kinds) {
    foreach (var (_, kind) in range(kinds)) {
        if (kind.Version == APIVersionInternal) {
            return (kind, true);
        }
    }
    foreach (var (_, kind) in range(kinds)) {
        return (new schema.GroupVersionKind(Group: kind.Group, Version: APIVersionInternal, Kind: kind.Kind), true);
    }
    return (new schema.GroupVersionKind(), false);
}

internal static @string Identifier⁔(/*this*/ internalGroupVersioner _) {
    return internalGroupVersionerIdentifier;
}

partial struct disabledGroupVersioner {
}

internal static (schema.GroupVersionKind, bool) KindForGroupVersionKinds⁔(/*this*/ disabledGroupVersioner _, slice<schema.GroupVersionKind> kinds) {
    return (new schema.GroupVersionKind(), false);
}

internal static @string Identifier⁔(/*this*/ disabledGroupVersioner _) {
    return disabledGroupVersionerIdentifier;
}

internal static GroupVersioner _ᴛ6ʗ = new schema_GroupVersionᴠGroupVersioner(new schema.GroupVersion());
internal static GroupVersioner _ᴛ7ʗ = new schema_GroupVersionsᴠGroupVersioner(new schema.GroupVersions(new schema.GroupVersion[]{}.slice()));
internal static GroupVersioner _ᴛ8ʗ = new multiGroupVersioner();

partial struct multiGroupVersioner {
    internal schema.GroupVersion target;
    internal slice<schema.GroupKind> acceptedGroupKinds;
    internal bool coerce;
}

public static GroupVersioner NewMultiGroupVersioner(schema.GroupVersion gv, params ꓸꓸꓸschemaꓸGroupKind groupKindsʗp) {
    var groupKinds = groupKindsʗp.slice();

    if (len(groupKinds) == 0 || (len(groupKinds) == 1 && groupKinds[0].Group == gv.Group)) {
        return new schema_GroupVersionᴠGroupVersioner(gv);
    }
    return new multiGroupVersioner(target: gv, acceptedGroupKinds: groupKinds);
}

public static GroupVersioner NewCoercingMultiGroupVersioner(schema.GroupVersion gv, params ꓸꓸꓸschemaꓸGroupKind groupKindsʗp) {
    var groupKinds = groupKindsʗp.slice();

    return new multiGroupVersioner(target: gv, acceptedGroupKinds: groupKinds, coerce: true);
}

internal static (schema.GroupVersionKind, bool) KindForGroupVersionKinds⁔(/*this*/ multiGroupVersioner v, slice<schema.GroupVersionKind> kinds) {
    foreach (var (_, src) in range(kinds)) {
        foreach (var (_, kind) in range(v.acceptedGroupKinds)) {
            if (kind.Group != src.Group) {
                continue;
            }
            if (len(kind.Kind) > 0 && kind.Kind != src.Kind) {
                continue;
            }
            return (v.target.WithKind(src.Kind), true);
        }
    }
    if (v.coerce && len(kinds) > 0) {
        return (v.target.WithKind(kinds[0].Kind), true);
    }
    return (new schema.GroupVersionKind(), false);
}

internal static @string Identifier⁔(/*this*/ multiGroupVersioner v) {
    var groupKinds = new slice<@string>(0, len(v.acceptedGroupKinds));
    foreach (var (_, gk) in range(v.acceptedGroupKinds)) {
        groupKinds = append(groupKinds, gk.String());
    }
    var result = new map<@string, @string>{
        ["name"] = "multi",
        ["target"] = v.target.String(),
        ["accepted"] = strings.Join(groupKinds, ","),
        ["coerce"] = strconv.FormatBool(v.coerce)
    };
    var (identifier, err) = json.Marshal(result);
    if (err != nil) {
        klog.Fatalf("Failed marshaling Identifier for %#v: %v", v, err);
    }
    return (@string)identifier;
}

} // end runtime_package
