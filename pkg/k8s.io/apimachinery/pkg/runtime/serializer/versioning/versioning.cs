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
using reflect = reflect_package;
using sync = sync_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.klog.v2;

partial class versioning_package {

public static runtimeꓸCodec NewDefaultingCodecForScheme(ж<runtime.Scheme> Ꮡscheme, runtime.Encoder encoder, runtime.Decoder decoder, runtime.GroupVersioner encodeVersion, runtime.GroupVersioner decodeVersion) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    return NewCodec(encoder, decoder, runtime.UnsafeObjectConvertor(Ꮡscheme), new runtime.SchemeжObjectCreater(Ꮡscheme), new runtime.SchemeжObjectTyper(Ꮡscheme), new runtime.SchemeжObjectDefaulter(Ꮡscheme), encodeVersion, decodeVersion, scheme.Name());
}

public static runtimeꓸCodec NewCodec(runtime.Encoder encoder, runtime.Decoder decoder, runtime.ObjectConvertor convertor, runtime.ObjectCreater creater, runtime.ObjectTyper typer, runtime.ObjectDefaulter defaulter, runtime.GroupVersioner encodeVersion, runtime.GroupVersioner decodeVersion, @string originalSchemeName) {
    var @internal = Ꮡ(new codec(
        encoder: encoder,
        decoder: decoder,
        convertor: convertor,
        creater: creater,
        typer: typer,
        defaulter: defaulter,

        encodeVersion: encodeVersion,
        decodeVersion: decodeVersion,

        identifier: identifier(encodeVersion, encoder),

        originalSchemeName: originalSchemeName
    ));
    return new codecжSerializer(@internal);
}

partial struct codec {
    internal runtime.Encoder encoder;
    internal runtime.Decoder decoder;
    internal runtime.ObjectConvertor convertor;
    internal runtime.ObjectCreater creater;
    internal runtime.ObjectTyper typer;
    internal runtime.ObjectDefaulter defaulter;
    internal runtime.GroupVersioner encodeVersion;
    internal runtime.GroupVersioner decodeVersion;
    internal runtime.Identifier identifier;
    internal @string originalSchemeName;
}

internal static runtime.EncoderWithAllocator _ᴛ1ʗ = new codecжEncoderWithAllocator(Ꮡ(new codec()));

internal static readonly ж<sync.Map> ᏑidentifiersMap = new StaticBox<sync.Map>(default(sync.Map));
internal static ref sync.Map identifiersMap => ref ((StaticBox<sync.Map>)ᏑidentifiersMap).ValueSlot;

partial struct codecIdentifier {
    public @string EncodeGV; /*`json:"encodeGV,omitempty"`*/
    public @string Encoder; /*`json:"encoder,omitempty"`*/
    public @string Name; /*`json:"name,omitempty"`*/
}

internal static partial runtime.Identifier identifier(runtime.GroupVersioner encodeGV, runtime.Encoder encoder) {
    var result = new codecIdentifier(
        Name: "versioning"
    );

    if (encodeGV != nil) {
        result.EncodeGV = encodeGV.Identifier();
    }
    if (encoder != nil) {
        result.Encoder = (@string)encoder.Identifier();
    }
    var (id, ok) = ᏑidentifiersMap.Load(result); if (ok) {
        return id._<runtime.Identifier>();
    }
    var (identifier, err) = json.Marshal(result);
    if (err != nil) {
        klog.Fatalf("Failed marshaling identifier for codec: %v", err);
    }
    ᏑidentifiersMap.Store(result, (runtime.Identifier)identifier);
    return (runtime.Identifier)identifier;
}

internal static partial (runtime.Object, ж<schema.GroupVersionKind>, error) Decode⁔(/*this*/ ref codec c, slice<byte> data, ж<schema.GroupVersionKind> defaultGVK, runtime.Object into) {
    var decodeInto = into;
    if (into != nil) {
        var (_, ok) = into._<runtime.Unstructured>(ᐧ); if (ok && !into.GetObjectKind().GroupVersionKind().GroupVersion().Empty()) {
            decodeInto = reflect.New(reflect.TypeOf(into).Elem()).Interface()._<runtime.Object>();
        }
    }

    slice<error> strictDecodingErrs = default;
    var (obj, gvk, err) = c.decoder.Decode(data, defaultGVK, decodeInto);
    if (err != nil) {
        var (strictErr, ok) = runtime.AsStrictDecodingError(err); if (obj != nil && ok) {
            strictDecodingErrs = appendꓸꓸꓸ(strictDecodingErrs, strictErr.Errors());
        } else {
            return (default, gvk, err);
        }
    }

    if (obj._<runtime.NestedObjectDecoder>(out var d)) {
        var errΔ1 = d.DecodeNestedObjects(new runtime.WithoutVersionDecoder(Decoder: c.decoder)); if (errΔ1 != nil) {
            var (strictErr, okΔ1) = runtime.AsStrictDecodingError(errΔ1); if (okΔ1) {
                strictDecodingErrs = appendꓸꓸꓸ(strictDecodingErrs, strictErr.Errors());
            } else {
                return (default, gvk, errΔ1);
            }
        }
    }

    error strictDecodingErr = default;
    if (len(strictDecodingErrs) > 0) {
        strictDecodingErr = runtime.NewStrictDecodingError(strictDecodingErrs);
    }
    if (into != nil) {
        if (c.defaulter != nil) {
            c.defaulter.Default(obj);
        }

        if (AreEqual(into, obj)) {
            return (into, gvk, strictDecodingErr);
        }

        var errΔ2 = c.convertor.Convert(obj, into, c.decodeVersion); if (errΔ2 != nil) {
            return (default, gvk, errΔ2);
        }

        return (into, gvk, strictDecodingErr);
    }

    if (c.defaulter != nil) {
        c.defaulter.Default(obj);
    }

    (var @out, err) = c.convertor.ConvertToVersion(obj, c.decodeVersion);
    if (err != nil) {
        return (default, gvk, err);
    }
    return (@out, gvk, strictDecodingErr);
}

internal static error EncodeWithAllocator⁔(/*this*/ ж<codec> Ꮡc, runtime.Object obj, io.Writer w, runtime.MemoryAllocator memAlloc) {
    return Ꮡc.encode(obj, w, memAlloc);
}

internal static error Encode⁔(/*this*/ ж<codec> Ꮡc, runtime.Object obj, io.Writer w) {
    return Ꮡc.encode(obj, w, default);
}

internal static error encode⁔(/*this*/ ж<codec> Ꮡc, runtime.Object obj, io.Writer w, runtime.MemoryAllocator memAlloc) {
    ref var c = ref Ꮡc.DerefOrNull();

    {
        var (co, ok) = obj._<runtime.CacheableObject>(ᐧ); if (ok) {
            return co.CacheEncode(c.Identifier(), [GoFunc("(*codec).encode.func1")] (runtime.Object objΔ1, io.Writer wΔ1) => Ꮡc.doEncode(objΔ1, wΔ1, memAlloc), w);
        }
    }
    return Ꮡc.doEncode(obj, w, memAlloc);
}

internal static error doEncode⁔(/*this*/ ж<codec> Ꮡc, runtime.Object obj, io.Writer w, runtime.MemoryAllocator memAlloc) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    var encodeFn = Ꮡc.Value.encoder.Encode;
    if (memAlloc != nil) {
        {
            var (encoder, supportsAllocator) = c.encoder._<runtime.EncoderWithAllocator>(ᐧ); if (supportsAllocator) {
                var encoderʗ1 = encoder;
                encodeFn = [GoFunc("(*codec).doEncode.func1")] (runtime.Object objΔ1, io.Writer wΔ1) => encoderʗ1.EncodeWithAllocator(objΔ1, wΔ1, memAlloc);
            } else {
                klog.V(6).Infof("a memory allocator was provided but the encoder %s doesn't implement the runtime.EncoderWithAllocator, using regular encoder.Encode method", c.encoder.Identifier());
            }
        }
    }
    switch (obj.type()) {
    case ж<runtime.Unknown> objΔ2: {
        return encodeFn(new runtime.UnknownжObject(objΔ2), w);
    }
    case {} ΔobjΔ2 when ΔobjΔ2._<runtime.Unstructured>(out var objΔ2): {
        var (_, ok) = objΔ2._<ж<unstructured.UnstructuredList>>(ᐧ); if (!ok) {
            var objGVK = objΔ2.GetObjectKind().GroupVersionKind();
            if (len(objGVK.Version) == 0) {
                return encodeFn(objΔ2, w);
            }
            var (targetGVK, okΔ1) = c.encodeVersion.KindForGroupVersionKinds([objGVK]);
            if (!okΔ1) {
                return runtime.NewNotRegisteredGVKErrForTarget(c.originalSchemeName, objGVK, c.encodeVersion);
            }
            if (targetGVK == objGVK) {
                return encodeFn(objΔ2, w);
            }
        }
        break;
    }}

    var (gvks, isUnversioned, err) = c.typer.ObjectKinds(obj);
    if (err != nil) {
        return err;
    }

    var objectKind = obj.GetObjectKind();
    ref var old = ref heap<schema.GroupVersionKind>(objectKind.GroupVersionKind(), out var Ꮡold);
    var objectKindʗ1 = objectKind;
    defer(objectKindʗ1.SetGroupVersionKind, old, ref ᒐ);

    if (c.encodeVersion == nil || isUnversioned) {
        var (e, ok) = obj._<runtime.NestedObjectEncoder>(ᐧ); if (ok) {
            var errΔ1 = e.EncodeNestedObjects(new runtime.WithVersionEncoder(Encoder: c.encoder, ObjectTyper: c.typer)); if (errΔ1 != nil) {
                return errΔ1;
            }
        }
        objectKind.SetGroupVersionKind(gvks[0]);
        return encodeFn(obj, w);
    }

    (var @out, err) = c.convertor.ConvertToVersion(obj, c.encodeVersion);
    if (err != nil) {
        return err;
    }

    {
        var (e, ok) = @out._<runtime.NestedObjectEncoder>(ᐧ); if (ok) {
            var errΔ2 = e.EncodeNestedObjects(new runtime.WithVersionEncoder(Version: c.encodeVersion, Encoder: c.encoder, ObjectTyper: c.typer)); if (errΔ2 != nil) {
                return errΔ2;
            }
        }
    }

    return encodeFn(@out, w);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static runtime.Identifier Identifier⁔(/*this*/ ref codec c) {
    return c.identifier;
}

} // end versioning_package
