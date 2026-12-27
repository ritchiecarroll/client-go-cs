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

namespace go.k8s.io.client_go.tools;

using errors = errors_package;
using fmt = fmt_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;

partial class reference_package {

public static error ErrNilObject = errors.New("can't reference a nil object");

public static partial (ж<v1.ObjectReference>, error) GetReference(ж<runtime.Scheme> Ꮡscheme, runtime.Object obj) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    if (obj == nil) {
        return (default, ErrNilObject);
    }
    var (@ref, ok) = obj._<ж<v1.ObjectReference>>(ᐧ); if (ok) {
        return (@ref, default);
    }

    metav1.Common listMeta = default;
    var (objectMeta, err) = meta.Accessor(obj);
    if (err != nil) {
        (listMeta, err) = meta.CommonAccessor(obj);
        if (err != nil) {
            return (default, err);
        }
    } else {
        listMeta = v1_ObjectᴠCommon.ᐧFrom(objectMeta);
    }

    var gvk = obj.GetObjectKind().GroupVersionKind();

    if (gvk.Empty()) {
        if (Ꮡscheme == nil) {
            return (default, errors.New("scheme is required to look up gvk"));
        }
        var (gvks, _, errΔ1) = scheme.ObjectKinds(obj);
        if (errΔ1 != nil) {
            return (default, errΔ1);
        }
        if (len(gvks) == 0 || gvks[0].Empty()) {
            return (default, fmt.Errorf("unexpected gvks registered for object %T: %v"u8, obj, gvks));
        }
        gvk = gvks[0];
    }

    ref var kind = ref heap<@string>(gvk.Kind, out var Ꮡkind);
    ref var version = ref heap<@string>(gvk.GroupVersion().String(), out var Ꮡversion);

    if (objectMeta == nil) {
        return (Ꮡ(new v1.ObjectReference(
            Kind: kind,
            APIVersion: version,
            ResourceVersion: listMeta.GetResourceVersion()
        )), default);
    }

    return (Ꮡ(new v1.ObjectReference(
        Kind: kind,
        APIVersion: version,
        Name: objectMeta.GetName(),
        Namespace: objectMeta.GetNamespace(),
        UID: objectMeta.GetUID(),
        ResourceVersion: objectMeta.GetResourceVersion()
    )), default);
}

public static (ж<v1.ObjectReference>, error) GetPartialReference(ж<runtime.Scheme> scheme, runtime.Object obj, @string fieldPath) {
    var (@ref, err) = GetReference(scheme, obj);
    if (err != nil) {
        return (default, err);
    }
    @ref.FieldPath = fieldPath;
    return (@ref, default);
}

} // end reference_package
