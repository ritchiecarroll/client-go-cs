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

namespace go.k8s.io.apimachinery.pkg.runtime;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using json = global::go.k8s.io.apimachinery.pkg.runtime.serializer.json_package;
using protobuf = global::go.k8s.io.apimachinery.pkg.runtime.serializer.protobuf_package;
using recognizer = global::go.k8s.io.apimachinery.pkg.runtime.serializer.recognizer_package;
using versioning = global::go.k8s.io.apimachinery.pkg.runtime.serializer.versioning_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.runtime.serializer;
using ꓸꓸꓸCodecFactoryOptionsMutator = variadic<serializer_package.CodecFactoryOptionsMutator>;
using ꓸꓸꓸschemaꓸGroupVersion = variadic<global::go.k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersion>;

partial class serializer_package {

internal static slice<runtime.SerializerInfo> newSerializersForScheme(ж<runtime.Scheme> scheme, json.MetaFactory mf, CodecFactoryOptions options) {
    var jsonSerializer = json.NewSerializerWithOptions(
        mf, new runtime.SchemeжObjectCreater(scheme), new runtime.SchemeжObjectTyper(scheme),
        new json.SerializerOptions(Yaml: false, Pretty: false, Strict: options.Strict, StreamingCollectionsEncoding: options.StreamingCollectionsEncodingToJSON));
    var jsonSerializerType = new runtime.SerializerInfo(
        MediaType: runtime.ContentTypeJSON,
        MediaTypeType: "application",
        MediaTypeSubType: "json",
        EncodesAsText: true,
        Serializer: new json.SerializerжSerializer(jsonSerializer),
        StrictSerializer: new json.SerializerжSerializer(json.NewSerializerWithOptions(
            mf, new runtime.SchemeжObjectCreater(scheme), new runtime.SchemeжObjectTyper(scheme),
            new json.SerializerOptions(Yaml: false, Pretty: false, Strict: true, StreamingCollectionsEncoding: options.StreamingCollectionsEncodingToJSON))),
        StreamSerializer: Ꮡ(new runtime.StreamSerializerInfo(
            EncodesAsText: true,
            Serializer: new json.SerializerжSerializer(jsonSerializer),
            Framer: new json_jsonFramerᴠFramer(json.Framer)
        ))
    );
    if (options.Pretty) {
        jsonSerializerType.PrettySerializer = new json.SerializerжSerializer(json.NewSerializerWithOptions(
            mf, new runtime.SchemeжObjectCreater(scheme), new runtime.SchemeжObjectTyper(scheme),
            new json.SerializerOptions(Yaml: false, Pretty: true, Strict: options.Strict)));
    }

    var yamlSerializer = json.NewSerializerWithOptions(
        mf, new runtime.SchemeжObjectCreater(scheme), new runtime.SchemeжObjectTyper(scheme),
        new json.SerializerOptions(Yaml: true, Pretty: false, Strict: options.Strict));
    var strictYAMLSerializer = json.NewSerializerWithOptions(
        mf, new runtime.SchemeжObjectCreater(scheme), new runtime.SchemeжObjectTyper(scheme),
        new json.SerializerOptions(Yaml: true, Pretty: false, Strict: true));
    var protoSerializer = protobuf.NewSerializerWithOptions(new runtime.SchemeжObjectCreater(scheme), new runtime.SchemeжObjectTyper(scheme), new protobuf.SerializerOptions(
        StreamingCollectionsEncoding: options.StreamingCollectionsEncodingToProtobuf
    ));
    var protoRawSerializer = protobuf.NewRawSerializer(new runtime.SchemeжObjectCreater(scheme), new runtime.SchemeжObjectTyper(scheme));

    var serializers = slice<runtime.SerializerInfo>([
        jsonSerializerType,
        new(
            MediaType: runtime.ContentTypeYAML,
            MediaTypeType: "application",
            MediaTypeSubType: "yaml",
            EncodesAsText: true,
            Serializer: new json.SerializerжSerializer(yamlSerializer),
            StrictSerializer: new json.SerializerжSerializer(strictYAMLSerializer)
        ),
        new(
            MediaType: runtime.ContentTypeProtobuf,
            MediaTypeType: "application",
            MediaTypeSubType: "vnd.kubernetes.protobuf",
            Serializer: new protobuf.SerializerжSerializer(protoSerializer),
            StrictSerializer: new protobuf.SerializerжSerializer(protoSerializer),
            StreamSerializer: Ꮡ(new runtime.StreamSerializerInfo(
                Serializer: new protobuf.RawSerializerжSerializer(protoRawSerializer),
                Framer: new protobuf_lengthDelimitedFramerᴠFramer(protobuf.LengthDelimitedFramer)
            ))
        )
    ]);

    foreach (var (_, f) in range(options.serializers)) {
        serializers = append(serializers, f(new runtime.SchemeжObjectCreater(scheme), new runtime.SchemeжObjectTyper(scheme)));
    }

    return serializers;
}

partial struct CodecFactory {
    internal ж<runtime.Scheme> scheme;
    internal runtime.Decoder universal;
    internal slice<runtime.SerializerInfo> accepts;
    internal runtime.Serializer legacySerializer;
}

partial struct CodecFactoryOptions {
    public bool Strict;
    public bool Pretty;
    public bool StreamingCollectionsEncodingToJSON;
    public bool StreamingCollectionsEncodingToProtobuf;
    internal slice<Func<runtime.ObjectCreater, runtime.ObjectTyper, runtime.SerializerInfo>> serializers;
}

public delegate void CodecFactoryOptionsMutator(ж<CodecFactoryOptions> _);

public static void EnablePretty(ж<CodecFactoryOptions> Ꮡoptions) {
    ref var options = ref Ꮡoptions.DerefOrNull();

    options.Pretty = true;
}

public static void DisablePretty(ж<CodecFactoryOptions> Ꮡoptions) {
    ref var options = ref Ꮡoptions.DerefOrNull();

    options.Pretty = false;
}

public static void EnableStrict(ж<CodecFactoryOptions> Ꮡoptions) {
    ref var options = ref Ꮡoptions.DerefOrNull();

    options.Strict = true;
}

public static void DisableStrict(ж<CodecFactoryOptions> Ꮡoptions) {
    ref var options = ref Ꮡoptions.DerefOrNull();

    options.Strict = false;
}

public static CodecFactoryOptionsMutator WithSerializer(Func<runtime.ObjectCreater, runtime.ObjectTyper, runtime.SerializerInfo> f) {
    return [GoFunc("WithSerializer.func1")] (ж<CodecFactoryOptions> options) => {
        options.serializers = append(options.serializers, f);
    };
}

public static CodecFactoryOptionsMutator WithStreamingCollectionEncodingToJSON() {
    return [GoFunc("WithStreamingCollectionEncodingToJSON.func1")] (ж<CodecFactoryOptions> options) => {
        options.StreamingCollectionsEncodingToJSON = true;
    };
}

public static CodecFactoryOptionsMutator WithStreamingCollectionEncodingToProtobuf() {
    return [GoFunc("WithStreamingCollectionEncodingToProtobuf.func1")] (ж<CodecFactoryOptions> options) => {
        options.StreamingCollectionsEncodingToProtobuf = true;
    };
}

public static CodecFactory NewCodecFactory(ж<runtime.Scheme> scheme, params ꓸꓸꓸCodecFactoryOptionsMutator mutatorsʗp) {
    var mutators = mutatorsʗp.sslice();

    ref var options = ref heap<CodecFactoryOptions>(new CodecFactoryOptions(Pretty: true), out var Ꮡoptions);
    foreach (var (_, fn) in range(mutators)) {
        fn(Ꮡoptions);
    }

    var serializers = newSerializersForScheme(scheme, json.DefaultMetaFactory, options);
    return newCodecFactory(scheme, serializers);
}

internal static CodecFactory newCodecFactory(ж<runtime.Scheme> scheme, slice<runtime.SerializerInfo> serializers) {
    var decoders = new slice<runtime.Decoder>(0, len(serializers));
    slice<runtime.SerializerInfo> accepts = default;
    var alreadyAccepted = new map<@string, EmptyStruct>();

    runtime.Serializer legacySerializer = default;
    foreach (var (_, d) in range(serializers)) {
        decoders = append(decoders, (runtime.Decoder)(d.Serializer));
        var (_, ok) = alreadyAccepted[d.MediaType, ꟷ]; if (ok) {
            continue;
        }
        alreadyAccepted[d.MediaType] = new EmptyStruct();

        var acceptedSerializerShallowCopy = d;
        if (d.StreamSerializer != nil) {
            ref var cloned = ref heap<runtime.StreamSerializerInfo>(d.StreamSerializer.Value, out var Ꮡcloned);
            acceptedSerializerShallowCopy.StreamSerializer = Ꮡcloned;
        }
        accepts = append(accepts, acceptedSerializerShallowCopy);

        if (d.MediaType == runtime.ContentTypeJSON) {
            legacySerializer = d.Serializer;
        }
    }
    if (legacySerializer == nil) {
        legacySerializer = serializers[0].Serializer;
    }

    return new CodecFactory(
        scheme: scheme,
        universal: recognizer.NewDecoder(decoders.ꓸꓸꓸ),

        accepts: accepts,

        legacySerializer: legacySerializer
    );
}

internal static runtime.NegotiatedSerializer WithoutConversion⁔(/*this*/ CodecFactory f) {
    return new WithoutConversionCodecFactory(f);
}

internal static slice<runtime.SerializerInfo> SupportedMediaTypes⁔(/*this*/ CodecFactory f) {
    return f.accepts;
}

internal static runtimeꓸCodec LegacyCodec⁔(/*this*/ CodecFactory f, params ꓸꓸꓸschemaꓸGroupVersion versionʗp) {
    var version = versionʗp.slice();

    return versioning.NewDefaultingCodecForScheme(f.scheme, f.legacySerializer, f.universal, new schema_GroupVersionsᴠGroupVersioner(((schema.GroupVersions)version)), runtime.InternalGroupVersioner);
}

internal static runtime.Decoder UniversalDeserializer⁔(/*this*/ CodecFactory f) {
    return f.universal;
}

internal static runtime.Decoder UniversalDecoder⁔(/*this*/ CodecFactory f, params ꓸꓸꓸschemaꓸGroupVersion versionsʗp) {
    var versions = versionsʗp.slice();

    runtime.GroupVersioner versioner = default;
    if (len(versions) == 0) {
        versioner = runtime.InternalGroupVersioner;
    } else {
        versioner = new schema_GroupVersionsᴠGroupVersioner(((schema.GroupVersions)versions));
    }
    return f.CodecForVersions(default, f.universal, default, versioner);
}

internal static runtimeꓸCodec CodecForVersions⁔(/*this*/ CodecFactory f, runtime.Encoder encoder, runtime.Decoder decoder, runtime.GroupVersioner encode, runtime.GroupVersioner decode) {
    if (encode == nil) {
        encode = runtime.DisabledGroupVersioner;
    }
    if (decode == nil) {
        decode = runtime.InternalGroupVersioner;
    }
    return versioning.NewDefaultingCodecForScheme(f.scheme, encoder, decoder, encode, decode);
}

internal static runtime.Decoder DecoderToVersion⁔(/*this*/ CodecFactory f, runtime.Decoder decoder, runtime.GroupVersioner gv) {
    return f.CodecForVersions(default, decoder, default, gv);
}

internal static runtime.Encoder EncoderForVersion⁔(/*this*/ CodecFactory f, runtime.Encoder encoder, runtime.GroupVersioner gv) {
    return f.CodecForVersions(encoder, default, gv, default);
}

partial struct WithoutConversionCodecFactory {
    /*embed*/ public CodecFactory CodecFactory;
}

internal static runtime.Encoder EncoderForVersion⁔(/*this*/ WithoutConversionCodecFactory f, runtime.Encoder serializer, runtime.GroupVersioner version) {
    return new runtime.WithVersionEncoder(
        Version: version,
        Encoder: serializer,
        ObjectTyper: new runtime.SchemeжObjectTyper(f.CodecFactory.scheme)
    );
}

internal static runtime.Decoder DecoderToVersion⁔(/*this*/ WithoutConversionCodecFactory f, runtime.Decoder serializer, runtime.GroupVersioner _) {
    return new runtime.WithoutVersionDecoder(
        Decoder: serializer
    );
}

} // end serializer_package
