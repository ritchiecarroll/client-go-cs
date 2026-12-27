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

using bytes = bytes_package;
using hex = encoding.hex_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using strings = strings_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using modes = global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.@internal.modes_package;
using recognizer = global::go.k8s.io.apimachinery.pkg.runtime.serializer.recognizer_package;
using util = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using Δcbor = github.com.fxamacker.cbor.v2.cbor_package;
using encoding;
using github.com.fxamacker.cbor.v2;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.runtime.serializer;
using global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.@internal;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸOption = variadic<cbor_package.Option>;

partial class cbor_package {

partial interface metaFactory {
    (ж<schema.GroupVersionKind>, error) Interpret(slice<byte> data);
}

partial struct defaultMetaFactory {
}

internal static partial (ж<schema.GroupVersionKind>, error) Interpret⁔(/*this*/ ref defaultMetaFactory mf, slice<byte> data) {
    ref var tm = ref heap(new metav1.TypeMeta(), out var Ꮡtm);
    var err = modes.DecodeLax.Unmarshal(data, Ꮡtm); if (err != nil) {
        return (default, fmt.Errorf("unable to determine group/version/kind: %w"u8, err));
    }
    ref var actual = ref heap<schema.GroupVersionKind>(Ꮡtm.GetObjectKind().GroupVersionKind(), out var Ꮡactual);
    return (Ꮡactual, default);
}

partial interface Serializer :
    runtime.Serializer,
    runtime.NondeterministicEncoder,
    recognizer.RecognizingDecoder
{
    void @private();
}

internal static Serializer _ᴛ1ʗ = new serializerжSerializer(Ꮡ(new serializer()));

public partial struct options {
    internal bool strict;
    internal bool transcode;
    internal bool streamingCollectionsEncoding;
}

public delegate void Option(ж<options> _);

public static Option Strict(bool s) {
    return [GoFunc("Strict.func1")] (ж<options> opts) => {
        opts.strict = s;
    };
}

public static Option Transcode(bool s) {
    return [GoFunc("Transcode.func1")] (ж<options> opts) => {
        opts.transcode = s;
    };
}

public static Option StreamingCollectionsEncoding(bool s) {
    return [GoFunc("StreamingCollectionsEncoding.func1")] (ж<options> opts) => {
        opts.streamingCollectionsEncoding = s;
    };
}

partial struct serializer {
    internal metaFactory metaFactory;
    internal runtime.ObjectCreater creater;
    internal runtime.ObjectTyper typer;
    internal options options;
}

internal static void private⁔(/*this*/ serializer _) { }

public static Serializer NewSerializer(runtime.ObjectCreater creater, runtime.ObjectTyper typer, params ꓸꓸꓸOption optionsʗp) {
    var options = optionsʗp;

    return new serializerжSerializer(newSerializer(new defaultMetaFactoryжmetaFactory(Ꮡ(new defaultMetaFactory())), creater, typer, options.ꓸꓸꓸ));
}

internal static ж<serializer> newSerializer(metaFactory metaFactory, runtime.ObjectCreater creater, runtime.ObjectTyper typer, params ꓸꓸꓸOption optionsʗp) {
    var options = optionsʗp.sslice();

    var s = Ꮡ(new serializer(
        metaFactory: metaFactory,
        creater: creater,
        typer: typer
    ));
    s.options.transcode = true;
    s.options.streamingCollectionsEncoding = true;
    foreach (var (_, o) in range(options)) {
        o(s.Ꮡoptions);
    }
    return s;
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly @string cborˢ = "cbor"u8;

internal static runtime.Identifier Identifier⁔(/*this*/ ref serializer s) {
    return cborˢ;
}

internal static partial error Encode⁔(/*this*/ ref serializer s, runtime.Object obj, io.Writer w) {
    return s.encode(modes.Encode, obj, w);
}

internal static partial error EncodeNondeterministic⁔(/*this*/ ref serializer s, runtime.Object obj, io.Writer w) {
    return s.encode(modes.EncodeNondeterministic, obj, w);
}

internal static partial error encode⁔(/*this*/ ref serializer s, modes.EncMode mode, runtime.Object obj, io.Writer w) {
    {
        var (_, err) = w.Write(selfDescribedCBOR); if (err != nil) {
            return err;
        }
    }

    if (s.options.streamingCollectionsEncoding) {
        var (ok, err) = streamEncodeCollections(obj, w, mode);
        if (err != nil) {
            return err;
        }
        if (ok) {
            return default;
        }
    }

    any v = obj;
    if (obj._<runtime.Unstructured>(out var u)) {
        v = u.UnstructuredContent();
    }

    return mode.MarshalTo(v, w);
}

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

internal static partial @string diagnose(slice<byte> data) {
    var (diag, err) = modes.Diagnostic.Diagnose(data);
    if (err != nil) {
        util.HandleError(err);

        return hex.EncodeToString(data);
    }
    return diag;
}

internal static (error strict, error lax) unmarshal⁔(/*this*/ ж<serializer> Ꮡs, slice<byte> data, any into) { error strict = default; error lax = default; GoFrame ᒐ = default; try {
    ref var s = ref Ꮡs.DerefOrNull();

    {
        var (u, ok) = into._<runtime.Unstructured>(ᐧ); if (ok) {
            ref var content = ref heap<map<@string, any>>(out var Ꮡcontent);
            var dataʗ1 = data;
            var uʗ1 = u;
            defer([GoFunc("(*serializer).unmarshal.func1")] () => {
                switch (uʗ1.type()) {
                case ж<unstructured.UnstructuredList> uΔ1: {
                    slice<any> items = default;
                    var (uncast, present) = Ꮡcontent.ValueSlot["items", ꟷ]; if (present) {
                        bool cast = default;
                        (items, cast) = uncast._<slice<any>>(ᐧ);
                        if (!cast) {
                            (strict, lax) = (default, fmt.Errorf("items field of UnstructuredList must be encoded as an array or null if present"u8));
                            return;
                        }
                    }
                    var (apiVersion, _) = Ꮡcontent.ValueSlot["apiVersion"]._<@string>(ᐧ);
                    var (kind, _) = Ꮡcontent.ValueSlot["kind"]._<@string>(ᐧ);
                    kind = strings.TrimSuffix(kind, "List");
                    slice<unstructured.Unstructured> unstructureds = default;
                    if (len(items) > 0) {
                        unstructureds = new slice<unstructured.Unstructured>(len(items));
                    }
                    foreach (var i in range(len(items))) {
                        var (@object, cast) = items[i]._<map<@string, any>>(ᐧ);
                        if (!cast) {
                            (strict, lax) = (default, fmt.Errorf("elements of the items field of UnstructuredList must be encoded as a map"u8));
                            return;
                        }

                        (@object["apiVersion"], _) = @object["apiVersion"]._<@string>(ᐧ);
                        (@object["kind"], _) = @object["kind"]._<@string>(ᐧ);
                        if (AreEqual(@object["apiVersion"], (@string)("")) && AreEqual(@object["kind"], (@string)(""))) {
                            @object["apiVersion"] = apiVersion;
                            @object["kind"] = kind;
                        }

                        if (AreEqual(@object["kind"], (@string)(""))) {
                            (strict, lax) = (default, runtime.NewMissingKindErr(diagnose(dataʗ1)));
                            return;
                        }
                        if (AreEqual(@object["apiVersion"], (@string)(""))) {
                            (strict, lax) = (default, runtime.NewMissingVersionErr(diagnose(dataʗ1)));
                            return;
                        }

                        unstructureds[i].Object = @object;
                    }
                    delete(Ꮡcontent.ValueSlot, "items"u8);
                    uΔ1.Object = Ꮡcontent.ValueSlot;
                    uΔ1.Items = unstructureds;
                    break;
                }
                default: {
                    var uΔ1 = uʗ1;
                    uΔ1.SetUnstructuredContent(Ꮡcontent.ValueSlot);
                    break;
                }}
            }, ref ᒐ);
            into = Ꮡcontent;
        }
    }

    if (!s.options.strict) {
        (strict, lax) = (default, modes.DecodeLax.Unmarshal(data, into)); goto ᒐdone;
    }

    var err = modes.Decode.Unmarshal(data, into);
    ref var unknownField = ref heap<ж<Δcbor.UnknownFieldError>>(out var ᏑunknownField);
    if (errors.As(err, ᏑunknownField)) {
        (strict, lax) = (runtime.NewStrictDecodingError([new Δcbor.UnknownFieldErrorжerror(unknownField)]), modes.DecodeLax.Unmarshal(data, into)); goto ᒐdone;
    }
    (strict, lax) = (default, err);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (strict, lax); }

internal static partial (runtime.Object, ж<schema.GroupVersionKind>, error) Decode⁔(/*this*/ ж<serializer> Ꮡs, slice<byte> data, ж<schema.GroupVersionKind> Ꮡgvk, runtime.Object into) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var gvk = ref Ꮡgvk.DerefOrNull();

    var (_, ok) = into._<runtime.Unstructured>(ᐧ); if (ok) {
        var (_, unmarshalErr) = Ꮡs.unmarshal(data, into); if (unmarshalErr != nil) {
            var (actualΔ1, interpretErr) = s.metaFactory.Interpret(data);
            if (interpretErr != nil) {
                return (default, default, interpretErr);
            }

            if (Ꮡgvk != nil) {
                actualΔ1.Value = gvkWithDefaults(actualΔ1.Value, gvk);
            }

            return (default, actualΔ1, unmarshalErr);
        }

        ref var actualΔ2 = ref heap<schema.GroupVersionKind>(into.GetObjectKind().GroupVersionKind(), out var ᏑactualΔ2);
        if (len(actualΔ2.Kind) == 0) {
            return (default, ᏑactualΔ2, runtime.NewMissingKindErr(diagnose(data)));
        }
        if (len(actualΔ2.Version) == 0) {
            return (default, ᏑactualΔ2, runtime.NewMissingVersionErr(diagnose(data)));
        }

        return (into, ᏑactualΔ2, default);
    }

    var (actual, err) = s.metaFactory.Interpret(data);
    if (err != nil) {
        return (default, default, err);
    }

    if (Ꮡgvk != nil) {
        actual.Value = gvkWithDefaults(actual.Value, gvk);
    }

    if (into != nil) {
        var (types, _, errΔ1) = s.typer.ObjectKinds(into);
        if (errΔ1 != nil) {
            return (default, actual, errΔ1);
        }
        actual.Value = gvkWithDefaults(actual.Value, types[0]);
    }

    if (len(actual.Kind) == 0) {
        return (default, actual, runtime.NewMissingKindErr(diagnose(data)));
    }
    if (len(actual.Version) == 0) {
        return (default, actual, runtime.NewMissingVersionErr(diagnose(data)));
    }

    (var obj, err) = runtime.UseOrCreateObject(s.typer, s.creater, actual.Value, into);
    if (err != nil) {
        return (default, actual, err);
    }

    (var strict, err) = Ꮡs.unmarshal(data, obj);
    if (err != nil) {
        return (default, actual, err);
    }

    if (s.options.transcode) {
        var errΔ2 = transcodeRawTypes(obj); if (errΔ2 != nil) {
            return (default, actual, errΔ2);
        }
    }

    return (obj, actual, strict);
}

internal static slice<byte> selfDescribedCBOR = [0xd9, 0xd9, 0xf7];

internal static (bool ok, bool unknown, error err) RecognizesData⁔(/*this*/ ref serializer s, slice<byte> data) {
    return (bytes.HasPrefix(data, selfDescribedCBOR), false, default);
}

public static runtime.SerializerInfo NewSerializerInfo(runtime.ObjectCreater creater, runtime.ObjectTyper typer) {
    return new runtime.SerializerInfo(
        MediaType: "application/cbor",
        MediaTypeType: "application",
        MediaTypeSubType: "cbor",
        Serializer: NewSerializer(creater, typer),
        StrictSerializer: NewSerializer(creater, typer, Strict(true)),
        StreamSerializer: Ꮡ(new runtime.StreamSerializerInfo(
            Framer: NewFramer(),
            Serializer: NewSerializer(creater, typer, Transcode(false))
        ))
    );
}

} // end cbor_package
