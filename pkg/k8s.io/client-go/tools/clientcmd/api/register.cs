/*
Copyright 2014 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools.clientcmd;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class api_package {

public static readonly ж<schema.GroupVersion> ᏑSchemeGroupVersion = new StaticBox<schema.GroupVersion>(new schema.GroupVersion(Group: "", Version: runtime.APIVersionInternal));
public static ref schema.GroupVersion SchemeGroupVersion => ref ((StaticBox<schema.GroupVersion>)ᏑSchemeGroupVersion).ValueSlot;

public static readonly ж<runtime.SchemeBuilder> ᏑSchemeBuilder = new StaticBox<runtime.SchemeBuilder>(default(runtime.SchemeBuilder));
public static ref runtime.SchemeBuilder SchemeBuilder => ref ((StaticBox<runtime.SchemeBuilder>)ᏑSchemeBuilder).ValueSlot;
internal static void initᴛSchemeBuilder() { SchemeBuilder = runtime.NewSchemeBuilder(addKnownTypes); }
public static readonly ж<Func<ж<runtime.Scheme>, error>> ᏑAddToScheme = new StaticBox<Func<ж<runtime.Scheme>, error>>(default(Func<ж<runtime.Scheme>, error>));
public static ref Func<ж<runtime.Scheme>, error> AddToScheme => ref ((StaticBox<Func<ж<runtime.Scheme>, error>>)ᏑAddToScheme).ValueSlot;
internal static void initᴛAddToScheme() { AddToScheme = ᏑSchemeBuilder.AddToScheme; }

internal static error addKnownTypes(ж<runtime.Scheme> Ꮡscheme) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    scheme.AddKnownTypes(SchemeGroupVersion,
        new ConfigжObject(Ꮡ(new Config())));
    return default;
}

internal static schema.ObjectKind GetObjectKind⁔(/*this*/ ж<Config> Ꮡobj) { return new ConfigжObjectKind(Ꮡobj); }
internal static void SetGroupVersionKind⁔(/*this*/ ref Config obj, schema.GroupVersionKind gvk) {
    (obj.APIVersion, obj.Kind) = gvk.ToAPIVersionAndKind();
}
internal static schema.GroupVersionKind GroupVersionKind⁔(/*this*/ ref Config obj) {
    return schema.FromAPIVersionAndKind(obj.APIVersion, obj.Kind);
}

} // end api_package
