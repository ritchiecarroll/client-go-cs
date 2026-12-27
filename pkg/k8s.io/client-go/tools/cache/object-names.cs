/*
Copyright 2023 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools;

using types = global::go.k8s.io.apimachinery.pkg.types_package;
using global::go.k8s.io.apimachinery.pkg;

partial class cache_package {

partial struct ObjectName {
    public @string Namespace;
    public @string Name;
}

public static ObjectName NewObjectName(@string @namespace, @string name) {
    return new ObjectName(Namespace: @namespace, Name: name);
}

internal static (@string @namespace, @string name) Parts⁔(/*this*/ ObjectName objName) {
    return (objName.Namespace, objName.Name);
}

internal static @string String⁔(/*this*/ ObjectName objName) {
    if (len(objName.Namespace) > 0) {
        return objName.Namespace + "/"u8 + objName.Name;
    }
    return objName.Name;
}

public static (ObjectName, error) ParseObjectName(@string str) {
    ObjectName objName = default;
    error err = default;
    (objName.Namespace, objName.Name, err) = SplitMetaNamespaceKey(str);
    return (objName, err);
}

public static ObjectName NamespacedNameAsObjectName(types.NamespacedName nn) {
    return NewObjectName(nn.Namespace, nn.Name);
}

internal static types.NamespacedName AsNamespacedName⁔(/*this*/ ObjectName objName) {
    return new types.NamespacedName(Namespace: objName.Namespace, Name: objName.Name);
}

} // end cache_package
