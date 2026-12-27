/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.api;

using fmt = fmt_package;
using mime = mime_package;
using os = os_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using runtimeserializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using recognizer = global::go.k8s.io.apimachinery.pkg.runtime.serializer.recognizer_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.runtime.serializer;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using ꓸꓸꓸInstallFunc = variadic<apitesting_package.InstallFunc>;
using ꓸꓸꓸInstallOrDieFunc = variadic<apitesting_package.InstallOrDieFunc>;
using ꓸꓸꓸschemaꓸGroupVersion = variadic<global::go.k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersion>;

partial class apitesting_package {

internal static @string testCodecMediaType;
internal static @string testStorageCodecMediaType;

public static runtimeꓸCodec TestCodec(runtimeserializer.CodecFactory codecs, params ꓸꓸꓸschemaꓸGroupVersion gvsʗp) {
    var gvs = gvsʗp.slice();

    if (len(testCodecMediaType) != 0) {
        var (serializerInfo, ok) = runtime.SerializerInfoForMediaType(codecs.SupportedMediaTypes(), testCodecMediaType);
        if (!ok) {
            throw panic(fmt.Sprintf("no serializer for %s"u8, testCodecMediaType));
        }
        return codecs.CodecForVersions(serializerInfo.Serializer, codecs.UniversalDeserializer(), new schema_GroupVersionsᴠGroupVersioner(((schema.GroupVersions)gvs)), default);
    }
    return codecs.LegacyCodec(gvs.ꓸꓸꓸ);
}

public static runtimeꓸCodec TestStorageCodec(runtimeserializer.CodecFactory codecs, params ꓸꓸꓸschemaꓸGroupVersion gvsʗp) {
    var gvs = gvsʗp.slice();

    if (len(testStorageCodecMediaType) != 0) {
        var (serializerInfo, ok) = runtime.SerializerInfoForMediaType(codecs.SupportedMediaTypes(), testStorageCodecMediaType);
        if (!ok) {
            throw panic(fmt.Sprintf("no serializer for %s"u8, testStorageCodecMediaType));
        }

        var serializer = serializerInfo.Serializer;
        if (!serializerInfo.EncodesAsText) {
            serializer = runtime.NewBase64Serializer(serializer, serializer);
        }

        var decoder = recognizer.NewDecoder(serializer, codecs.UniversalDeserializer());
        return codecs.CodecForVersions(serializer, decoder, new schema_GroupVersionsᴠGroupVersioner(((schema.GroupVersions)gvs)), default);
    }
    return codecs.LegacyCodec(gvs.ꓸꓸꓸ);
}

internal static void init() {
    error err = default;
    @string apiMediaType = os.Getenv("KUBE_TEST_API_TYPE"); if (len(apiMediaType) > 0) {
        (testCodecMediaType, _, err) = mime.ParseMediaType(apiMediaType);
        if (err != nil) {
            throw panic(err);
        }
    }

    @string storageMediaType = os.Getenv("KUBE_TEST_API_STORAGE_TYPE"); if (len(storageMediaType) > 0) {
        (testStorageCodecMediaType, _, err) = mime.ParseMediaType(storageMediaType);
        if (err != nil) {
            throw panic(err);
        }
    }
}

public delegate void InstallOrDieFunc(ж<runtime.Scheme> scheme);

public static (ж<runtime.Scheme>, runtimeserializer.CodecFactory) SchemeForInstallOrDie(params ꓸꓸꓸInstallOrDieFunc installFnsʗp) {
    var installFns = installFnsʗp.sslice();

    var scheme = runtime.NewScheme();
    var codecFactory = runtimeserializer.NewCodecFactory(scheme);
    foreach (var (_, installFn) in range(installFns)) {
        installFn(scheme);
    }

    return (scheme, codecFactory);
}

public delegate error InstallFunc(ж<runtime.Scheme> scheme);

public static (ж<runtime.Scheme>, runtimeserializer.CodecFactory) SchemeForOrDie(params ꓸꓸꓸInstallFunc installFnsʗp) {
    var installFns = installFnsʗp.sslice();

    var scheme = runtime.NewScheme();
    var codecFactory = runtimeserializer.NewCodecFactory(scheme);
    foreach (var (_, installFn) in range(installFns)) {
        var err = installFn(scheme); if (err != nil) {
            throw panic(err);
        }
    }

    return (scheme, codecFactory);
}

} // end apitesting_package
