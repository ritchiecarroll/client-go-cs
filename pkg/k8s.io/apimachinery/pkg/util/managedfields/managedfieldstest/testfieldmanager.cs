/*
Copyright 2022 The Kubernetes Authors.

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
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using testing = global::go.k8s.io.apimachinery.pkg.util.managedfields.@internal.testing_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.apimachinery.pkg.util.managedfields.@internal;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using Δinternal = global::go.k8s.io.apimachinery.pkg.util.managedfields.internal_package;

partial class managedfieldstest_package {

partial interface TestFieldManager {
    @string APIVersion();
    void Reset();
    runtime.Object Live();
    error Apply(runtime.Object obj, @string manager, bool force);
    error Update(runtime.Object obj, @string manager);
    slice<metav1.ManagedFieldsEntry> ManagedFields();
}

public static partial TestFieldManager NewTestFieldManager(Δinternal.TypeConverter typeConverter, schema.GroupVersionKind gvk) {
    return new testing_TestFieldManagerImplжTestFieldManager(testing.NewTestFieldManagerImpl(typeConverter, gvk, "", default));
}

public static partial TestFieldManager NewTestFieldManagerSubresource(Δinternal.TypeConverter typeConverter, schema.GroupVersionKind gvk, @string subresource) {
    return new testing_TestFieldManagerImplжTestFieldManager(testing.NewTestFieldManagerImpl(typeConverter, gvk, subresource, default));
}

public static ж<Δinternal.FieldManager> NewFakeFieldManager(Δinternal.TypeConverter typeConverter, schema.GroupVersionKind gvk) {
    var (ffm, err) = managedfields.NewDefaultFieldManager(
        typeConverter,
        new testing.FakeObjectConvertorжObjectConvertor(Ꮡ(new testing.FakeObjectConvertor())),
        new testing.FakeObjectDefaulterжObjectDefaulter(Ꮡ(new testing.FakeObjectDefaulter())),
        new testing.FakeObjectCreaterжObjectCreater(Ꮡ(new testing.FakeObjectCreater())),
        gvk,
        gvk.GroupVersion(),
        "",
        default);
    if (err != nil) {
        throw panic(err);
    }
    return ffm;
}

} // end managedfieldstest_package
