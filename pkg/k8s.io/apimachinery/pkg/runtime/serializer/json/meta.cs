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

namespace go.k8s.io.apimachinery.pkg.runtime.serializer;

using json = encoding.json_package;
using fmt = fmt_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class json_package {

partial interface MetaFactory {
    (ж<schema.GroupVersionKind>, error) Interpret(slice<byte> data);
}

public static readonly ж<SimpleMetaFactory> ᏑDefaultMetaFactory = new StaticBox<SimpleMetaFactory>(new SimpleMetaFactory());
public static ref SimpleMetaFactory DefaultMetaFactory => ref ((StaticBox<SimpleMetaFactory>)ᏑDefaultMetaFactory).ValueSlot;

partial struct SimpleMetaFactory {
}

internal partial struct Interpret_findKind /*dyn*/ {
    public @string APIVersion; /*`json:"apiVersion,omitempty"`*/
    public @string Kind; /*`json:"kind,omitempty"`*/
}

internal static (ж<schema.GroupVersionKind>, error) Interpret⁔(/*this*/ SimpleMetaFactory _, slice<byte> data) {
    ref var findKind = ref heap<Interpret_findKind>(new Interpret_findKind(), out var ᏑfindKind);
    var errΔ1 = json.Unmarshal(data, ᏑfindKind); if (errΔ1 != nil) {
        return (default, fmt.Errorf("couldn't get version/kind; json parse error: %v"u8, errΔ1));
    }
    var (gv, err) = schema.ParseGroupVersion(findKind.APIVersion);
    if (err != nil) {
        return (default, err);
    }
    return (Ꮡ(new schema.GroupVersionKind(Group: gv.Group, Version: gv.Version, Kind: findKind.Kind)), default);
}

} // end json_package
