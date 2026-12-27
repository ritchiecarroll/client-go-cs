/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util.managedfields;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using io = io_package;
using sigs.k8s.io.structured_merge_diff.v6;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class internal_package {

public static readonly ж<metav1.FieldsV1> ᏑEmptyFields = new StaticBox<metav1.FieldsV1>(default(metav1.FieldsV1));
public static ref metav1.FieldsV1 EmptyFields => ref ((StaticBox<metav1.FieldsV1>)ᏑEmptyFields).ValueSlot;
internal static void initᴛEmptyFields() { EmptyFields = func([GoFunc("init.func1")] metav1.FieldsV1 () => {
    var (f, err) = SetToFields(fieldpath.NewSet().Value);
    if (err != nil) {
        throw panic("should never happen");
    }
    return f;
})(); }

public static (fieldpath.Set s, error err) FieldsToSet(metav1.FieldsV1 fʗp) {
    fieldpath.Set s = default;
    error err = default;
    ref var f = ref heap(fʗp, out var Ꮡf);

    err = s.FromJSON(Ꮡf.GetRawReader());
    return (s, err);
}

public static (metav1.FieldsV1 f, error err) SetToFields(fieldpath.Set sʗp) {
    ref var f = ref heap(new metav1.FieldsV1(), out var Ꮡf);
    error err = default;
    ref var s = ref heap(sʗp, out var Ꮡs);

    (var raw, err) = Ꮡs.ToJSON();
    Ꮡf.SetRawBytes(raw);
    return (f, err);
}

} // end internal_package
