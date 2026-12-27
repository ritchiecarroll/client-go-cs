/*
Copyright 2021 The Kubernetes Authors.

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

namespace go.k8s.io.kube_openapi.pkg;

using spec = global::go.k8s.io.kube_openapi.pkg.validation.spec_package;
using global::go.k8s.io.kube_openapi.pkg.validation;

partial class spec3_package {

partial struct Components {
    public map<@string, ж<spec.Schema>> Schemas; /*`json:"schemas,omitempty"`*/
    public SecuritySchemes SecuritySchemes; /*`json:"securitySchemes,omitempty"`*/
    public map<@string, ж<Response>> Responses; /*`json:"responses,omitempty"`*/
    public map<@string, ж<Parameter>> Parameters; /*`json:"parameters,omitempty"`*/
    public map<@string, ж<Example>> Examples; /*`json:"examples,omitempty"`*/
    public map<@string, ж<RequestBody>> RequestBodies; /*`json:"requestBodies,omitempty"`*/
    public map<@string, ж<Link>> Links; /*`json:"links,omitempty"`*/
    public map<@string, ж<Header>> Headers; /*`json:"headers,omitempty"`*/
}

partial struct SecuritySchemes /*map[@string, ж<SecurityScheme>]*/;

} // end spec3_package
