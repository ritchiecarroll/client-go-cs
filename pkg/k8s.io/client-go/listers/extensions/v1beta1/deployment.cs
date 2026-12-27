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

namespace go.k8s.io.client_go.listers.extensions;

using extensionsv1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;

partial class v1beta1_package {

partial interface DeploymentLister {
    (slice<ж<extensionsv1beta1.Deployment>> ret, error err) List(labels.Selector selector);
    DeploymentNamespaceLister Deployments(@string @namespace);
}

partial struct deploymentLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.extensions.v1beta1_package.Deployment>> ResourceIndexer;
}

public static DeploymentLister NewDeploymentLister(cache.Indexer indexer) {
    return new deploymentListerжDeploymentLister(Ꮡ(new deploymentLister(listers.New<ж<extensionsv1beta1.Deployment>, listers.runtimeꓸObjectΔshapeDyn<ж<extensionsv1beta1.Deployment>>>(indexer, extensionsv1beta1.Resource("deployment")))));
}

internal static DeploymentNamespaceLister Deployments⁔(/*this*/ ref deploymentLister s, @string @namespace) {
    return new deploymentNamespaceLister(listers.NewNamespaced<ж<extensionsv1beta1.Deployment>, listers.runtimeꓸObjectΔshapeDyn<ж<extensionsv1beta1.Deployment>>>(s.ResourceIndexer, @namespace));
}

partial interface DeploymentNamespaceLister {
    (slice<ж<extensionsv1beta1.Deployment>> ret, error err) List(labels.Selector selector);
    (ж<extensionsv1beta1.Deployment>, error) Get(@string name);
}

partial struct deploymentNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.extensions.v1beta1_package.Deployment>> ResourceIndexer;
}

} // end v1beta1_package
