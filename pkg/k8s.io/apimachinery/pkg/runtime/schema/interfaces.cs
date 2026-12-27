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

namespace go.k8s.io.apimachinery.pkg.runtime;

partial class schema_package {

partial interface ObjectKind {
    void SetGroupVersionKind(GroupVersionKind kind);
    GroupVersionKind GroupVersionKind();
}

public static readonly ж<emptyObjectKind> ᏑEmptyObjectKind = new StaticBox<emptyObjectKind>(new emptyObjectKind());
public static ref emptyObjectKind EmptyObjectKind => ref ((StaticBox<emptyObjectKind>)ᏑEmptyObjectKind).ValueSlot;

public partial struct emptyObjectKind {
}

internal static void SetGroupVersionKind⁔(/*this*/ emptyObjectKind _, GroupVersionKind gvk) { }

internal static GroupVersionKind GroupVersionKind⁔(/*this*/ emptyObjectKind _) { return new GroupVersionKind(); }

} // end schema_package
