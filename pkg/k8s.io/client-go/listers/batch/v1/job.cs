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

namespace go.k8s.io.client_go.listers.batch;

using batchv1 = global::go.k8s.io.api.batch.v1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1 = global::go.k8s.io.api.batch.v1_package;

partial class v1_package {

partial interface JobLister :
    JobListerExpansion
{
    (slice<ж<batchv1.Job>> ret, error err) List(labels.Selector selector);
    JobNamespaceLister Jobs(@string @namespace);
}

partial struct jobLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.batch.v1_package.Job>> ResourceIndexer;
}

public static JobLister NewJobLister(cache.Indexer indexer) {
    return new jobListerжJobLister(Ꮡ(new jobLister(listers.New<ж<batchv1.Job>, listers.runtimeꓸObjectΔshapeDyn<ж<batchv1.Job>>>(indexer, batchv1.Resource("job")))));
}

internal static JobNamespaceLister Jobs⁔(/*this*/ ref jobLister s, @string @namespace) {
    return new jobNamespaceLister(listers.NewNamespaced<ж<batchv1.Job>, listers.runtimeꓸObjectΔshapeDyn<ж<batchv1.Job>>>(s.ResourceIndexer, @namespace));
}

partial interface JobNamespaceLister {
    (slice<ж<batchv1.Job>> ret, error err) List(labels.Selector selector);
    (ж<batchv1.Job>, error) Get(@string name);
}

partial struct jobNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.batch.v1_package.Job>> ResourceIndexer;
}

} // end v1_package
