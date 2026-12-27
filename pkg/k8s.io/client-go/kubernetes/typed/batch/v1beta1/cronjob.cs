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

namespace go.k8s.io.client_go.kubernetes.typed.batch;

using context = context_package;
using batchv1beta1 = global::go.k8s.io.api.batch.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsbatchv1beta1 = global::go.k8s.io.client_go.applyconfigurations.batch.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta1_package {

partial interface CronJobsGetter {
    CronJobInterface CronJobs(@string @namespace);
}

partial interface CronJobInterface {
    (ж<batchv1beta1.CronJob>, error) Create(context.Context ctx, ж<batchv1beta1.CronJob> cronJob, v1.CreateOptions opts);
    (ж<batchv1beta1.CronJob>, error) Update(context.Context ctx, ж<batchv1beta1.CronJob> cronJob, v1.UpdateOptions opts);
    (ж<batchv1beta1.CronJob>, error) UpdateStatus(context.Context ctx, ж<batchv1beta1.CronJob> cronJob, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<batchv1beta1.CronJob>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<batchv1beta1.CronJobList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<batchv1beta1.CronJob> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<batchv1beta1.CronJob> result, error err) Apply(context.Context ctx, ж<applyconfigurationsbatchv1beta1.CronJobApplyConfiguration> cronJob, v1.ApplyOptions opts);
    (ж<batchv1beta1.CronJob> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationsbatchv1beta1.CronJobApplyConfiguration> cronJob, v1.ApplyOptions opts);
}

partial struct cronJobs {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.batch.v1beta1_package.CronJob>, ж<k8s.io.api.batch.v1beta1_package.CronJobList>, ж<k8s.io.client_go.applyconfigurations.batch.v1beta1_package.CronJobApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.batch.v1beta1_package.CronJob>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.batch.v1beta1_package.CronJobList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.batch.v1beta1_package.CronJobApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<cronJobs> newCronJobs(ж<BatchV1beta1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<batchv1beta1.CronJob>, gentype.objectWithMetaΔshapeDyn<ж<batchv1beta1.CronJob>>>();
    return Ꮡ(new cronJobs(
        gentype.NewClientWithListAndApply<ж<batchv1beta1.CronJob>, ж<batchv1beta1.CronJobList>, ж<applyconfigurationsbatchv1beta1.CronJobApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<batchv1beta1.CronJob>>, gentype.runtimeꓸObjectΔshapeDyn<ж<batchv1beta1.CronJobList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsbatchv1beta1.CronJobApplyConfiguration>>>(
            "cronjobs",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newCronJobs.func1")] () => Ꮡ(new batchv1beta1.CronJob()),
            [GoFunc("newCronJobs.func2")] () => Ꮡ(new batchv1beta1.CronJobList()),
            evalᴛ2)
    ));
}

} // end v1beta1_package
