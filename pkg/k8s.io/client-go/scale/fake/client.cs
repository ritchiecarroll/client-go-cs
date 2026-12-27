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

namespace go.k8s.io.client_go.scale;

using context = context_package;
using autoscalingapi = global::go.k8s.io.api.autoscaling.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using scale = global::go.k8s.io.client_go.scale_package;
using testing = global::go.k8s.io.client_go.testing_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

partial class fake_package {

partial struct FakeScaleClient {
    /*embed*/ public global::go.k8s.io.client_go.testing_package.Fake Fake;
}

internal static scale.ScaleInterface Scales⁔(/*this*/ ж<FakeScaleClient> Ꮡf, @string @namespace) {
    return new fakeNamespacedScaleClientжScaleInterface(Ꮡ(new fakeNamespacedScaleClient(
        @namespace: @namespace,
        fake: Ꮡf.ᏑFake
    )));
}

partial struct fakeNamespacedScaleClient {
    internal @string @namespace;
    internal ж<testing.Fake> fake;
}

internal static (ж<autoscalingapi.Scale>, error) Get⁔(/*this*/ ref fakeNamespacedScaleClient f, context.Context ctx, schema.GroupResource resource, @string name, metav1.GetOptions opts) {
    var evalᴛ1 = resource.WithVersion("");
    var evalᴛ2 = testing.NewGetSubresourceAction(evalᴛ1, f.@namespace, "scale", name);
    var (obj, err) = f.fake.Invokes(new testing_GetActionImplᴠAction(evalᴛ2), new autoscalingapi.ScaleжObject(Ꮡ(new autoscalingapi.Scale())));

    if (err != nil) {
        return (default, err);
    }

    return (obj._<ж<autoscalingapi.Scale>>(), err);
}

internal static (ж<autoscalingapi.Scale>, error) Update⁔(/*this*/ ref fakeNamespacedScaleClient f, context.Context ctx, schema.GroupResource resource, ж<autoscalingapi.Scale> scale, metav1.UpdateOptions opts) {
    var evalᴛ1 = resource.WithVersion("");
    var evalᴛ2 = testing.NewUpdateSubresourceAction(evalᴛ1, "scale", f.@namespace, new autoscalingapi.ScaleжObject(scale));
    var (obj, err) = f.fake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ2), new autoscalingapi.ScaleжObject(Ꮡ(new autoscalingapi.Scale())));

    if (err != nil) {
        return (default, err);
    }

    return (obj._<ж<autoscalingapi.Scale>>(), err);
}

internal static (ж<autoscalingapi.Scale>, error) Patch⁔(/*this*/ ref fakeNamespacedScaleClient f, context.Context ctx, schema.GroupVersionResource gvr, @string name, types.PatchType pt, slice<byte> patch, metav1.PatchOptions opts) {
    var evalᴛ1 = testing.NewPatchSubresourceAction(gvr, f.@namespace, name, pt, patch, "scale");
    var (obj, err) = f.fake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ1), new autoscalingapi.ScaleжObject(Ꮡ(new autoscalingapi.Scale())));

    if (err != nil) {
        return (default, err);
    }

    return (obj._<ж<autoscalingapi.Scale>>(), err);
}

} // end fake_package
