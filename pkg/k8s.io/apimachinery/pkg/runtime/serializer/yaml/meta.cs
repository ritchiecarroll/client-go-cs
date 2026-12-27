/*
Copyright 2019 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.runtime.serializer;

using fmt = fmt_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using yaml = sigs.k8s.io.yaml_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using sigs.k8s.io;

partial class yaml_package {

public static readonly ж<SimpleMetaFactory> ᏑDefaultMetaFactory = new StaticBox<SimpleMetaFactory>(new SimpleMetaFactory());
public static ref SimpleMetaFactory DefaultMetaFactory => ref ((StaticBox<SimpleMetaFactory>)ᏑDefaultMetaFactory).ValueSlot;

partial struct SimpleMetaFactory {
}

internal static (ж<schema.GroupVersionKind>, error) Interpret⁔(/*this*/ SimpleMetaFactory _, slice<byte> data) {
    ref var gvk = ref heap<runtime.TypeMeta>(new runtime.TypeMeta(), out var Ꮡgvk);
    var errΔ1 = yaml.Unmarshal(data, Ꮡgvk); if (errΔ1 != nil) {
        return (default, fmt.Errorf("could not interpret GroupVersionKind; unmarshal error: %v"u8, errΔ1));
    }
    var (gv, err) = schema.ParseGroupVersion(gvk.APIVersion);
    if (err != nil) {
        return (default, err);
    }
    return (Ꮡ(new schema.GroupVersionKind(Group: gv.Group, Version: gv.Version, Kind: gvk.Kind)), default);
}

} // end yaml_package
