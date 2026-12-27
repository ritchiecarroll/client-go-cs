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

using fmt = fmt_package;
using io = io_package;
using reflect = reflect_package;
using Δconversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using errors = global::go.k8s.io.apimachinery.pkg.util.errors_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;
using ꓸꓸꓸDecoder = variadic<runtime_package.Decoder>;

partial class runtime_package {

partial struct unsafeObjectConvertor {
    /*embed*/ public ж<Scheme> Scheme;
}

internal static ObjectConvertor _ᴛ9ʗ = new unsafeObjectConvertor();

internal static (Object, error) ConvertToVersion⁔(/*this*/ unsafeObjectConvertor c, Object @in, GroupVersioner outVersion) {
    return c.Scheme.UnsafeConvertToVersion(@in, outVersion);
}

public static ObjectConvertor UnsafeObjectConvertor(ж<Scheme> scheme) {
    return new unsafeObjectConvertor(scheme);
}

public static partial error SetField(any src, reflect.Value v, @string fieldName) {
    var field = v.FieldByName(fieldName);
    if (!field.IsValid()) {
        return fmt.Errorf("couldn't find %v field in %T"u8, fieldName, v.Interface());
    }
    var srcValue = reflect.ValueOf(src);
    if (srcValue.Type().AssignableTo(field.Type())) {
        field.Set(srcValue);
        return default;
    }
    if (srcValue.Type().ConvertibleTo(field.Type())) {
        field.Set(srcValue.Convert(field.Type()));
        return default;
    }
    return fmt.Errorf("couldn't assign/convert %v to %v"u8, srcValue.Type(), field.Type());
}

public static partial error Field(reflect.Value v, @string fieldName, any dest) {
    var field = v.FieldByName(fieldName);
    if (!field.IsValid()) {
        return fmt.Errorf("couldn't find %v field in %T"u8, fieldName, v.Interface());
    }
    var (destValue, err) = Δconversion.EnforcePtr(dest);
    if (err != nil) {
        return err;
    }
    if (field.Type().AssignableTo(destValue.Type())) {
        destValue.Set(field);
        return default;
    }
    if (field.Type().ConvertibleTo(destValue.Type())) {
        destValue.Set(field.Convert(destValue.Type()));
        return default;
    }
    return fmt.Errorf("couldn't assign/convert %v to %v"u8, field.Type(), destValue.Type());
}

public static partial error FieldPtr(reflect.Value v, @string fieldName, any dest) {
    var field = v.FieldByName(fieldName);
    if (!field.IsValid()) {
        return fmt.Errorf("couldn't find %v field in %T"u8, fieldName, v.Interface());
    }
    (v, var err) = Δconversion.EnforcePtr(dest);
    if (err != nil) {
        return err;
    }
    field = field.Addr();
    if (field.Type().AssignableTo(v.Type())) {
        v.Set(field);
        return default;
    }
    if (field.Type().ConvertibleTo(v.Type())) {
        v.Set(field.Convert(v.Type()));
        return default;
    }
    return fmt.Errorf("couldn't assign/convert %v to %v"u8, field.Type(), v.Type());
}

public static error EncodeList(Encoder e, slice<Object> objects) {
    slice<error> errs = default;
    foreach (var i in range(len(objects))) {
        var (data, err) = Encode(e, objects[i]);
        if (err != nil) {
            errs = append(errs, err);
            continue;
        }
        objects[i] = new UnknownжObject(Ꮡ(new Unknown(Raw: data)));
    }
    return errors.NewAggregate(errs);
}

internal static (Object, error) decodeListItem(ж<Unknown> Ꮡobj, slice<Decoder> decoders) {
    ref var obj = ref Ꮡobj.DerefOrNull();

    foreach (var (_, decoder) in range(decoders)) {
        var (objΔ1, err) = Decode(decoder, obj.Raw);
        if (err != nil) {
            if (IsNotRegisteredError(err)) {
                continue;
            }
            return (default, err);
        }
        return (objΔ1, default);
    }
    foreach (var (_, decoder) in range(decoders)) {
        var err = DecodeInto(decoder, obj.Raw, new UnknownжObject(Ꮡobj)); if (err == nil) {
            return (new UnknownжObject(Ꮡobj), default);
        }
    }
    return (new UnknownжObject(Ꮡobj), default);
}

public static slice<error> DecodeList(slice<Object> objects, params ꓸꓸꓸDecoder decodersʗp) {
    var decoders = decodersʗp.slice();

    var errs = slice<error>(default);
    foreach (var (i, obj) in range(objects)) {
        switch (obj.type()) {
        case ж<Unknown> t: {
            var (decoded, err) = decodeListItem(t, decoders);
            if (err != nil) {
                errs = append(errs, err);
                break;
            }
            objects[i] = decoded;
            break;
        }}
    }
    return errs;
}

partial struct MultiObjectTyper /*[]ObjectTyper*/;

internal static ObjectTyper _ᴛ10ʗ = new MultiObjectTyper(new ObjectTyper[]{}.slice());

internal static (slice<schema.GroupVersionKind> gvks, bool unversionedType, error err) ObjectKinds⁔(/*this*/ MultiObjectTyper m, Object obj) {
    slice<schema.GroupVersionKind> gvks = default;
    bool unversionedType = default;
    error err = default;

    foreach (var (_, t) in range<ObjectTyper>(m)) {
        (gvks, unversionedType, err) = t.ObjectKinds(obj);
        if (err == nil) {
            return (gvks, unversionedType, err);
        }
    }
    return (gvks, unversionedType, err);
}

internal static bool Recognizes⁔(/*this*/ MultiObjectTyper m, schema.GroupVersionKind gvk) {
    foreach (var (_, t) in range<ObjectTyper>(m)) {
        if (t.Recognizes(gvk)) {
            return true;
        }
    }
    return false;
}

public static error SetZeroValue(Object objPtr) {
    var (v, err) = Δconversion.EnforcePtr(objPtr);
    if (err != nil) {
        return err;
    }
    v.Set(reflect.Zero(v.Type()));
    return default;
}

public static readonly ж<defaultFramer> ᏑDefaultFramer = new StaticBox<defaultFramer>(new defaultFramer());
public static ref defaultFramer DefaultFramer => ref ((StaticBox<defaultFramer>)ᏑDefaultFramer).ValueSlot;

public partial struct defaultFramer {
}

internal static io.ReadCloser NewFrameReader⁔(/*this*/ defaultFramer _, io.ReadCloser r) { return r; }
internal static io.Writer NewFrameWriter⁔(/*this*/ defaultFramer _, io.Writer w) { return w; }

partial struct WithVersionEncoder {
    public GroupVersioner Version;
    /*embed*/ public Encoder Encoder;
    /*embed*/ public ObjectTyper ObjectTyper;
}

internal static error Encode⁔(/*this*/ WithVersionEncoder e, Object obj, io.Writer stream) { GoFrame ᒐ = default; try {
    var (gvks, _, err) = e.ObjectTyper.ObjectKinds(obj);
    if (err != nil) {
        if (IsNotRegisteredError(err)) {
            return e.Encoder.Encode(obj, stream);
        }
        return err;
    }
    var kind = obj.GetObjectKind();
    ref var oldGVK = ref heap<schema.GroupVersionKind>(kind.GroupVersionKind(), out var ᏑoldGVK);
    var gvk = gvks[0];
    if (e.Version != nil) {
        var (preferredGVK, ok) = e.Version.KindForGroupVersionKinds(gvks);
        if (ok) {
            gvk = preferredGVK;
        }
    }

    if (gvk != oldGVK) {
        kind.SetGroupVersionKind(gvk);
        var kindʗ1 = kind;
        defer(kindʗ1.SetGroupVersionKind, oldGVK, ref ᒐ);
    }

    return e.Encoder.Encode(obj, stream);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

partial struct WithoutVersionDecoder {
    /*embed*/ public Decoder Decoder;
}

internal static partial (Object, ж<schema.GroupVersionKind>, error) Decode⁔(/*this*/ WithoutVersionDecoder d, slice<byte> data, ж<schema.GroupVersionKind> defaults, Object into) {
    var (obj, gvk, err) = d.Decoder.Decode(data, defaults, into);
    if (obj != nil) {
        var kind = obj.GetObjectKind();
        kind.SetGroupVersionKind(new schema.GroupVersionKind());
    }
    return (obj, gvk, err);
}

partial struct encoderWithAllocator {
    internal EncoderWithAllocator encoder;
    internal MemoryAllocator memAllocator;
}

public static Encoder NewEncoderWithAllocator(EncoderWithAllocator e, MemoryAllocator a) {
    return new encoderWithAllocatorжEncoder(Ꮡ(new encoderWithAllocator(
        encoder: e,
        memAllocator: a
    )));
}

internal static partial error Encode⁔(/*this*/ ref encoderWithAllocator e, Object obj, io.Writer w) {
    return e.encoder.EncodeWithAllocator(obj, w, e.memAllocator);
}

internal static partial Identifier Identifier⁔(/*this*/ ref encoderWithAllocator e) {
    return e.encoder.Identifier();
}

internal static Serializer _ᴛ11ʗ = new nondeterministicEncoderToEncoderAdapter();

partial struct nondeterministicEncoderToEncoderAdapter {
    /*embed*/ public NondeterministicEncoder NondeterministicEncoder;
    /*embed*/ public Decoder Decoder;
}

internal static error Encode⁔(/*this*/ nondeterministicEncoderToEncoderAdapter e, Object obj, io.Writer w) {
    return e.NondeterministicEncoder.EncodeNondeterministic(obj, w);
}

public static Encoder UseNondeterministicEncoding(Serializer serializer) {
    var (nondeterministic, ok) = serializer._<NondeterministicEncoder>(ᐧ); if (ok) {
        return new nondeterministicEncoderToEncoderAdapter(NondeterministicEncoder: nondeterministic, Decoder: serializer);
    }
    return serializer;
}

} // end runtime_package
