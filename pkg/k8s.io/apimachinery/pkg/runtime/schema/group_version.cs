/*
Copyright 2015 The Kubernetes Authors.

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

using fmt = fmt_package;
using strings = strings_package;

partial class schema_package {

public static (ж<GroupVersionResource>, GroupResource) ParseResourceArg(@string arg) {
    ж<GroupVersionResource> gvr = default;
    if (strings.Count(arg, ".") >= 2) {
        var s = strings.SplitN(arg, ".", 3);
        gvr = Ꮡ(new GroupVersionResource(Group: s[2], Version: s[1], Resource: s[0]));
    }

    return (gvr, ParseGroupResource(arg));
}

public static (ж<GroupVersionKind>, GroupKind) ParseKindArg(@string arg) {
    ж<GroupVersionKind> gvk = default;
    if (strings.Count(arg, ".") >= 2) {
        var s = strings.SplitN(arg, ".", 3);
        gvk = Ꮡ(new GroupVersionKind(Group: s[2], Version: s[1], Kind: s[0]));
    }

    return (gvk, ParseGroupKind(arg));
}

partial struct GroupResource {
    public @string Group;
    public @string Resource;
}

internal static GroupVersionResource WithVersion⁔(/*this*/ GroupResource gr, @string version) {
    return new GroupVersionResource(Group: gr.Group, Version: version, Resource: gr.Resource);
}

internal static bool Empty⁔(/*this*/ GroupResource gr) {
    return len(gr.Group) == 0 && len(gr.Resource) == 0;
}

internal static @string String⁔(/*this*/ GroupResource gr) {
    if (len(gr.Group) == 0) {
        return gr.Resource;
    }
    return gr.Resource + "."u8 + gr.Group;
}

public static GroupKind ParseGroupKind(@string gk) {
    nint i = strings.Index(gk, ".");
    if (i == -1) {
        return new GroupKind(Kind: gk);
    }

    return new GroupKind(Group: gk.slice(i + 1), Kind: gk.slice(0, i));
}

public static GroupResource ParseGroupResource(@string gr) {
    nint i = strings.Index(gr, "."); if (i >= 0) {
        return new GroupResource(Group: gr.slice(i + 1), Resource: gr.slice(0, i));
    }
    return new GroupResource(Resource: gr);
}

partial struct GroupVersionResource {
    public @string Group;
    public @string Version;
    public @string Resource;
}

internal static bool Empty⁔(/*this*/ GroupVersionResource gvr) {
    return len(gvr.Group) == 0 && len(gvr.Version) == 0 && len(gvr.Resource) == 0;
}

internal static GroupResource GroupResource⁔(/*this*/ GroupVersionResource gvr) {
    return new GroupResource(Group: gvr.Group, Resource: gvr.Resource);
}

internal static GroupVersion GroupVersion⁔(/*this*/ GroupVersionResource gvr) {
    return new GroupVersion(Group: gvr.Group, Version: gvr.Version);
}

internal static @string String⁔(/*this*/ GroupVersionResource gvr) {
    return strings.Join([gvr.Group, "/", gvr.Version, ", Resource=", gvr.Resource], "");
}

partial struct GroupKind {
    public @string Group;
    public @string Kind;
}

internal static bool Empty⁔(/*this*/ GroupKind gk) {
    return len(gk.Group) == 0 && len(gk.Kind) == 0;
}

internal static GroupVersionKind WithVersion⁔(/*this*/ GroupKind gk, @string version) {
    return new GroupVersionKind(Group: gk.Group, Version: version, Kind: gk.Kind);
}

internal static @string String⁔(/*this*/ GroupKind gk) {
    if (len(gk.Group) == 0) {
        return gk.Kind;
    }
    return gk.Kind + "."u8 + gk.Group;
}

partial struct GroupVersionKind {
    public @string Group;
    public @string Version;
    public @string Kind;
}

internal static bool Empty⁔(/*this*/ GroupVersionKind gvk) {
    return len(gvk.Group) == 0 && len(gvk.Version) == 0 && len(gvk.Kind) == 0;
}

internal static GroupKind GroupKind⁔(/*this*/ GroupVersionKind gvk) {
    return new GroupKind(Group: gvk.Group, Kind: gvk.Kind);
}

internal static GroupVersion GroupVersion⁔(/*this*/ GroupVersionKind gvk) {
    return new GroupVersion(Group: gvk.Group, Version: gvk.Version);
}

internal static @string String⁔(/*this*/ GroupVersionKind gvk) {
    return gvk.Group + "/"u8 + gvk.Version + ", Kind="u8 + gvk.Kind;
}

partial struct GroupVersion {
    public @string Group;
    public @string Version;
}

internal static bool Empty⁔(/*this*/ GroupVersion gv) {
    return len(gv.Group) == 0 && len(gv.Version) == 0;
}

internal static @string String⁔(/*this*/ GroupVersion gv) {
    if (len(gv.Group) > 0) {
        return gv.Group + "/"u8 + gv.Version;
    }
    return gv.Version;
}

internal static @string Identifier⁔(/*this*/ GroupVersion gv) {
    return gv.String();
}

internal static (GroupVersionKind target, bool ok) KindForGroupVersionKinds⁔(/*this*/ GroupVersion gv, slice<GroupVersionKind> kinds) {
    foreach (var (_, gvk) in range(kinds)) {
        if (gvk.Group == gv.Group && gvk.Version == gv.Version) {
            return (gvk, true);
        }
    }
    foreach (var (_, gvk) in range(kinds)) {
        if (gvk.Group == gv.Group) {
            return (gv.WithKind(gvk.Kind), true);
        }
    }
    return (new GroupVersionKind(), false);
}

public static (GroupVersion, error) ParseGroupVersion(@string gv) {
    if ((len(gv) == 0) || (gv == "/"u8)) {
        return (new GroupVersion(), default);
    }

    switch (strings.Count(gv, "/")) {
    case 0: {
        return (new GroupVersion("", gv), default);
    }
    case 1: {
        nint i = strings.Index(gv, "/");
        return (new GroupVersion(gv.slice(0, i), gv.slice(i + 1)), default);
    }
    default: {
        return (new GroupVersion(), fmt.Errorf("unexpected GroupVersion string: %v"u8, gv));
    }}

}

internal static GroupVersionKind WithKind⁔(/*this*/ GroupVersion gv, @string kind) {
    return new GroupVersionKind(Group: gv.Group, Version: gv.Version, Kind: kind);
}

internal static GroupVersionResource WithResource⁔(/*this*/ GroupVersion gv, @string resource) {
    return new GroupVersionResource(Group: gv.Group, Version: gv.Version, Resource: resource);
}

partial struct GroupVersions /*[]GroupVersion*/;

internal static @string Identifier⁔(/*this*/ GroupVersions gvs) {
    var groupVersions = new slice<@string>(0, len(gvs));
    foreach (var i in range(len(gvs))) {
        groupVersions = append(groupVersions, gvs[i].String());
    }
    return fmt.Sprintf("[%s]"u8, strings.Join(groupVersions, ","));
}

internal static (GroupVersionKind, bool) KindForGroupVersionKinds⁔(/*this*/ GroupVersions gvs, slice<GroupVersionKind> kinds) {
    slice<GroupVersionKind> targets = default;
    foreach (var (_, gv) in range<GroupVersion>(gvs)) {
        var (target, ok) = gv.KindForGroupVersionKinds(kinds);
        if (!ok) {
            continue;
        }
        targets = append(targets, target);
    }
    if (len(targets) == 1) {
        return (targets[0], true);
    }
    if (len(targets) > 1) {
        return (bestMatch(kinds, targets), true);
    }
    return (new GroupVersionKind(), false);
}

internal static GroupVersionKind bestMatch(slice<GroupVersionKind> kinds, slice<GroupVersionKind> targets) {
    foreach (var (_, gvk) in range(targets)) {
        foreach (var (_, k) in range(kinds)) {
            if (k == gvk) {
                return k;
            }
        }
    }
    return targets[0];
}

internal static (@string, @string) ToAPIVersionAndKind⁔(/*this*/ GroupVersionKind gvk) {
    if (gvk.Empty()) {
        return ("", "");
    }
    return (gvk.GroupVersion().String(), gvk.Kind);
}

public static GroupVersionKind FromAPIVersionAndKind(@string apiVersion, @string kind) {
    var (gv, err) = ParseGroupVersion(apiVersion); if (err == nil) {
        return new GroupVersionKind(Group: gv.Group, Version: gv.Version, Kind: kind);
    }
    return new GroupVersionKind(Kind: kind);
}

} // end schema_package
