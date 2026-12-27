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

global using FieldManager = go.k8s.io.apimachinery.pkg.util.managedfields.internal_package.FieldManager;

namespace go.k8s.io.apimachinery.pkg.util;

using fmt = fmt_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using @internal = global::go.k8s.io.apimachinery.pkg.util.managedfields.internal_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util.managedfields;
using sigs.k8s.io.structured_merge_diff.v6;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class managedfields_package {

public static (ж<FieldManager>, error) NewDefaultFieldManager(TypeConverter typeConverter, runtime.ObjectConvertor objectConverter, runtime.ObjectDefaulter objectDefaulter, runtime.ObjectCreater objectCreater, schema.GroupVersionKind kind, schema.GroupVersion hub, @string subresource, map<fieldpath.APIVersion, fieldpath.Filter> resetFields) {
    var (f, err) = @internal.NewStructuredMergeManager(typeConverter, objectConverter, objectDefaulter, kind.GroupVersion(), hub, resetFields);
    if (err != nil) {
        return (default, fmt.Errorf("failed to create field manager: %v"u8, err));
    }
    return (@internal.NewDefaultFieldManager(f, typeConverter, objectConverter, objectCreater, kind, subresource), default);
}

public static (ж<FieldManager>, error err) NewDefaultCRDFieldManager(TypeConverter typeConverter, runtime.ObjectConvertor objectConverter, runtime.ObjectDefaulter objectDefaulter, runtime.ObjectCreater objectCreater, schema.GroupVersionKind kind, schema.GroupVersion hub, @string subresource, map<fieldpath.APIVersion, fieldpath.Filter> resetFields) {
    error err = default;

    (var f, err) = @internal.NewCRDStructuredMergeManager(typeConverter, objectConverter, objectDefaulter, kind.GroupVersion(), hub, resetFields);
    if (err != nil) {
        return (default, fmt.Errorf("failed to create field manager: %v"u8, err));
    }
    return (@internal.NewDefaultFieldManager(f, typeConverter, objectConverter, objectCreater, kind, subresource), default);
}

public static error ValidateManagedFields(slice<metav1.ManagedFieldsEntry> encodedManagedFields) {
    var (_, err) = @internal.DecodeManagedFields(encodedManagedFields);
    return err;
}

} // end managedfields_package
