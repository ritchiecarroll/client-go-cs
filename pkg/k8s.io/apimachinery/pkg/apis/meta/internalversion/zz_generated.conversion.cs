/*
Copyright The Kubernetes Authors.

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

using @unsafe = unsafe_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using global::go.k8s.io.apimachinery.pkg;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;

partial class internalversion_package {

internal static void initΔ1() {
    localSchemeBuilder.Register(RegisterConversions);
}

public static error RegisterConversions(ж<runtime.Scheme> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    {
        var err = s.AddGeneratedConversionFunc((ж<List>)nil, (ж<v1.List>)nil, [GoFunc("RegisterConversions.func1")] (any a, any b, conversion.Scope scope) => Convert_internalversion_List_To_v1_List(a._<ж<List>>(), b._<ж<v1.List>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<v1.List>)nil, (ж<List>)nil, [GoFunc("RegisterConversions.func2")] (any a, any b, conversion.Scope scope) => Convert_v1_List_To_internalversion_List(a._<ж<v1.List>>(), b._<ж<List>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<ListOptions>)nil, (ж<v1.ListOptions>)nil, [GoFunc("RegisterConversions.func3")] (any a, any b, conversion.Scope scope) => Convert_internalversion_ListOptions_To_v1_ListOptions(a._<ж<ListOptions>>(), b._<ж<v1.ListOptions>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<v1.ListOptions>)nil, (ж<ListOptions>)nil, [GoFunc("RegisterConversions.func4")] (any a, any b, conversion.Scope scope) => Convert_v1_ListOptions_To_internalversion_ListOptions(a._<ж<v1.ListOptions>>(), b._<ж<ListOptions>>(), scope)); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static error autoConvert_internalversion_List_To_v1_List(ж<List> Ꮡin, ж<v1.List> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.ListMeta = @in.ListMeta;
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<runtime.RawExtension>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            var err = runtime.Convert_runtime_Object_To_runtime_RawExtension(Ꮡ((inΔ1.ValueSlot), i), Ꮡ((outΔ1.ValueSlot), i), s); if (err != nil) {
                return err;
            }
        }
    } else {
        @out.Items = default;
    }
    return default;
}

public static error Convert_internalversion_List_To_v1_List(ж<List> @in, ж<v1.List> @out, conversion.Scope s) {
    return autoConvert_internalversion_List_To_v1_List(@in, @out, s);
}

internal static error autoConvert_v1_List_To_internalversion_List(ж<v1.List> Ꮡin, ж<List> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.ListMeta = @in.ListMeta;
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<runtime.Object>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            var err = runtime.Convert_runtime_RawExtension_To_runtime_Object(Ꮡ((inΔ1.ValueSlot), i), Ꮡ((outΔ1.ValueSlot), i), s); if (err != nil) {
                return err;
            }
        }
    } else {
        @out.Items = default;
    }
    return default;
}

public static error Convert_v1_List_To_internalversion_List(ж<v1.List> @in, ж<List> @out, conversion.Scope s) {
    return autoConvert_v1_List_To_internalversion_List(@in, @out, s);
}

internal static error autoConvert_internalversion_ListOptions_To_v1_ListOptions(ж<ListOptions> Ꮡin, ж<v1.ListOptions> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    {
        var err = v1.Convert_labels_Selector_To_string(Ꮡin.ᏑLabelSelector, Ꮡout.ᏑLabelSelector, s); if (err != nil) {
            return err;
        }
    }
    {
        var err = v1.Convert_fields_Selector_To_string(Ꮡin.ᏑFieldSelector, Ꮡout.ᏑFieldSelector, s); if (err != nil) {
            return err;
        }
    }
    @out.Watch = @in.Watch;
    @out.AllowWatchBookmarks = @in.AllowWatchBookmarks;
    @out.ResourceVersion = @in.ResourceVersion;
    @out.ResourceVersionMatch = (v1.ResourceVersionMatch)@in.ResourceVersionMatch;
    @out.TimeoutSeconds = @in.TimeoutSeconds;
    @out.Limit = @in.Limit;
    @out.Continue = @in.Continue;
    @out.SendInitialEvents = @in.SendInitialEvents;
    @out.ShardSelector = @in.ShardSelector;
    return default;
}

internal static error autoConvert_v1_ListOptions_To_internalversion_ListOptions(ж<v1.ListOptions> Ꮡin, ж<ListOptions> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    {
        var err = v1.Convert_string_To_labels_Selector(Ꮡin.ᏑLabelSelector, Ꮡout.ᏑLabelSelector, s); if (err != nil) {
            return err;
        }
    }
    {
        var err = v1.Convert_string_To_fields_Selector(Ꮡin.ᏑFieldSelector, Ꮡout.ᏑFieldSelector, s); if (err != nil) {
            return err;
        }
    }
    @out.Watch = @in.Watch;
    @out.AllowWatchBookmarks = @in.AllowWatchBookmarks;
    @out.ResourceVersion = @in.ResourceVersion;
    @out.ResourceVersionMatch = (v1.ResourceVersionMatch)@in.ResourceVersionMatch;
    @out.TimeoutSeconds = @in.TimeoutSeconds;
    @out.Limit = @in.Limit;
    @out.Continue = @in.Continue;
    @out.SendInitialEvents = @in.SendInitialEvents;
    @out.ShardSelector = @in.ShardSelector;
    return default;
}

} // end internalversion_package
