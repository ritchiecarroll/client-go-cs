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

namespace go.k8s.io.apimachinery.pkg.apis.meta.internalversion;

using internalversion = global::go.k8s.io.apimachinery.pkg.apis.meta.internalversion_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class scheme_package {

public static ж<runtime.Scheme> Scheme = runtime.NewScheme();

public static readonly ж<serializer.CodecFactory> ᏑCodecs = new StaticBox<serializer.CodecFactory>(serializer.NewCodecFactory(Scheme));
public static ref serializer.CodecFactory Codecs => ref ((StaticBox<serializer.CodecFactory>)ᏑCodecs).ValueSlot;

public static runtime.ParameterCodec ParameterCodec = runtime.NewParameterCodec(Scheme);

internal static void init() {
    utilruntime.Must(internalversion.AddToScheme(Scheme));
}

} // end scheme_package
