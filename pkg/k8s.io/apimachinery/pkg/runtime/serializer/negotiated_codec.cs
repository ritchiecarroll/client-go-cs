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

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;

partial class serializer_package {

partial struct negotiatedSerializerWrapper {
    internal runtime.SerializerInfo info;
}

public static runtime.NegotiatedSerializer NegotiatedSerializerWrapper(runtime.SerializerInfo info) {
    return new negotiatedSerializerWrapperжNegotiatedSerializer(Ꮡ(new negotiatedSerializerWrapper(info)));
}

internal static slice<runtime.SerializerInfo> SupportedMediaTypes⁔(/*this*/ ref negotiatedSerializerWrapper n) {
    return [n.info];
}

internal static runtime.Encoder EncoderForVersion⁔(/*this*/ ref negotiatedSerializerWrapper n, runtime.Encoder e, runtime.GroupVersioner _) {
    return e;
}

internal static runtime.Decoder DecoderToVersion⁔(/*this*/ ref negotiatedSerializerWrapper n, runtime.Decoder d, runtime.GroupVersioner _gv) {
    return d;
}

} // end serializer_package
