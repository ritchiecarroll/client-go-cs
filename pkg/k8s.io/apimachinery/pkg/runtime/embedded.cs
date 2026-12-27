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

using errors = errors_package;
using Δconversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using ꓸꓸꓸschemaꓸGroupVersion = variadic<global::go.k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersion>;

partial class runtime_package {

partial struct encodable {
    public Encoder E; /*`json:"-"`*/
    internal Object obj;
    internal slice<schema.GroupVersion> versions;
}

internal static partial schema.ObjectKind GetObjectKind⁔(/*this*/ encodable e) { return e.obj.GetObjectKind(); }
internal static partial Object DeepCopyObject⁔(/*this*/ encodable e) {
    var @out = e;
    @out.obj = e.obj.DeepCopyObject();
    copy(@out.versions, e.versions);
    return @out;
}

public static Object NewEncodable(Encoder e, Object obj, params ꓸꓸꓸschemaꓸGroupVersion versionsʗp) {
    var versions = versionsʗp.slice();

    var (_, ok) = obj._<ж<Unknown>>(ᐧ); if (ok) {
        return obj;
    }
    return new encodable(e, obj, versions);
}

internal static error UnmarshalJSON⁔(/*this*/ encodable e, slice<byte> @in) {
    return errors.New("runtime.encodable cannot be unmarshalled from JSON");
}

internal static partial (slice<byte>, error) MarshalJSON⁔(/*this*/ encodable e) {
    return Encode(e.E, e.obj);
}

public static slice<Object> NewEncodableList(Encoder e, slice<Object> objects, params ꓸꓸꓸschemaꓸGroupVersion versionsʗp) {
    var versions = versionsʗp.slice();

    var @out = new slice<Object>(len(objects));
    foreach (var i in range(len(objects))) {
        var (_, ok) = objects[i]._<ж<Unknown>>(ᐧ); if (ok) {
            @out[i] = objects[i];
            continue;
        }
        @out[i] = NewEncodable(e, objects[i], versions.ꓸꓸꓸ);
    }
    return @out;
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Unknown> Ꮡe, slice<byte> @in) {
    ref var e = ref Ꮡe.DerefOrNull();

    if (Ꮡe == nil) {
        return errors.New("runtime.Unknown: UnmarshalJSON on nil pointer");
    }
    e.TypeMeta = new TypeMeta();
    e.Raw = appendꓸꓸꓸ(e.Raw[0..0], @in);
    e.ContentEncoding = "";
    e.ContentType = ContentTypeJSON;
    return default;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ Unknown e) {
    if (e.ContentType != ""u8 && e.ContentType != ContentTypeJSON) {
        return (default, errors.New("runtime.Unknown: MarshalJSON on non-json data"));
    }
    if (e.Raw == nil) {
        return (slice<byte>("null"u8), default);
    }
    return (e.Raw, default);
}

public static error Convert_runtime_Object_To_runtime_RawExtension(ж<Object> Ꮡin, ж<RawExtension> Ꮡout, Δconversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (Ꮡin == nil) {
        @out.Raw = slice<byte>("null"u8);
        return default;
    }
    var obj = @in;
    var (unk, ok) = obj._<ж<Unknown>>(ᐧ); if (ok) {
        if (unk.Raw != nil) {
            @out.Raw = unk.Raw;
            return default;
        }
        obj = @out.Object;
    }
    if (obj == nil) {
        @out.Raw = default;
        return default;
    }
    @out.Object = obj;
    return default;
}

public static error Convert_runtime_RawExtension_To_runtime_Object(ж<RawExtension> Ꮡin, ж<Object> Ꮡout, Δconversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (@in.Object != nil) {
        @out = @in.Object;
        return default;
    }
    var data = @in.Raw;
    if (len(data) == 0 || (len(data) == 4 && ((sstring)data) == "null"u8)) {
        @out = default;
        return default;
    }
    @out = new UnknownжObject(Ꮡ(new Unknown(
        Raw: data,
        ContentType: ContentTypeJSON
    )));
    return default;
}

public static error RegisterEmbeddedConversions(ж<Scheme> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    {
        var err = s.AddConversionFunc((ж<Object>)nil, (ж<RawExtension>)nil, [GoFunc("RegisterEmbeddedConversions.func1")] (any a, any b, Δconversion.Scope scope) => Convert_runtime_Object_To_runtime_RawExtension(a._<ж<Object>>(), b._<ж<RawExtension>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<RawExtension>)nil, (ж<Object>)nil, [GoFunc("RegisterEmbeddedConversions.func2")] (any a, any b, Δconversion.Scope scope) => Convert_runtime_RawExtension_To_runtime_Object(a._<ж<RawExtension>>(), b._<ж<Object>>(), scope)); if (err != nil) {
            return err;
        }
    }
    return default;
}

} // end runtime_package
