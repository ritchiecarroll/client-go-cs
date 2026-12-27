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

partial struct fakeJobs {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.batch.v1_package.Job>, ж<k8s.io.api.batch.v1_package.JobList>, ж<k8s.io.client_go.applyconfigurations.batch.v1_package.JobApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.batch.v1_package.Job>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.batch.v1_package.JobList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.batch.v1_package.JobApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeBatchV1> Fake;
}

internal static typedbatchv1.JobInterface newFakeJobs(ж<FakeBatchV1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1.SchemeGroupVersion.WithResource("jobs");
    var evalᴛ2 = v1.SchemeGroupVersion.WithKind("Job");
    return new fakeJobsжJobInterface(Ꮡ(new fakeJobs(
        gentype.NewFakeClientWithListAndApply<ж<v1.Job>, ж<v1.JobList>, ж<batchv1.JobApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1.Job>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1.JobList>>, gentype.namedObjectΔshapeDyn<ж<batchv1.JobApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeJobs.func1")] () => Ꮡ(new v1.Job()),
            [GoFunc("newFakeJobs.func2")] () => Ꮡ(new v1.JobList()),
            [GoFunc("newFakeJobs.func3")] (ж<v1.JobList> dst, ж<v1.JobList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeJobs.func4")] (ж<v1.JobList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeJobs.func5")] (ж<v1.JobList> list, slice<ж<v1.Job>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
