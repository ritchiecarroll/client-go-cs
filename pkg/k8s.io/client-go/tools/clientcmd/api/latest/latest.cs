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

namespace go.k8s.io.client_go.tools.clientcmd.api;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using json = global::go.k8s.io.apimachinery.pkg.runtime.serializer.json_package;
using versioning = global::go.k8s.io.apimachinery.pkg.runtime.serializer.versioning_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using api = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using v1 = global::go.k8s.io.client_go.tools.clientcmd.api.v1_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.runtime.serializer;
using global::go.k8s.io.client_go.tools.clientcmd;
using global::go.k8s.io.client_go.tools.clientcmd.api;

partial class latest_package {

public static readonly @string Version = "v1"u8;

public static readonly ж<schema.GroupVersion> ᏑExternalVersion = new StaticBox<schema.GroupVersion>(new schema.GroupVersion(Group: "", Version: "v1"));
public static ref schema.GroupVersion ExternalVersion => ref ((StaticBox<schema.GroupVersion>)ᏑExternalVersion).ValueSlot;

public static readonly @string OldestVersion = "v1"u8;

public static readonly ж<slice<@string>> ᏑVersions = new StaticBox<slice<@string>>(["v1"]);
public static ref slice<@string> Versions => ref ((StaticBox<slice<@string>>)ᏑVersions).ValueSlot;

public static runtimeꓸCodec Codec;
public static ж<runtime.Scheme> Scheme;

internal static void init() {
    Scheme = runtime.NewScheme();
    utilruntime.Must(api.AddToScheme(Scheme));
    utilruntime.Must(v1.AddToScheme(Scheme));
    var yamlSerializer = json.NewSerializerWithOptions(json.DefaultMetaFactory, new runtime.SchemeжObjectCreater(Scheme), new runtime.SchemeжObjectTyper(Scheme), new json.SerializerOptions(Yaml: true));
    Codec = versioning.NewDefaultingCodecForScheme(
        Scheme,
        new json_SerializerжEncoder(yamlSerializer),
        new json_SerializerжDecoder(yamlSerializer),
        new schema_GroupVersionᴠGroupVersioner(new schema.GroupVersion(Version: Version)),
        runtime.InternalGroupVersioner);
}

} // end latest_package
