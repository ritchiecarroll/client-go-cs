/*
Copyright The Kubernetes Authors.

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

namespace go.k8s.io.client_go.informers;

using v1 = global::go.k8s.io.client_go.informers.flowcontrol.v1_package;
using v1beta1 = global::go.k8s.io.client_go.informers.flowcontrol.v1beta1_package;
using v1beta2 = global::go.k8s.io.client_go.informers.flowcontrol.v1beta2_package;
using v1beta3 = global::go.k8s.io.client_go.informers.flowcontrol.v1beta3_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;

partial class flowcontrol_package {

partial interface Interface {
    v1.Interface V1();
    v1beta1.Interface V1beta1();
    v1beta2.Interface V1beta2();
    v1beta3.Interface V1beta3();
}

partial struct group {
    internal internalinterfaces.SharedInformerFactory factory;
    internal @string @namespace;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static Interface New(internalinterfaces.SharedInformerFactory f, @string @namespace, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return new groupжInterface(Ꮡ(new group(factory: f, @namespace: @namespace, tweakListOptions: tweakListOptions)));
}

internal static v1.Interface V1⁔(/*this*/ ref group g) {
    return v1.New(g.factory, g.@namespace, g.tweakListOptions);
}

internal static v1beta1.Interface V1beta1⁔(/*this*/ ref group g) {
    return v1beta1.New(g.factory, g.@namespace, g.tweakListOptions);
}

internal static v1beta2.Interface V1beta2⁔(/*this*/ ref group g) {
    return v1beta2.New(g.factory, g.@namespace, g.tweakListOptions);
}

internal static v1beta3.Interface V1beta3⁔(/*this*/ ref group g) {
    return v1beta3.New(g.factory, g.@namespace, g.tweakListOptions);
}

} // end flowcontrol_package
