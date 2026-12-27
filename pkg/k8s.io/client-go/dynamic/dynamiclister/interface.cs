/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.dynamic;

using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;

partial class dynamiclister_package {

partial interface Lister {
    (slice<ж<unstructured.Unstructured>> ret, error err) List(labels.Selector selector);
    (ж<unstructured.Unstructured>, error) Get(@string name);
    NamespaceLister Namespace(@string @namespace);
}

partial interface NamespaceLister {
    (slice<ж<unstructured.Unstructured>> ret, error err) List(labels.Selector selector);
    (ж<unstructured.Unstructured>, error) Get(@string name);
}

} // end dynamiclister_package
