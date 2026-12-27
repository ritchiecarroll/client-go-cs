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

using url = net.url_package;
using @unsafe = unsafe_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using System.Runtime.CompilerServices;
using global::go.k8s.io.apimachinery.pkg;

partial class v1_package {

internal static void initΔ1() {
    localSchemeBuilder.Register(RegisterConversions);
}

public static error RegisterConversions(ж<runtime.Scheme> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    {
        var err = s.AddGeneratedConversionFunc((ж<url.Values>)nil, (ж<CreateOptions>)nil, [GoFunc("RegisterConversions.func1")] (any a, any b, conversion.Scope scope) => Convert_url_Values_To_v1_CreateOptions(a._<ж<url.Values>>(), b._<ж<CreateOptions>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<url.Values>)nil, (ж<DeleteOptions>)nil, [GoFunc("RegisterConversions.func2")] (any a, any b, conversion.Scope scope) => Convert_url_Values_To_v1_DeleteOptions(a._<ж<url.Values>>(), b._<ж<DeleteOptions>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<url.Values>)nil, (ж<GetOptions>)nil, [GoFunc("RegisterConversions.func3")] (any a, any b, conversion.Scope scope) => Convert_url_Values_To_v1_GetOptions(a._<ж<url.Values>>(), b._<ж<GetOptions>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<url.Values>)nil, (ж<ListOptions>)nil, [GoFunc("RegisterConversions.func4")] (any a, any b, conversion.Scope scope) => Convert_url_Values_To_v1_ListOptions(a._<ж<url.Values>>(), b._<ж<ListOptions>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<url.Values>)nil, (ж<PatchOptions>)nil, [GoFunc("RegisterConversions.func5")] (any a, any b, conversion.Scope scope) => Convert_url_Values_To_v1_PatchOptions(a._<ж<url.Values>>(), b._<ж<PatchOptions>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<url.Values>)nil, (ж<TableOptions>)nil, [GoFunc("RegisterConversions.func6")] (any a, any b, conversion.Scope scope) => Convert_url_Values_To_v1_TableOptions(a._<ж<url.Values>>(), b._<ж<TableOptions>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<url.Values>)nil, (ж<UpdateOptions>)nil, [GoFunc("RegisterConversions.func7")] (any a, any b, conversion.Scope scope) => Convert_url_Values_To_v1_UpdateOptions(a._<ж<url.Values>>(), b._<ж<UpdateOptions>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<map<@string, @string>>)nil, (ж<LabelSelector>)nil, [GoFunc("RegisterConversions.func8")] (any a, any b, conversion.Scope scope) => Convert_Map_string_To_string_To_v1_LabelSelector(a._<ж<map<@string, @string>>>(), b._<ж<LabelSelector>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<ж<bool>>)nil, (ж<bool>)nil, [GoFunc("RegisterConversions.func9")] (any a, any b, conversion.Scope scope) => Convert_Pointer_bool_To_bool(a._<ж<ж<bool>>>(), b._<ж<bool>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<ж<float64>>)nil, (ж<float64>)nil, [GoFunc("RegisterConversions.func10")] (any a, any b, conversion.Scope scope) => Convert_Pointer_float64_To_float64(a._<ж<ж<float64>>>(), b._<ж<float64>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<ж<int32>>)nil, (ж<int32>)nil, [GoFunc("RegisterConversions.func11")] (any a, any b, conversion.Scope scope) => Convert_Pointer_int32_To_int32(a._<ж<ж<int32>>>(), b._<ж<int32>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<ж<int64>>)nil, (ж<nint>)nil, [GoFunc("RegisterConversions.func12")] (any a, any b, conversion.Scope scope) => Convert_Pointer_int64_To_int(a._<ж<ж<int64>>>(), b._<ж<nint>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<ж<int64>>)nil, (ж<int64>)nil, [GoFunc("RegisterConversions.func13")] (any a, any b, conversion.Scope scope) => Convert_Pointer_int64_To_int64(a._<ж<ж<int64>>>(), b._<ж<int64>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<ж<intstr.IntOrString>>)nil, (ж<intstr.IntOrString>)nil, [GoFunc("RegisterConversions.func14")] (any a, any b, conversion.Scope scope) => Convert_Pointer_intstr_IntOrString_To_intstr_IntOrString(a._<ж<ж<intstr.IntOrString>>>(), b._<ж<intstr.IntOrString>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<ж<@string>>)nil, (ж<@string>)nil, [GoFunc("RegisterConversions.func15")] (any a, any b, conversion.Scope scope) => Convert_Pointer_string_To_string(a._<ж<ж<@string>>>(), b._<ж<@string>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<ж<Duration>>)nil, (ж<Duration>)nil, [GoFunc("RegisterConversions.func16")] (any a, any b, conversion.Scope scope) => Convert_Pointer_v1_Duration_To_v1_Duration(a._<ж<ж<Duration>>>(), b._<ж<Duration>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<slice<@string>>)nil, (ж<ж<DeletionPropagation>>)nil, [GoFunc("RegisterConversions.func17")] (any a, any b, conversion.Scope scope) => Convert_Slice_string_To_Pointer_v1_DeletionPropagation(a._<ж<slice<@string>>>(), b._<ж<ж<DeletionPropagation>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<slice<@string>>)nil, (ж<ж<Time>>)nil, [GoFunc("RegisterConversions.func18")] (any a, any b, conversion.Scope scope) => Convert_Slice_string_To_Pointer_v1_Time(a._<ж<slice<@string>>>(), b._<ж<ж<Time>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<slice<@string>>)nil, (ж<slice<int32>>)nil, [GoFunc("RegisterConversions.func19")] (any a, any b, conversion.Scope scope) => Convert_Slice_string_To_Slice_int32(a._<ж<slice<@string>>>(), b._<ж<slice<int32>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<slice<@string>>)nil, (ж<IncludeObjectPolicy>)nil, [GoFunc("RegisterConversions.func20")] (any a, any b, conversion.Scope scope) => Convert_Slice_string_To_v1_IncludeObjectPolicy(a._<ж<slice<@string>>>(), b._<ж<IncludeObjectPolicy>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<slice<@string>>)nil, (ж<ResourceVersionMatch>)nil, [GoFunc("RegisterConversions.func21")] (any a, any b, conversion.Scope scope) => Convert_Slice_string_To_v1_ResourceVersionMatch(a._<ж<slice<@string>>>(), b._<ж<ResourceVersionMatch>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<slice<@string>>)nil, (ж<Time>)nil, [GoFunc("RegisterConversions.func22")] (any a, any b, conversion.Scope scope) => Convert_Slice_string_To_v1_Time(a._<ж<slice<@string>>>(), b._<ж<Time>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<bool>)nil, (ж<ж<bool>>)nil, [GoFunc("RegisterConversions.func23")] (any a, any b, conversion.Scope scope) => Convert_bool_To_Pointer_bool(a._<ж<bool>>(), b._<ж<ж<bool>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<fields.Selector>)nil, (ж<@string>)nil, [MethodImpl(MethodImplOptions.NoInlining), GoFunc("RegisterConversions.func24")] (any a, any b, conversion.Scope scope) => Convert_fields_Selector_To_string(a._<ж<fields.Selector>>(), b._<ж<@string>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<float64>)nil, (ж<ж<float64>>)nil, [GoFunc("RegisterConversions.func25")] (any a, any b, conversion.Scope scope) => Convert_float64_To_Pointer_float64(a._<ж<float64>>(), b._<ж<ж<float64>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<int32>)nil, (ж<ж<int32>>)nil, [GoFunc("RegisterConversions.func26")] (any a, any b, conversion.Scope scope) => Convert_int32_To_Pointer_int32(a._<ж<int32>>(), b._<ж<ж<int32>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<int64>)nil, (ж<ж<int64>>)nil, [GoFunc("RegisterConversions.func27")] (any a, any b, conversion.Scope scope) => Convert_int64_To_Pointer_int64(a._<ж<int64>>(), b._<ж<ж<int64>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<nint>)nil, (ж<ж<int64>>)nil, [GoFunc("RegisterConversions.func28")] (any a, any b, conversion.Scope scope) => Convert_int_To_Pointer_int64(a._<ж<nint>>(), b._<ж<ж<int64>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<intstr.IntOrString>)nil, (ж<ж<intstr.IntOrString>>)nil, [GoFunc("RegisterConversions.func29")] (any a, any b, conversion.Scope scope) => Convert_intstr_IntOrString_To_Pointer_intstr_IntOrString(a._<ж<intstr.IntOrString>>(), b._<ж<ж<intstr.IntOrString>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<intstr.IntOrString>)nil, (ж<intstr.IntOrString>)nil, [GoFunc("RegisterConversions.func30")] (any a, any b, conversion.Scope scope) => Convert_intstr_IntOrString_To_intstr_IntOrString(a._<ж<intstr.IntOrString>>(), b._<ж<intstr.IntOrString>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<labels.Selector>)nil, (ж<@string>)nil, [MethodImpl(MethodImplOptions.NoInlining), GoFunc("RegisterConversions.func31")] (any a, any b, conversion.Scope scope) => Convert_labels_Selector_To_string(a._<ж<labels.Selector>>(), b._<ж<@string>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<resource.Quantity>)nil, (ж<resource.Quantity>)nil, [GoFunc("RegisterConversions.func32")] (any a, any b, conversion.Scope scope) => Convert_resource_Quantity_To_resource_Quantity(a._<ж<resource.Quantity>>(), b._<ж<resource.Quantity>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<@string>)nil, (ж<ж<@string>>)nil, [GoFunc("RegisterConversions.func33")] (any a, any b, conversion.Scope scope) => Convert_string_To_Pointer_string(a._<ж<@string>>(), b._<ж<ж<@string>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<@string>)nil, (ж<fields.Selector>)nil, [GoFunc("RegisterConversions.func34")] (any a, any b, conversion.Scope scope) => Convert_string_To_fields_Selector(a._<ж<@string>>(), b._<ж<fields.Selector>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<@string>)nil, (ж<labels.Selector>)nil, [GoFunc("RegisterConversions.func35")] (any a, any b, conversion.Scope scope) => Convert_string_To_labels_Selector(a._<ж<@string>>(), b._<ж<labels.Selector>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<url.Values>)nil, (ж<DeleteOptions>)nil, [GoFunc("RegisterConversions.func36")] (any a, any b, conversion.Scope scope) => Convert_url_Values_To_v1_DeleteOptions(a._<ж<url.Values>>(), b._<ж<DeleteOptions>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<DeleteOptions>)nil, (ж<DeleteOptions>)nil, [GoFunc("RegisterConversions.func37")] (any a, any b, conversion.Scope scope) => Convert_v1_DeleteOptions_To_v1_DeleteOptions(a._<ж<DeleteOptions>>(), b._<ж<DeleteOptions>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<Duration>)nil, (ж<ж<Duration>>)nil, [GoFunc("RegisterConversions.func38")] (any a, any b, conversion.Scope scope) => Convert_v1_Duration_To_Pointer_v1_Duration(a._<ж<Duration>>(), b._<ж<ж<Duration>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<InternalEvent>)nil, (ж<WatchEvent>)nil, [GoFunc("RegisterConversions.func39")] (any a, any b, conversion.Scope scope) => Convert_v1_InternalEvent_To_v1_WatchEvent(a._<ж<InternalEvent>>(), b._<ж<WatchEvent>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<LabelSelector>)nil, (ж<map<@string, @string>>)nil, [GoFunc("RegisterConversions.func40")] (any a, any b, conversion.Scope scope) => Convert_v1_LabelSelector_To_Map_string_To_string(a._<ж<LabelSelector>>(), b._<ж<map<@string, @string>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<ListMeta>)nil, (ж<ListMeta>)nil, [GoFunc("RegisterConversions.func41")] (any a, any b, conversion.Scope scope) => Convert_v1_ListMeta_To_v1_ListMeta(a._<ж<ListMeta>>(), b._<ж<ListMeta>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<MicroTime>)nil, (ж<MicroTime>)nil, [GoFunc("RegisterConversions.func42")] (any a, any b, conversion.Scope scope) => Convert_v1_MicroTime_To_v1_MicroTime(a._<ж<MicroTime>>(), b._<ж<MicroTime>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<Time>)nil, (ж<Time>)nil, [GoFunc("RegisterConversions.func43")] (any a, any b, conversion.Scope scope) => Convert_v1_Time_To_v1_Time(a._<ж<Time>>(), b._<ж<Time>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<TypeMeta>)nil, (ж<TypeMeta>)nil, [GoFunc("RegisterConversions.func44")] (any a, any b, conversion.Scope scope) => Convert_v1_TypeMeta_To_v1_TypeMeta(a._<ж<TypeMeta>>(), b._<ж<TypeMeta>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<WatchEvent>)nil, (ж<InternalEvent>)nil, [GoFunc("RegisterConversions.func45")] (any a, any b, conversion.Scope scope) => Convert_v1_WatchEvent_To_v1_InternalEvent(a._<ж<WatchEvent>>(), b._<ж<InternalEvent>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<WatchEvent>)nil, (ж<watch.Event>)nil, [GoFunc("RegisterConversions.func46")] (any a, any b, conversion.Scope scope) => Convert_v1_WatchEvent_To_watch_Event(a._<ж<WatchEvent>>(), b._<ж<watch.Event>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<watch.Event>)nil, (ж<WatchEvent>)nil, [GoFunc("RegisterConversions.func47")] (any a, any b, conversion.Scope scope) => Convert_watch_Event_To_v1_WatchEvent(a._<ж<watch.Event>>(), b._<ж<WatchEvent>>(), scope)); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static error autoConvert_url_Values_To_v1_CreateOptions(ref url.Values @in, ж<CreateOptions> Ꮡout, conversion.Scope s) {
    ref var @out = ref Ꮡout.DerefOrNull();

    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["dryRun", ꟷ]; if (ok && len(values) > 0) {
            @out.DryRun = ~Ꮡvalues;
        } else {
            @out.DryRun = default;
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["fieldManager", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_string(Ꮡvalues, Ꮡout.ᏑFieldManager, s); if (err != nil) {
                return err;
            }
        } else {
            @out.FieldManager = "";
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["fieldValidation", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_string(Ꮡvalues, Ꮡout.ᏑFieldValidation, s); if (err != nil) {
                return err;
            }
        } else {
            @out.FieldValidation = "";
        }
    }
    return default;
}

public static error Convert_url_Values_To_v1_CreateOptions(ж<url.Values> @in, ж<CreateOptions> @out, conversion.Scope s) {
    return autoConvert_url_Values_To_v1_CreateOptions(ref (@in).DerefOrNull(), @out, s);
}

internal static error autoConvert_url_Values_To_v1_DeleteOptions(ref url.Values @in, ж<DeleteOptions> Ꮡout, conversion.Scope s) {
    ref var @out = ref Ꮡout.DerefOrNull();

    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["gracePeriodSeconds", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_Pointer_int64(Ꮡvalues, Ꮡout.ᏑGracePeriodSeconds, s); if (err != nil) {
                return err;
            }
        } else {
            @out.GracePeriodSeconds = default;
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["orphanDependents", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_Pointer_bool(Ꮡvalues, Ꮡout.ᏑOrphanDependents, s); if (err != nil) {
                return err;
            }
        } else {
            @out.OrphanDependents = default;
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["propagationPolicy", ꟷ]; if (ok && len(values) > 0) {
            var err = Convert_Slice_string_To_Pointer_v1_DeletionPropagation(Ꮡvalues, Ꮡout.ᏑPropagationPolicy, s); if (err != nil) {
                return err;
            }
        } else {
            @out.PropagationPolicy = default;
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["dryRun", ꟷ]; if (ok && len(values) > 0) {
            @out.DryRun = ~Ꮡvalues;
        } else {
            @out.DryRun = default;
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["ignoreStoreReadErrorWithClusterBreakingPotential", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_Pointer_bool(Ꮡvalues, Ꮡout.ᏑIgnoreStoreReadErrorWithClusterBreakingPotential, s); if (err != nil) {
                return err;
            }
        } else {
            @out.IgnoreStoreReadErrorWithClusterBreakingPotential = default;
        }
    }
    return default;
}

internal static error autoConvert_url_Values_To_v1_GetOptions(ref url.Values @in, ж<GetOptions> Ꮡout, conversion.Scope s) {
    ref var @out = ref Ꮡout.DerefOrNull();

    ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
    (values, var ok) = ((map<@string, slice<@string>>)(@in))["resourceVersion", ꟷ]; if (ok && len(values) > 0) {
        var err = runtime.Convert_Slice_string_To_string(Ꮡvalues, Ꮡout.ᏑResourceVersion, s); if (err != nil) {
            return err;
        }
    } else {
        @out.ResourceVersion = "";
    }
    return default;
}

public static error Convert_url_Values_To_v1_GetOptions(ж<url.Values> @in, ж<GetOptions> @out, conversion.Scope s) {
    return autoConvert_url_Values_To_v1_GetOptions(ref (@in).DerefOrNull(), @out, s);
}

internal static error autoConvert_url_Values_To_v1_ListOptions(ref url.Values @in, ж<ListOptions> Ꮡout, conversion.Scope s) {
    ref var @out = ref Ꮡout.DerefOrNull();

    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["labelSelector", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_string(Ꮡvalues, Ꮡout.ᏑLabelSelector, s); if (err != nil) {
                return err;
            }
        } else {
            @out.LabelSelector = "";
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["fieldSelector", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_string(Ꮡvalues, Ꮡout.ᏑFieldSelector, s); if (err != nil) {
                return err;
            }
        } else {
            @out.FieldSelector = "";
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["watch", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_bool(Ꮡvalues, Ꮡout.ᏑWatch, s); if (err != nil) {
                return err;
            }
        } else {
            @out.Watch = false;
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["allowWatchBookmarks", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_bool(Ꮡvalues, Ꮡout.ᏑAllowWatchBookmarks, s); if (err != nil) {
                return err;
            }
        } else {
            @out.AllowWatchBookmarks = false;
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["resourceVersion", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_string(Ꮡvalues, Ꮡout.ᏑResourceVersion, s); if (err != nil) {
                return err;
            }
        } else {
            @out.ResourceVersion = "";
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["resourceVersionMatch", ꟷ]; if (ok && len(values) > 0) {
            var err = Convert_Slice_string_To_v1_ResourceVersionMatch(Ꮡvalues, Ꮡout.ᏑResourceVersionMatch, s); if (err != nil) {
                return err;
            }
        } else {
            @out.ResourceVersionMatch = ""u8;
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["timeoutSeconds", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_Pointer_int64(Ꮡvalues, Ꮡout.ᏑTimeoutSeconds, s); if (err != nil) {
                return err;
            }
        } else {
            @out.TimeoutSeconds = default;
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["limit", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_int64(Ꮡvalues, Ꮡout.ᏑLimit, s); if (err != nil) {
                return err;
            }
        } else {
            @out.Limit = 0;
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["continue", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_string(Ꮡvalues, Ꮡout.ᏑContinue, s); if (err != nil) {
                return err;
            }
        } else {
            @out.Continue = "";
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["sendInitialEvents", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_Pointer_bool(Ꮡvalues, Ꮡout.ᏑSendInitialEvents, s); if (err != nil) {
                return err;
            }
        } else {
            @out.SendInitialEvents = default;
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["shardSelector", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_string(Ꮡvalues, Ꮡout.ᏑShardSelector, s); if (err != nil) {
                return err;
            }
        } else {
            @out.ShardSelector = "";
        }
    }
    return default;
}

public static error Convert_url_Values_To_v1_ListOptions(ж<url.Values> @in, ж<ListOptions> @out, conversion.Scope s) {
    return autoConvert_url_Values_To_v1_ListOptions(ref (@in).DerefOrNull(), @out, s);
}

internal static error autoConvert_url_Values_To_v1_PatchOptions(ref url.Values @in, ж<PatchOptions> Ꮡout, conversion.Scope s) {
    ref var @out = ref Ꮡout.DerefOrNull();

    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["dryRun", ꟷ]; if (ok && len(values) > 0) {
            @out.DryRun = ~Ꮡvalues;
        } else {
            @out.DryRun = default;
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["force", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_Pointer_bool(Ꮡvalues, Ꮡout.ᏑForce, s); if (err != nil) {
                return err;
            }
        } else {
            @out.Force = default;
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["fieldManager", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_string(Ꮡvalues, Ꮡout.ᏑFieldManager, s); if (err != nil) {
                return err;
            }
        } else {
            @out.FieldManager = "";
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["fieldValidation", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_string(Ꮡvalues, Ꮡout.ᏑFieldValidation, s); if (err != nil) {
                return err;
            }
        } else {
            @out.FieldValidation = "";
        }
    }
    return default;
}

public static error Convert_url_Values_To_v1_PatchOptions(ж<url.Values> @in, ж<PatchOptions> @out, conversion.Scope s) {
    return autoConvert_url_Values_To_v1_PatchOptions(ref (@in).DerefOrNull(), @out, s);
}

internal static error autoConvert_url_Values_To_v1_TableOptions(ref url.Values @in, ж<TableOptions> Ꮡout, conversion.Scope s) {
    ref var @out = ref Ꮡout.DerefOrNull();

    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["-", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_bool(Ꮡvalues, Ꮡout.ᏑNoHeaders, s); if (err != nil) {
                return err;
            }
        } else {
            @out.NoHeaders = false;
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["includeObject", ꟷ]; if (ok && len(values) > 0) {
            var err = Convert_Slice_string_To_v1_IncludeObjectPolicy(Ꮡvalues, Ꮡout.ᏑIncludeObject, s); if (err != nil) {
                return err;
            }
        } else {
            @out.IncludeObject = ""u8;
        }
    }
    return default;
}

public static error Convert_url_Values_To_v1_TableOptions(ж<url.Values> @in, ж<TableOptions> @out, conversion.Scope s) {
    return autoConvert_url_Values_To_v1_TableOptions(ref (@in).DerefOrNull(), @out, s);
}

internal static error autoConvert_url_Values_To_v1_UpdateOptions(ref url.Values @in, ж<UpdateOptions> Ꮡout, conversion.Scope s) {
    ref var @out = ref Ꮡout.DerefOrNull();

    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["dryRun", ꟷ]; if (ok && len(values) > 0) {
            @out.DryRun = ~Ꮡvalues;
        } else {
            @out.DryRun = default;
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["fieldManager", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_string(Ꮡvalues, Ꮡout.ᏑFieldManager, s); if (err != nil) {
                return err;
            }
        } else {
            @out.FieldManager = "";
        }
    }
    {
        ref var values = ref heap<slice<@string>>(out var Ꮡvalues);
        (values, var ok) = ((map<@string, slice<@string>>)(@in))["fieldValidation", ꟷ]; if (ok && len(values) > 0) {
            var err = runtime.Convert_Slice_string_To_string(Ꮡvalues, Ꮡout.ᏑFieldValidation, s); if (err != nil) {
                return err;
            }
        } else {
            @out.FieldValidation = "";
        }
    }
    return default;
}

public static error Convert_url_Values_To_v1_UpdateOptions(ж<url.Values> @in, ж<UpdateOptions> @out, conversion.Scope s) {
    return autoConvert_url_Values_To_v1_UpdateOptions(ref (@in).DerefOrNull(), @out, s);
}

} // end v1_package
