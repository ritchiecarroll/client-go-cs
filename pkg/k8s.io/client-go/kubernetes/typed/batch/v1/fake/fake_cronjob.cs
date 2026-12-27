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

namespace go.k8s.io.client_go.kubernetes.typed.batch.v1;

using v1 = global::go.k8s.io.api.batch.v1_package;
using batchv1 = global::go.k8s.io.client_go.applyconfigurations.batch.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedbatchv1 = global::go.k8s.io.client_go.kubernetes.typed.batch.v1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeCronJobs {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.batch.v1_package.CronJob>, ж<k8s.io.api.batch.v1_package.CronJobList>, ж<k8s.io.client_go.applyconfigurations.batch.v1_package.CronJobApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.batch.v1_package.CronJob>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.batch.v1_package.CronJobList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.batch.v1_package.CronJobApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeBatchV1> Fake;
}

internal static typedbatchv1.CronJobInterface newFakeCronJobs(ж<FakeBatchV1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1.SchemeGroupVersion.WithResource("cronjobs");
    var evalᴛ2 = v1.SchemeGroupVersion.WithKind("CronJob");
    return new fakeCronJobsжCronJobInterface(Ꮡ(new fakeCronJobs(
        gentype.NewFakeClientWithListAndApply<ж<v1.CronJob>, ж<v1.CronJobList>, ж<batchv1.CronJobApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1.CronJob>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1.CronJobList>>, gentype.namedObjectΔshapeDyn<ж<batchv1.CronJobApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeCronJobs.func1")] () => Ꮡ(new v1.CronJob()),
            [GoFunc("newFakeCronJobs.func2")] () => Ꮡ(new v1.CronJobList()),
            [GoFunc("newFakeCronJobs.func3")] (ж<v1.CronJobList> dst, ж<v1.CronJobList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeCronJobs.func4")] (ж<v1.CronJobList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeCronJobs.func5")] (ж<v1.CronJobList> list, slice<ж<v1.CronJob>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
