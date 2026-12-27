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

namespace go.k8s.io.client_go.kubernetes.typed.storage;

using context = context_package;
using storagev1 = global::go.k8s.io.api.storage.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsstoragev1 = global::go.k8s.io.client_go.applyconfigurations.storage.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial interface CSIDriversGetter {
    CSIDriverInterface CSIDrivers();
}

partial interface CSIDriverInterface {
    (ж<storagev1.CSIDriver>, error) Create(context.Context ctx, ж<storagev1.CSIDriver> cSIDriver, metav1.CreateOptions opts);
    (ж<storagev1.CSIDriver>, error) Update(context.Context ctx, ж<storagev1.CSIDriver> cSIDriver, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<storagev1.CSIDriver>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<storagev1.CSIDriverList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<storagev1.CSIDriver> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<storagev1.CSIDriver> result, error err) Apply(context.Context ctx, ж<applyconfigurationsstoragev1.CSIDriverApplyConfiguration> cSIDriver, metav1.ApplyOptions opts);
}

partial struct cSIDrivers {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.storage.v1_package.CSIDriver>, ж<k8s.io.api.storage.v1_package.CSIDriverList>, ж<k8s.io.client_go.applyconfigurations.storage.v1_package.CSIDriverApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.storage.v1_package.CSIDriver>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.storage.v1_package.CSIDriverList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.storage.v1_package.CSIDriverApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<cSIDrivers> newCSIDrivers(ж<StorageV1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<storagev1.CSIDriver>, gentype.objectWithMetaΔshapeDyn<ж<storagev1.CSIDriver>>>();
    return Ꮡ(new cSIDrivers(
        gentype.NewClientWithListAndApply<ж<storagev1.CSIDriver>, ж<storagev1.CSIDriverList>, ж<applyconfigurationsstoragev1.CSIDriverApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<storagev1.CSIDriver>>, gentype.runtimeꓸObjectΔshapeDyn<ж<storagev1.CSIDriverList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsstoragev1.CSIDriverApplyConfiguration>>>(
            "csidrivers",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newCSIDrivers.func1")] () => Ꮡ(new storagev1.CSIDriver()),
            [GoFunc("newCSIDrivers.func2")] () => Ꮡ(new storagev1.CSIDriverList()),
            evalᴛ2)
    ));
}

} // end v1_package
