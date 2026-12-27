/*
Copyright 2016 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg;

using fmt = fmt_package;
using reflect = reflect_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using json = global::go.k8s.io.apimachinery.pkg.util.json_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;
using ꓸꓸꓸschemaꓸGroupVersionKind = variadic<global::go.k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersionKind>;

partial class runtime_package {

public static error CheckCodec(Codec c, Object internalType, params ꓸꓸꓸschemaꓸGroupVersionKind externalTypesʗp) {
    var externalTypes = externalTypesʗp.sslice();

    {
        var (_, err) = Encode(c, internalType); if (err != nil) {
            return fmt.Errorf("internal type not encodable: %v"u8, err);
        }
    }
    foreach (var (_, et) in range(externalTypes)) {
        ref var typeMeta = ref heap<TypeMeta>(new TypeMeta(
            Kind: et.Kind,
            APIVersion: et.GroupVersion().String()
        ), out var ᏑtypeMeta);
        var (exBytes, err) = json.Marshal(ᏑtypeMeta);
        if (err != nil) {
            return err;
        }
        (var obj, err) = Decode(c, exBytes);
        if (err != nil) {
            return fmt.Errorf("external type %s not interpretable: %v"u8, et, err);
        }
        if (!AreEqual(reflect.TypeOf(obj), reflect.TypeOf(internalType))) {
            return fmt.Errorf("decode of external type %s produced: %#v"u8, et, obj);
        }
        err = DecodeInto(c, exBytes, internalType); if (err != nil) {
            return fmt.Errorf("external type %s not convertible to internal type: %v"u8, et, err);
        }
    }
    return default;
}

} // end runtime_package
