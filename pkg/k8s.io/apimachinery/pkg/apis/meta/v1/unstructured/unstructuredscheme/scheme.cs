/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured;

using fmt = fmt_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using json = global::go.k8s.io.apimachinery.pkg.runtime.serializer.json_package;
using versioning = global::go.k8s.io.apimachinery.pkg.runtime.serializer.versioning_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.runtime.serializer;

partial class unstructuredscheme_package {

internal static ж<runtime.Scheme> scheme = runtime.NewScheme();

public static runtime.NegotiatedSerializer NewUnstructuredNegotiatedSerializer() {
    var evalᴛ1 = NewUnstructuredObjectTyper();
    var evalᴛ2 = NewUnstructuredCreator();
    return new unstructuredNegotiatedSerializer(
        scheme: scheme,
        typer: evalᴛ1,
        creator: evalᴛ2
    );
}

partial struct unstructuredNegotiatedSerializer {
    internal ж<runtime.Scheme> scheme;
    internal runtime.ObjectTyper typer;
    internal runtime.ObjectCreater creator;
}

internal static slice<runtime.SerializerInfo> SupportedMediaTypes⁔(/*this*/ unstructuredNegotiatedSerializer s) {
    var evalᴛ1 = json.NewSerializerWithOptions(json.DefaultMetaFactory, s.creator, s.typer, new json.SerializerOptions());
    var evalᴛ2 = json.NewSerializerWithOptions(json.DefaultMetaFactory, s.creator, s.typer, new json.SerializerOptions(Pretty: true));
    var evalᴛ3 = json.NewSerializerWithOptions(json.DefaultMetaFactory, s.creator, s.typer, new json.SerializerOptions());
    var evalᴛ4 = json.NewSerializerWithOptions(json.DefaultMetaFactory, s.creator, s.typer, new json.SerializerOptions(Yaml: true));
    return slice<runtime.SerializerInfo>([
        new(
            MediaType: "application/json",
            MediaTypeType: "application",
            MediaTypeSubType: "json",
            EncodesAsText: true,
            Serializer: new json.SerializerжSerializer(evalᴛ1),
            PrettySerializer: new json.SerializerжSerializer(evalᴛ2),
            StreamSerializer: Ꮡ(new runtime.StreamSerializerInfo(
                EncodesAsText: true,
                Serializer: new json.SerializerжSerializer(evalᴛ3),
                Framer: new json_jsonFramerᴠFramer(json.Framer)
            ))
        ),
        new(
            MediaType: "application/yaml",
            MediaTypeType: "application",
            MediaTypeSubType: "yaml",
            EncodesAsText: true,
            Serializer: new json.SerializerжSerializer(evalᴛ4)
        )
    ]);
}

internal static runtime.Encoder EncoderForVersion⁔(/*this*/ unstructuredNegotiatedSerializer s, runtime.Encoder encoder, runtime.GroupVersioner gv) {
    return versioning.NewDefaultingCodecForScheme(s.scheme, encoder, default, gv, default);
}

internal static runtime.Decoder DecoderToVersion⁔(/*this*/ unstructuredNegotiatedSerializer s, runtime.Decoder decoder, runtime.GroupVersioner gv) {
    return versioning.NewDefaultingCodecForScheme(s.scheme, default, decoder, default, gv);
}

partial struct unstructuredObjectTyper {
}

public static runtime.ObjectTyper NewUnstructuredObjectTyper() {
    return new unstructuredObjectTyper();
}

internal static partial (slice<schema.GroupVersionKind>, bool, error) ObjectKinds⁔(/*this*/ unstructuredObjectTyper t, runtime.Object obj) {
    var (_, ok) = obj._<runtime.Unstructured>(ᐧ); if (!ok) {
        return (default, false, fmt.Errorf("cannot type %T"u8, obj));
    }
    var gvk = obj.GetObjectKind().GroupVersionKind();
    if (len(gvk.Kind) == 0) {
        return (default, false, runtime.NewMissingKindErr("object has no kind field "));
    }
    if (len(gvk.Version) == 0) {
        return (default, false, runtime.NewMissingVersionErr("object has no apiVersion field"));
    }

    return (slice<schema.GroupVersionKind>([obj.GetObjectKind().GroupVersionKind()]), false, default);
}

internal static bool Recognizes⁔(/*this*/ unstructuredObjectTyper t, schema.GroupVersionKind gvk) {
    return true;
}

partial struct unstructuredCreator {
}

public static runtime.ObjectCreater NewUnstructuredCreator() {
    return new unstructuredCreator();
}

internal static (runtime.Object, error) New⁔(/*this*/ unstructuredCreator c, schema.GroupVersionKind kind) {
    var ret = Ꮡ(new unstructured.Unstructured());
    ret.SetGroupVersionKind(kind);
    return (new unstructured.Unstructuredжruntime_Object(ret), default);
}

partial struct unstructuredDefaulter {
}

public static runtime.ObjectDefaulter NewUnstructuredDefaulter() {
    return new unstructuredDefaulter();
}

internal static void Default⁔(/*this*/ unstructuredDefaulter d, runtime.Object @in) {
}

} // end unstructuredscheme_package
