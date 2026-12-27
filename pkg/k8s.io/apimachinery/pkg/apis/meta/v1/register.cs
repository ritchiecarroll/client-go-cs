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

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;

partial class v1_package {

public static readonly @string GroupName = "meta.k8s.io"u8;

internal static readonly ж<runtime.SchemeBuilder> ᏑschemeBuilder = new StaticBox<runtime.SchemeBuilder>(default(runtime.SchemeBuilder));
internal static ref runtime.SchemeBuilder schemeBuilder => ref ((StaticBox<runtime.SchemeBuilder>)ᏑschemeBuilder).ValueSlot;
internal static ж<runtime.SchemeBuilder> localSchemeBuilder = ᏑschemeBuilder;

public static readonly ж<schema.GroupVersion> ᏑSchemeGroupVersion = new StaticBox<schema.GroupVersion>(new schema.GroupVersion(Group: GroupName, Version: "v1"));
public static ref schema.GroupVersion SchemeGroupVersion => ref ((StaticBox<schema.GroupVersion>)ᏑSchemeGroupVersion).ValueSlot;

public static readonly ж<schema.GroupVersion> ᏑUnversioned = new StaticBox<schema.GroupVersion>(new schema.GroupVersion(Group: "", Version: "v1"));
public static ref schema.GroupVersion Unversioned => ref ((StaticBox<schema.GroupVersion>)ᏑUnversioned).ValueSlot;

public static readonly @string WatchEventKind = "WatchEvent"u8;

public static schema.GroupKind Kind(@string kind) {
    return SchemeGroupVersion.WithKind(kind).GroupKind();
}

internal static ж<runtime.Scheme> scheme = runtime.NewScheme();

public static runtime.ParameterCodec ParameterCodec = runtime.NewParameterCodec(scheme);

[GoLazy] partial class lazyᴛoptionsTypes { internal static slice<runtime.Object> optionsTypes = [new ListOptionsжObject(Ꮡ(new ListOptions())), new GetOptionsжObject(Ꮡ(new GetOptions())), new DeleteOptionsжObject(Ꮡ(new DeleteOptions())), new CreateOptionsжObject(Ꮡ(new CreateOptions())), new UpdateOptionsжObject(Ꮡ(new UpdateOptions())), new PatchOptionsжObject(Ꮡ(new PatchOptions()))
]; }

public static void AddToGroupVersion(ж<runtime.Scheme> Ꮡscheme, schema.GroupVersion groupVersion) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    scheme.AddKnownTypeWithName(groupVersion.WithKind(WatchEventKind), new WatchEventжObject(Ꮡ(new WatchEvent())));
    scheme.AddKnownTypeWithName(
        new schema.GroupVersion(Group: groupVersion.Group, Version: runtime.APIVersionInternal).WithKind(WatchEventKind),
        new InternalEventжObject(Ꮡ(new InternalEvent(new watch.Event()))));
    scheme.AddKnownTypes(groupVersion, optionsTypes.ꓸꓸꓸ);
    scheme.AddUnversionedTypes(Unversioned,
        new StatusжObject(Ꮡ(new Status())),
        new APIVersionsжObject(Ꮡ(new APIVersions())),
        new APIGroupListжObject(Ꮡ(new APIGroupList())),
        new APIGroupжObject(Ꮡ(new APIGroup())),
        new APIResourceListжObject(Ꮡ(new APIResourceList())));

    utilruntime.Must(RegisterConversions(Ꮡscheme));
    utilruntime.Must(RegisterDefaults(Ꮡscheme));
}

public static error AddMetaToScheme(ж<runtime.Scheme> Ꮡscheme) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    scheme.AddKnownTypes(SchemeGroupVersion,
        new TableжObject(Ꮡ(new Table())),
        new TableOptionsжObject(Ꮡ(new TableOptions())),
        new PartialObjectMetadataжObject(Ꮡ(new PartialObjectMetadata())),
        new PartialObjectMetadataListжObject(Ꮡ(new PartialObjectMetadataList())));

    return default;
}

internal static void init() {
    scheme.AddUnversionedTypes(SchemeGroupVersion, optionsTypes.ꓸꓸꓸ);

    utilruntime.Must(AddMetaToScheme(scheme));

    utilruntime.Must(RegisterDefaults(scheme));
}

} // end v1_package
