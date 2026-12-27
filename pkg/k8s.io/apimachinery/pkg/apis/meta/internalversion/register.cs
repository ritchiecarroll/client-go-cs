/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using metav1beta1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1beta1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1beta1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1beta1_package;

partial class internalversion_package {

public static readonly @string GroupName = "meta.k8s.io"u8;

public static readonly ж<runtime.SchemeBuilder> ᏑSchemeBuilder = new StaticBox<runtime.SchemeBuilder>(default(runtime.SchemeBuilder));
public static ref runtime.SchemeBuilder SchemeBuilder => ref ((StaticBox<runtime.SchemeBuilder>)ᏑSchemeBuilder).ValueSlot;
internal static ж<runtime.SchemeBuilder> localSchemeBuilder = ᏑSchemeBuilder;
public static readonly ж<Func<ж<runtime.Scheme>, error>> ᏑAddToScheme = new StaticBox<Func<ж<runtime.Scheme>, error>>(localSchemeBuilder.AddToScheme);
public static ref Func<ж<runtime.Scheme>, error> AddToScheme => ref ((StaticBox<Func<ж<runtime.Scheme>, error>>)ᏑAddToScheme).ValueSlot;

public static readonly ж<schema.GroupVersion> ᏑSchemeGroupVersion = new StaticBox<schema.GroupVersion>(new schema.GroupVersion(Group: GroupName, Version: runtime.APIVersionInternal));
public static ref schema.GroupVersion SchemeGroupVersion => ref ((StaticBox<schema.GroupVersion>)ᏑSchemeGroupVersion).ValueSlot;

public static schema.GroupKind Kind(@string kind) {
    return SchemeGroupVersion.WithKind(kind).GroupKind();
}

internal static error addToGroupVersion(ж<runtime.Scheme> Ꮡscheme) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    {
        var err = scheme.AddIgnoredConversionType(Ꮡ(new metav1.TypeMeta()), Ꮡ(new metav1.TypeMeta())); if (err != nil) {
            return err;
        }
    }
    scheme.AddKnownTypes(SchemeGroupVersion,
        new ListOptionsжObject(Ꮡ(new ListOptions())),
        new metav1.GetOptionsжObject(Ꮡ(new metav1.GetOptions())),
        new metav1.DeleteOptionsжObject(Ꮡ(new metav1.DeleteOptions())),
        new metav1.CreateOptionsжObject(Ꮡ(new metav1.CreateOptions())),
        new metav1.UpdateOptionsжObject(Ꮡ(new metav1.UpdateOptions())));
    scheme.AddKnownTypes(SchemeGroupVersion,
        new metav1.TableжObject(Ꮡ(new metav1.Table())),
        new metav1.TableOptionsжObject(Ꮡ(new metav1.TableOptions())),
        new metav1.PartialObjectMetadataжObject(Ꮡ(new v1beta1ꓸPartialObjectMetadata())),
        new metav1beta1.PartialObjectMetadataListжObject(Ꮡ(new metav1beta1.PartialObjectMetadataList())));
    {
        var err = metav1beta1.AddMetaToScheme(Ꮡscheme); if (err != nil) {
            return err;
        }
    }
    {
        var err = metav1.AddMetaToScheme(Ꮡscheme); if (err != nil) {
            return err;
        }
    }
    scheme.AddUnversionedTypes(SchemeGroupVersion,
        new metav1.DeleteOptionsжObject(Ꮡ(new metav1.DeleteOptions())),
        new metav1.CreateOptionsжObject(Ꮡ(new metav1.CreateOptions())),
        new metav1.UpdateOptionsжObject(Ꮡ(new metav1.UpdateOptions())));

    metav1.AddToGroupVersion(Ꮡscheme, metav1.SchemeGroupVersion);
    {
        var err = metav1beta1.RegisterConversions(Ꮡscheme); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static void init() {
    localSchemeBuilder.Register(addToGroupVersion);
}

} // end internalversion_package
