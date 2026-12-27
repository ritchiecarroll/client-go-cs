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

namespace go.k8s.io.apimachinery.pkg.api;

using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using time = time_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class equality_package {

public static readonly ж<conversion.Equalities> ᏑSemantic = new StaticBox<conversion.Equalities>(default(conversion.Equalities));
public static ref conversion.Equalities Semantic => ref ((StaticBox<conversion.Equalities>)ᏑSemantic).ValueSlot;
internal static void initᴛSemantic() { Semantic = conversion.EqualitiesOrDie(
    [GoFunc("init.func1")] bool (resource.Quantity a, resource.Quantity b) => a.Cmp(b) == 0,
    [GoFunc("init.func2")] bool (metav1.MicroTime a, metav1.MicroTime b) => a.Time.UTC() == b.Time.UTC(),
    [GoFunc("init.func3")] bool (metav1.Time a, metav1.Time b) => a.ΔTime.UTC() == b.ΔTime.UTC(),
    [GoFunc("init.func4")] bool (metav1.FieldsV1 a, metav1.FieldsV1 b) => a.Equal(b),
    [GoFunc("init.func5")] bool (labels.Selector a, labels.Selector b) => a.String() == b.String(),
    [GoFunc("init.func6")] bool (fields.Selector a, fields.Selector b) => a.String() == b.String()); }

} // end equality_package
