/*
Copyright 2016 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.runtime;

using fmt = fmt_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using json = global::go.k8s.io.apimachinery.pkg.util.json_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;

partial class testing_package {

partial struct EmbeddedTest {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.runtime_package.TypeMeta TypeMeta;
    public @string ID;
    public runtime.Object Object;
    public runtime.Object EmptyObject;
}

partial struct EmbeddedTestExternal {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.runtime_package.TypeMeta TypeMeta; /*`json:""`*/
    public @string ID; /*`json:"id,omitempty"`*/
    public runtime.RawExtension Object; /*`json:"object,omitempty"`*/
    public runtime.RawExtension EmptyObject; /*`json:"emptyObject,omitempty"`*/
}

partial struct ObjectTest {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.runtime_package.TypeMeta TypeMeta;
    public @string ID;
    public slice<runtime.Object> Items;
}

partial struct ObjectTestExternal {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.runtime_package.TypeMeta TypeMeta; /*`yaml:",inline" json:""`*/
    public @string ID; /*`json:"id,omitempty"`*/
    public slice<runtime.RawExtension> Items; /*`json:"items,omitempty"`*/
}

partial struct InternalSimple {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.runtime_package.TypeMeta TypeMeta; /*`json:""`*/
    public @string TestString; /*`json:"testString"`*/
}

partial struct ExternalSimple {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.runtime_package.TypeMeta TypeMeta; /*`json:""`*/
    public @string TestString; /*`json:"testString"`*/
}

partial struct ExtensionA {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.runtime_package.TypeMeta TypeMeta; /*`json:""`*/
    public @string TestString; /*`json:"testString"`*/
}

partial struct ExtensionB {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.runtime_package.TypeMeta TypeMeta; /*`json:""`*/
    public @string TestString; /*`json:"testString"`*/
}

partial struct ExternalExtensionType {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.runtime_package.TypeMeta TypeMeta; /*`json:""`*/
    public runtime.RawExtension Extension; /*`json:"extension"`*/
}

partial struct InternalExtensionType {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.runtime_package.TypeMeta TypeMeta; /*`json:""`*/
    public runtime.Object Extension; /*`json:"extension"`*/
}

partial struct ExternalOptionalExtensionType {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.runtime_package.TypeMeta TypeMeta; /*`json:""`*/
    public runtime.RawExtension Extension; /*`json:"extension,omitempty"`*/
}

partial struct InternalOptionalExtensionType {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.runtime_package.TypeMeta TypeMeta; /*`json:""`*/
    public runtime.Object Extension; /*`json:"extension,omitempty"`*/
}

partial struct InternalComplex {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.runtime_package.TypeMeta TypeMeta;
    public @string String;
    public nint Integer;
    public int64 Integer64;
    public int64 Int64;
    public bool Bool;
}

partial struct ExternalComplex {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.runtime_package.TypeMeta TypeMeta; /*`json:""`*/
    public @string String; /*`json:"string" description:"testing"`*/
    public nint Integer; /*`json:"int"`*/
    public int64 Integer64; /*`json:",omitempty"`*/
    public int64 Int64;
    public bool Bool; /*`json:"bool"`*/
}

partial struct MyWeirdCustomEmbeddedVersionKindField {
    public @string ID; /*`json:"ID,omitempty"`*/
    public @string APIVersion; /*`json:"myVersionKey,omitempty"`*/
    public @string ObjectKind; /*`json:"myKindKey,omitempty"`*/
    public @string Z; /*`json:"Z,omitempty"`*/
    public uint64 Y; /*`json:"Y,omitempty"`*/
}

partial struct TestType1 {
    /*embed*/ public MyWeirdCustomEmbeddedVersionKindField MyWeirdCustomEmbeddedVersionKindField; /*`json:""`*/
    public @string A; /*`json:"A,omitempty"`*/
    public nint B; /*`json:"B,omitempty"`*/
    public int8 C; /*`json:"C,omitempty"`*/
    public int16 D; /*`json:"D,omitempty"`*/
    public int32 E; /*`json:"E,omitempty"`*/
    public int64 F; /*`json:"F,omitempty"`*/
    public nuint G; /*`json:"G,omitempty"`*/
    public uint8 H; /*`json:"H,omitempty"`*/
    public uint16 I; /*`json:"I,omitempty"`*/
    public uint32 J; /*`json:"J,omitempty"`*/
    public uint64 K; /*`json:"K,omitempty"`*/
    public bool L; /*`json:"L,omitempty"`*/
    public map<@string, nint> M; /*`json:"M,omitempty"`*/
    public map<@string, TestType2> N; /*`json:"N,omitempty"`*/
    public ж<TestType2> O; /*`json:"O,omitempty"`*/
    public slice<TestType2> P; /*`json:"Q,omitempty"`*/
}

partial struct TestType2 {
    public @string A; /*`json:"A,omitempty"`*/
    public nint B; /*`json:"B,omitempty"`*/
}

partial struct ExternalTestType2 {
    public @string A; /*`json:"A,omitempty"`*/
    public nint B; /*`json:"B,omitempty"`*/
}

partial struct ExternalTestType1 {
    /*embed*/ public MyWeirdCustomEmbeddedVersionKindField MyWeirdCustomEmbeddedVersionKindField; /*`json:""`*/
    public @string A; /*`json:"A,omitempty"`*/
    public nint B; /*`json:"B,omitempty"`*/
    public int8 C; /*`json:"C,omitempty"`*/
    public int16 D; /*`json:"D,omitempty"`*/
    public int32 E; /*`json:"E,omitempty"`*/
    public int64 F; /*`json:"F,omitempty"`*/
    public nuint G; /*`json:"G,omitempty"`*/
    public uint8 H; /*`json:"H,omitempty"`*/
    public uint16 I; /*`json:"I,omitempty"`*/
    public uint32 J; /*`json:"J,omitempty"`*/
    public uint64 K; /*`json:"K,omitempty"`*/
    public bool L; /*`json:"L,omitempty"`*/
    public map<@string, nint> M; /*`json:"M,omitempty"`*/
    public map<@string, ExternalTestType2> N; /*`json:"N,omitempty"`*/
    public ж<ExternalTestType2> O; /*`json:"O,omitempty"`*/
    public slice<ExternalTestType2> P; /*`json:"Q,omitempty"`*/
}

partial struct ExternalInternalSame {
    /*embed*/ public MyWeirdCustomEmbeddedVersionKindField MyWeirdCustomEmbeddedVersionKindField; /*`json:""`*/
    public TestType2 A; /*`json:"A,omitempty"`*/
}

partial struct UnversionedType {
    /*embed*/ public MyWeirdCustomEmbeddedVersionKindField MyWeirdCustomEmbeddedVersionKindField; /*`json:""`*/
    public @string A; /*`json:"A,omitempty"`*/
}

partial struct UnknownType {
    /*embed*/ public MyWeirdCustomEmbeddedVersionKindField MyWeirdCustomEmbeddedVersionKindField; /*`json:""`*/
    public @string A; /*`json:"A,omitempty"`*/
}

internal static schema.ObjectKind GetObjectKind⁔(/*this*/ ж<MyWeirdCustomEmbeddedVersionKindField> Ꮡobj) { return new MyWeirdCustomEmbeddedVersionKindFieldжObjectKind(Ꮡobj); }
internal static void SetGroupVersionKind⁔(/*this*/ ref MyWeirdCustomEmbeddedVersionKindField obj, schema.GroupVersionKind gvk) {
    (obj.APIVersion, obj.ObjectKind) = gvk.ToAPIVersionAndKind();
}
internal static schema.GroupVersionKind GroupVersionKind⁔(/*this*/ ref MyWeirdCustomEmbeddedVersionKindField obj) {
    return schema.FromAPIVersionAndKind(obj.APIVersion, obj.ObjectKind);
}

internal static schema.ObjectKind GetObjectKind⁔(/*this*/ ref TestType2 obj) { return schema.EmptyObjectKind; }
internal static schema.ObjectKind GetObjectKind⁔(/*this*/ ref ExternalTestType2 obj) { return schema.EmptyObjectKind; }

partial struct Unstructured {
    public map<@string, any> Object;
}

internal static runtime.Unstructured _ᴛ2ʗ = new UnstructuredжUnstructured(Ꮡ(new Unstructured()));

internal static schema.ObjectKind GetObjectKind⁔(/*this*/ ж<Unstructured> Ꮡobj) { return new UnstructuredжObjectKind(Ꮡobj); }

internal static bool IsList⁔(/*this*/ ref Unstructured obj) {
    if (obj.Object != nil) {
        var (_, ok) = obj.Object["items", ꟷ];
        return ok;
    }
    return false;
}

internal static error EachListItem⁔(/*this*/ ref Unstructured obj, Func<runtime.Object, error> fn) {
    if (obj.Object == nil) {
        return fmt.Errorf("content is not a list"u8);
    }
    var (field, ok) = obj.Object["items", ꟷ];
    if (!ok) {
        return fmt.Errorf("content is not a list"u8);
    }
    (var items, ok) = field._<slice<any>>(ᐧ);
    if (!ok) {
        return default;
    }
    foreach (var (_, item) in range(items)) {
        var (child, okΔ1) = item._<map<@string, any>>(ᐧ);
        if (!okΔ1) {
            return fmt.Errorf("items member is not an object"u8);
        }
        var err = fn(new UnstructuredжObject(Ꮡ(new Unstructured(Object: child)))); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static error EachListItemWithAlloc⁔(/*this*/ ref Unstructured obj, Func<runtime.Object, error> fn) {
    return obj.EachListItem(fn);
}

internal static runtime.Unstructured NewEmptyInstance⁔(/*this*/ ж<Unstructured> Ꮡobj) {
    ref var obj = ref Ꮡobj.DerefOrNull();

    var @out = @new<Unstructured>();
    if (Ꮡobj != nil) {
        @out.SetGroupVersionKind(obj.GroupVersionKind());
    }
    return new UnstructuredжUnstructured(@out);
}

internal static map<@string, any> UnstructuredContent⁔(/*this*/ ref Unstructured obj) {
    if (obj.Object == nil) {
        return new map<@string, any>();
    }
    return obj.Object;
}

internal static void SetUnstructuredContent⁔(/*this*/ ref Unstructured obj, map<@string, any> content) {
    obj.Object = content;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ref Unstructured u) {
    return json.Marshal(u.Object);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<Unstructured> Ꮡu, slice<byte> b) {
    return json.Unmarshal(b, Ꮡu.ᏑObject);
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Unstructured> Ꮡin) {
    return new UnstructuredжObject(Ꮡin.DeepCopy());
}

internal static ж<Unstructured> DeepCopy⁔(/*this*/ ж<Unstructured> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Unstructured>();
    @out.Value = @in;
    @out.Object = runtime.DeepCopyJSON(@in.Object);
    return @out;
}

internal static schema.GroupVersionKind GroupVersionKind⁔(/*this*/ ref Unstructured u) {
    var (apiVersion, ok) = u.Object["apiVersion"]._<@string>(ᐧ);
    if (!ok) {
        return new schema.GroupVersionKind();
    }
    var (gv, err) = schema.ParseGroupVersion(apiVersion);
    if (err != nil) {
        return new schema.GroupVersionKind();
    }
    (var kind, ok) = u.Object["kind"]._<@string>(ᐧ);
    if (ok) {
        return gv.WithKind(kind);
    }
    return new schema.GroupVersionKind();
}

internal static void SetGroupVersionKind⁔(/*this*/ ref Unstructured u, schema.GroupVersionKind gvk) {
    if (u.Object == nil) {
        u.Object = new map<@string, any>();
    }
    var evalᴛ1 = gvk.GroupVersion();
    var evalᴛ2 = evalᴛ1.String();
    u.Object["apiVersion"] = evalᴛ2;
    u.Object["kind"] = gvk.Kind;
}

} // end testing_package
