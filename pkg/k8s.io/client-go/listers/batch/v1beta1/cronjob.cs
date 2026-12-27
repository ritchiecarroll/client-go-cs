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

using batchv1beta1 = global::go.k8s.io.api.batch.v1beta1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1beta1 = global::go.k8s.io.api.batch.v1beta1_package;

partial class v1beta1_package {

partial interface CronJobLister {
    (slice<ж<batchv1beta1.CronJob>> ret, error err) List(labels.Selector selector);
    CronJobNamespaceLister CronJobs(@string @namespace);
}

partial struct cronJobLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.batch.v1beta1_package.CronJob>> ResourceIndexer;
}

public static CronJobLister NewCronJobLister(cache.Indexer indexer) {
    return new cronJobListerжCronJobLister(Ꮡ(new cronJobLister(listers.New<ж<batchv1beta1.CronJob>, listers.runtimeꓸObjectΔshapeDyn<ж<batchv1beta1.CronJob>>>(indexer, batchv1beta1.Resource("cronjob")))));
}

internal static CronJobNamespaceLister CronJobs⁔(/*this*/ ref cronJobLister s, @string @namespace) {
    return new cronJobNamespaceLister(listers.NewNamespaced<ж<batchv1beta1.CronJob>, listers.runtimeꓸObjectΔshapeDyn<ж<batchv1beta1.CronJob>>>(s.ResourceIndexer, @namespace));
}

partial interface CronJobNamespaceLister {
    (slice<ж<batchv1beta1.CronJob>> ret, error err) List(labels.Selector selector);
    (ж<batchv1beta1.CronJob>, error) Get(@string name);
}

partial struct cronJobNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.batch.v1beta1_package.CronJob>> ResourceIndexer;
}

} // end v1beta1_package
