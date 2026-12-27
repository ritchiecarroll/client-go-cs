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

namespace go.k8s.io.client_go.scale.scheme;

using autoscalingapiv1 = global::go.k8s.io.api.autoscaling.v1_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

partial class autoscalingv1_package {

public static readonly @string GroupName = "autoscaling";

public static readonly ж<schema.GroupVersion> ᏑSchemeGroupVersion = new StaticBox<schema.GroupVersion>(new schema.GroupVersion(Group: GroupName, Version: "v1"));
public static ref schema.GroupVersion SchemeGroupVersion => ref ((StaticBox<schema.GroupVersion>)ᏑSchemeGroupVersion).ValueSlot;

public static schema.GroupResource Resource(@string resource) {
    return SchemeGroupVersion.WithResource(resource).GroupResource();
}

internal static ж<runtime.SchemeBuilder> localSchemeBuilder = autoscalingapiv1.ᏑSchemeBuilder;
public static readonly ж<Func<ж<runtime.Scheme>, error>> ᏑAddToScheme = new StaticBox<Func<ж<runtime.Scheme>, error>>(localSchemeBuilder.AddToScheme);
public static ref Func<ж<runtime.Scheme>, error> AddToScheme => ref ((StaticBox<Func<ж<runtime.Scheme>, error>>)ᏑAddToScheme).ValueSlot;

internal static void init() {
    localSchemeBuilder.Register();
}

} // end autoscalingv1_package
