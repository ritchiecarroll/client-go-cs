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

namespace go.k8s.io.client_go;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using cbor = global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor_package;
using json = global::go.k8s.io.apimachinery.pkg.runtime.serializer.json_package;
using features = global::go.k8s.io.client_go.features_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.runtime.serializer;
using global::go.k8s.io.client_go;

partial class dynamic_package {

internal static ж<runtime.Scheme> basicScheme = runtime.NewScheme();
internal static ж<runtime.Scheme> parameterScheme = runtime.NewScheme();
internal static runtime.ParameterCodec dynamicParameterCodec = runtime.NewParameterCodec(parameterScheme);

internal static schema.GroupVersion versionV1 = new schema.GroupVersion(Version: "v1");

internal static void init() {
    metav1.AddToGroupVersion(basicScheme, versionV1);
    metav1.AddToGroupVersion(parameterScheme, versionV1);
}

internal static partial basicNegotiatedSerializer newBasicNegotiatedSerializer() {
    var supportedMediaTypes = slice<runtime.SerializerInfo>([
        new(
            MediaType: "application/json",
            MediaTypeType: "application",
            MediaTypeSubType: "json",
            EncodesAsText: true,
            Serializer: new json.SerializerжSerializer(json.NewSerializerWithOptions(json.DefaultMetaFactory, new unstructuredCreater(new runtime.SchemeжObjectCreater(basicScheme)), new unstructuredTyper(new runtime.SchemeжObjectTyper(basicScheme)), new json.SerializerOptions())),
            PrettySerializer: new json.SerializerжSerializer(json.NewSerializerWithOptions(json.DefaultMetaFactory, new unstructuredCreater(new runtime.SchemeжObjectCreater(basicScheme)), new unstructuredTyper(new runtime.SchemeжObjectTyper(basicScheme)), new json.SerializerOptions(Pretty: true))),
            StreamSerializer: Ꮡ(new runtime.StreamSerializerInfo(
                EncodesAsText: true,
                Serializer: new json.SerializerжSerializer(json.NewSerializerWithOptions(json.DefaultMetaFactory, new runtime.SchemeжObjectCreater(basicScheme), new runtime.SchemeжObjectTyper(basicScheme), new json.SerializerOptions())),
                Framer: new json_jsonFramerᴠFramer(json.Framer)
            ))
        )
    ]);
    if (features.FeatureGates().Enabled(features.ClientsAllowCBOR)) {
        var evalᴛ1 = new unstructuredCreater(new runtime.SchemeжObjectCreater(basicScheme));
        var evalᴛ2 = new unstructuredTyper(new runtime.SchemeжObjectTyper(basicScheme));
        var evalᴛ3 = cbor.NewSerializer(evalᴛ1, evalᴛ2);
        var evalᴛ4 = cbor.Transcode(false);
        supportedMediaTypes = append(supportedMediaTypes, new runtime.SerializerInfo(
            MediaType: "application/cbor",
            MediaTypeType: "application",
            MediaTypeSubType: "cbor",
            Serializer: evalᴛ3,
            StreamSerializer: Ꮡ(new runtime.StreamSerializerInfo(
                Serializer: cbor.NewSerializer(new runtime.SchemeжObjectCreater(basicScheme), new runtime.SchemeжObjectTyper(basicScheme), evalᴛ4),
                Framer: cbor.NewFramer()
            ))
        ));
    }
    return new basicNegotiatedSerializer(supportedMediaTypes: supportedMediaTypes);
}

partial struct basicNegotiatedSerializer {
    internal slice<runtime.SerializerInfo> supportedMediaTypes;
}

internal static slice<runtime.SerializerInfo> SupportedMediaTypes⁔(/*this*/ basicNegotiatedSerializer s) {
    return s.supportedMediaTypes;
}

internal static runtime.Encoder EncoderForVersion⁔(/*this*/ basicNegotiatedSerializer s, runtime.Encoder encoder, runtime.GroupVersioner gv) {
    return new runtime.WithVersionEncoder(
        Version: gv,
        Encoder: encoder,
        ObjectTyper: new permissiveTyper(new runtime.SchemeжObjectTyper(basicScheme))
    );
}

internal static runtime.Decoder DecoderToVersion⁔(/*this*/ basicNegotiatedSerializer s, runtime.Decoder decoder, runtime.GroupVersioner gv) {
    return decoder;
}

partial struct unstructuredCreater {
    internal runtime.ObjectCreater nested;
}

internal static partial (runtime.Object, error) New⁔(/*this*/ unstructuredCreater c, schema.GroupVersionKind kind) {
    var (@out, err) = c.nested.New(kind);
    if (err == nil) {
        return (@out, default);
    }
    @out = new unstructured.Unstructuredжruntime_Object(Ꮡ(new unstructured.Unstructured()));
    @out.GetObjectKind().SetGroupVersionKind(kind);
    return (@out, default);
}

partial struct unstructuredTyper {
    internal runtime.ObjectTyper nested;
}

internal static partial (slice<schema.GroupVersionKind>, bool, error) ObjectKinds⁔(/*this*/ unstructuredTyper t, runtime.Object obj) {
    var (kinds, unversioned, err) = t.nested.ObjectKinds(obj);
    if (err == nil) {
        return (kinds, unversioned, default);
    }
    var (_, ok) = obj._<runtime.Unstructured>(ᐧ); if (ok && !obj.GetObjectKind().GroupVersionKind().Empty()) {
        return (slice<schema.GroupVersionKind>([obj.GetObjectKind().GroupVersionKind()]), false, default);
    }
    return (default, false, err);
}

internal static bool Recognizes⁔(/*this*/ unstructuredTyper t, schema.GroupVersionKind gvk) {
    return true;
}

partial struct permissiveTyper {
    internal runtime.ObjectTyper nested;
}

internal static partial (slice<schema.GroupVersionKind>, bool, error) ObjectKinds⁔(/*this*/ permissiveTyper t, runtime.Object obj) {
    var (kinds, unversioned, err) = t.nested.ObjectKinds(obj);
    if (err == nil) {
        return (kinds, unversioned, default);
    }
    var (_, ok) = obj._<runtime.Unstructured>(ᐧ); if (ok) {
        return (slice<schema.GroupVersionKind>([obj.GetObjectKind().GroupVersionKind()]), false, default);
    }
    return (default, false, err);
}

internal static bool Recognizes⁔(/*this*/ permissiveTyper t, schema.GroupVersionKind gvk) {
    return true;
}

} // end dynamic_package
