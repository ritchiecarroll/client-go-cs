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

using json = encoding.json_package;
using io = io_package;
using strconv = strconv_package;
using kjson = sigs.k8s.io.json_package;
using yaml = sigs.k8s.io.yaml_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using recognizer = global::go.k8s.io.apimachinery.pkg.runtime.serializer.recognizer_package;
using framer = global::go.k8s.io.apimachinery.pkg.util.framer_package;
using utilyaml = global::go.k8s.io.apimachinery.pkg.util.yaml_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.runtime.serializer;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.klog.v2;
using sigs.k8s.io;

partial class json_package {

public static ж<Serializer> NewSerializer(MetaFactory meta, runtime.ObjectCreater creater, runtime.ObjectTyper typer, bool pretty) {
    return NewSerializerWithOptions(meta, creater, typer, new SerializerOptions(false, pretty, false, false));
}

public static ж<Serializer> NewYAMLSerializer(MetaFactory meta, runtime.ObjectCreater creater, runtime.ObjectTyper typer) {
    return NewSerializerWithOptions(meta, creater, typer, new SerializerOptions(true, false, false, false));
}

public static ж<Serializer> NewSerializerWithOptions(MetaFactory meta, runtime.ObjectCreater creater, runtime.ObjectTyper typer, SerializerOptions options) {
    return Ꮡ(new Serializer(
        meta: meta,
        creater: creater,
        typer: typer,
        options: options,
        identifier: identifier(options)
    ));
}

internal static runtime.Identifier identifier(SerializerOptions options) {
    var result = new map<@string, @string>{
        ["name"] = "json",
        ["yaml"] = strconv.FormatBool(options.Yaml),
        ["pretty"] = strconv.FormatBool(options.Pretty),
        ["strict"] = strconv.FormatBool(options.Strict)
    };
    var (identifier, err) = json.Marshal(result);
    if (err != nil) {
        klog.Fatalf("Failed marshaling identifier for json Serializer: %v", err);
    }
    return (runtime.Identifier)identifier;
}

partial struct SerializerOptions {
    public bool Yaml;
    public bool Pretty;
    public bool Strict;
    public bool StreamingCollectionsEncoding;
}

partial struct Serializer {
    internal MetaFactory meta;
    internal SerializerOptions options;
    internal runtime.ObjectCreater creater;
    internal runtime.ObjectTyper typer;
    internal runtime.Identifier identifier;
}

internal static runtime.Serializer _ᴛ1ʗ = new SerializerжSerializer(Ꮡ(new Serializer()));
internal static recognizer.RecognizingDecoder _ᴛ2ʗ = new SerializerжRecognizingDecoder(Ꮡ(new Serializer()));

internal static schema.GroupVersionKind gvkWithDefaults(schema.GroupVersionKind actual, schema.GroupVersionKind defaultGVK) {
    if (len(actual.Kind) == 0) {
        actual.Kind = defaultGVK.Kind;
    }
    if (len(actual.Version) == 0 && len(actual.Group) == 0) {
        actual.Group = defaultGVK.Group;
        actual.Version = defaultGVK.Version;
    }
    if (len(actual.Version) == 0 && actual.Group == defaultGVK.Group) {
        actual.Version = defaultGVK.Version;
    }
    return actual;
}

internal static (runtime.Object, ж<schema.GroupVersionKind>, error) Decode⁔(/*this*/ ref Serializer s, slice<byte> originalData, ж<schema.GroupVersionKind> Ꮡgvk, runtime.Object into) {
    ref var gvk = ref Ꮡgvk.DerefOrNull();

    var data = originalData;
    if (s.options.Yaml) {
        var (altered, errΔ1) = yaml.YAMLToJSON(data);
        if (errΔ1 != nil) {
            return (default, default, errΔ1);
        }
        data = altered;
    }

    var (actual, err) = s.meta.Interpret(data);
    if (err != nil) {
        return (default, default, err);
    }

    if (Ꮡgvk != nil) {
        actual.Value = gvkWithDefaults(actual.Value, gvk);
    }

    var (unk, ok) = into._<ж<runtime.Unknown>>(ᐧ); if (ok && unk != nil) {
        unk.Raw = originalData;
        unk.ContentType = runtime.ContentTypeJSON;
        unk.of(runtime.Unknown.ᏑTypeMeta).GetObjectKind().SetGroupVersionKind(actual.Value);
        return (new runtime.UnknownжObject(unk), actual, default);
    }

    if (into != nil) {
        var (_, isUnstructured) = into._<runtime.Unstructured>(ᐧ);
        var (types, _, errΔ2) = s.typer.ObjectKinds(into);
        switch (ᐧ) {
        case {} when (runtime.IsNotRegisteredError(errΔ2)) || (isUnstructured): {
            var (strictErrsΔ2, errΔ4) = s.unmarshal(into, data, originalData);
            if (errΔ4 != nil) {
                return (default, actual, errΔ4);
            }

            if (isUnstructured) {
                actual.Value = into.GetObjectKind().GroupVersionKind();
                if (len(actual.Kind) == 0) {
                    return (default, actual, runtime.NewMissingKindErr((@string)originalData));
                }
            }

            if (len(strictErrsΔ2) > 0) {
                return (into, actual, runtime.NewStrictDecodingError(strictErrsΔ2));
            }
            return (into, actual, default);
        }
        case {} when errΔ2 != nil: {
            return (default, actual, errΔ2);
        }
        default: {
            actual.Value = gvkWithDefaults(actual.Value, types[0]);
            break;
        }}

    }

    if (len(actual.Kind) == 0) {
        return (default, actual, runtime.NewMissingKindErr((@string)originalData));
    }
    if (len(actual.Version) == 0) {
        return (default, actual, runtime.NewMissingVersionErr((@string)originalData));
    }

    (var obj, err) = runtime.UseOrCreateObject(s.typer, s.creater, actual.Value, into);
    if (err != nil) {
        return (default, actual, err);
    }

    (var strictErrs, err) = s.unmarshal(obj, data, originalData);
    if (err != nil) {
        return (default, actual, err);
    } else if (len(strictErrs) > 0) {
        return (obj, actual, runtime.NewStrictDecodingError(strictErrs));
    }
    return (obj, actual, default);
}

internal static partial error Encode⁔(/*this*/ ж<Serializer> Ꮡs, runtime.Object obj, io.Writer w) {
    ref var s = ref Ꮡs.DerefOrNull();

    {
        var (co, ok) = obj._<runtime.CacheableObject>(ᐧ); if (ok) {
            return co.CacheEncode(s.Identifier(), Ꮡs.doEncode, w);
        }
    }
    return s.doEncode(obj, w);
}

internal static partial error doEncode⁔(/*this*/ ref Serializer s, runtime.Object obj, io.Writer w) {
    if (s.options.Yaml) {
        var (jsonΔ1, err) = json.Marshal(obj);
        if (err != nil) {
            return err;
        }
        (var data, err) = yaml.JSONToYAML(jsonΔ1);
        if (err != nil) {
            return err;
        }
        (_, err) = w.Write(data);
        return err;
    }

    if (s.options.Pretty) {
        var (data, err) = json.MarshalIndent(obj, "", "  ");
        if (err != nil) {
            return err;
        }
        (_, err) = w.Write(data);
        return err;
    }
    if (s.options.StreamingCollectionsEncoding) {
        var (ok, err) = streamEncodeCollections(obj, w);
        if (err != nil) {
            return err;
        }
        if (ok) {
            return default;
        }
    }
    var encoder = json.NewEncoder(w);
    return encoder.Encode(obj);
}

internal static bool IsStrict⁔(/*this*/ ref Serializer s) {
    return s.options.Strict;
}

internal static partial (slice<error> strictErrs, error err) unmarshal⁔(/*this*/ ref Serializer s, runtime.Object into, slice<byte> data, slice<byte> originalData) {
    slice<error> strictErrs = default;
    error err = default;

    if (!s.options.Strict) {
        var errΔ1 = kjson.UnmarshalCaseSensitivePreserveInts(data, into); if (errΔ1 != nil) {
            return (default, errΔ1);
        }
        return (default, default);
    }

    if (s.options.Yaml) {
        var (_, errΔ2) = yaml.YAMLToJSONStrict(originalData);
        if (errΔ2 != nil) {
            strictErrs = append(strictErrs, errΔ2);
        }
    }

    slice<error> strictJSONErrs = default;
    var (u, isUnstructured) = into._<runtime.Unstructured>(ᐧ); if (isUnstructured) {
        ref var m = ref heap<map<@string, any>>(new map<@string, any>{}, out var Ꮡm);
        (strictJSONErrs, err) = kjson.UnmarshalStrict(data, Ꮡm);
        u.SetUnstructuredContent(m);
    } else {
        (strictJSONErrs, err) = kjson.UnmarshalStrict(data, into);
    }
    if (err != nil) {
        return (default, err);
    }
    strictErrs = appendꓸꓸꓸ(strictErrs, strictJSONErrs);
    return (strictErrs, default);
}

internal static runtime.Identifier Identifier⁔(/*this*/ ref Serializer s) {
    return s.identifier;
}

internal static (bool ok, bool unknown, error err) RecognizesData⁔(/*this*/ ref Serializer s, slice<byte> data) {
    if (s.options.Yaml) {
        return (false, true, default);
    }
    return (utilyaml.IsJSONBuffer(data), false, default);
}

public static readonly ж<jsonFramer> ᏑFramer = new StaticBox<jsonFramer>(new jsonFramer());
public static ref jsonFramer Framer => ref ((StaticBox<jsonFramer>)ᏑFramer).ValueSlot;

public partial struct jsonFramer {
}

internal static io.Writer NewFrameWriter⁔(/*this*/ jsonFramer _, io.Writer w) {
    return w;
}

internal static io.ReadCloser NewFrameReader⁔(/*this*/ jsonFramer _, io.ReadCloser r) {
    return framer.NewJSONFramedReader(r);
}

public static readonly ж<yamlFramer> ᏑYAMLFramer = new StaticBox<yamlFramer>(new yamlFramer());
public static ref yamlFramer YAMLFramer => ref ((StaticBox<yamlFramer>)ᏑYAMLFramer).ValueSlot;

public partial struct yamlFramer {
}

internal static io.Writer NewFrameWriter⁔(/*this*/ yamlFramer _, io.Writer w) {
    return new yamlFrameWriter(w);
}

internal static io.ReadCloser NewFrameReader⁔(/*this*/ yamlFramer _, io.ReadCloser r) {
    return utilyaml.NewDocumentDecoder(r);
}

partial struct yamlFrameWriter {
    internal io.Writer w;
}

internal static partial (nint n, error err) Write⁔(/*this*/ yamlFrameWriter w, slice<byte> data) {
    var (_, errΔ1) = w.w.Write(slice<byte>("---\n"u8)); if (errΔ1 != nil) {
        return (0, errΔ1);
    }
    return w.w.Write(data);
}

} // end json_package
