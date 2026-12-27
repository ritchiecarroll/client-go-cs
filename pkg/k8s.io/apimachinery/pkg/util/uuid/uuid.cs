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

namespace go.k8s.io.apimachinery.pkg.util;

using uuid = github.com.google.uuid_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
using github.com.google;
using go.k8s.io.apimachinery.pkg;

partial class uuid_package {

public static types.UID NewUUID() {
    return (types.UID)uuid.New().String();
}

} // end uuid_package
