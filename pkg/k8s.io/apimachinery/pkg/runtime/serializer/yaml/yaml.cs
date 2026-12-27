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

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using yaml = global::go.k8s.io.apimachinery.pkg.util.yaml_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;

partial class yaml_package {

partial struct yamlSerializer {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.runtime_package.Serializer Serializer;
}

internal static runtime.Serializer _ᴛ1ʗ = new yamlSerializer();

public static runtime.Serializer NewDecodingSerializer(runtime.Serializer jsonSerializer) {
    return new yamlSerializerжSerializer(Ꮡ(new yamlSerializer(jsonSerializer)));
}

internal static partial (runtime.Object, ж<schema.GroupVersionKind>, error) Decode⁔(/*this*/ yamlSerializer c, slice<byte> data, ж<schema.GroupVersionKind> gvk, runtime.Object into) {
    var (@out, err) = yaml.ToJSON(data);
    if (err != nil) {
        return (default, default, err);
    }
    data = @out;
    return c.Serializer.Decode(data, gvk, into);
}

} // end yaml_package
