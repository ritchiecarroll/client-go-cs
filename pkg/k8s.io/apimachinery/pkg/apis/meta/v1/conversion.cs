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

using fmt = fmt_package;
using url = net.url_package;
using strconv = strconv_package;
using strings = strings_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.util;
using net;

partial class v1_package {

public static error Convert_Pointer_float64_To_float64(ж<ж<float64>> Ꮡin, ж<float64> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (@in == nil) {
        @out = 0D;
        return default;
    }
    @out = (float64)(@in.Value);
    return default;
}

public static error Convert_float64_To_Pointer_float64(ж<float64> Ꮡin, ж<ж<float64>> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    ref var temp = ref heap<float64>((float64)(@in), out var Ꮡtemp);
    @out = Ꮡtemp;
    return default;
}

public static error Convert_Pointer_int32_To_int32(ж<ж<int32>> Ꮡin, ж<int32> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (@in == nil) {
        @out = 0;
        return default;
    }
    @out = (int32)(@in.Value);
    return default;
}

public static error Convert_int32_To_Pointer_int32(ж<int32> Ꮡin, ж<ж<int32>> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    ref var temp = ref heap<int32>((int32)(@in), out var Ꮡtemp);
    @out = Ꮡtemp;
    return default;
}

public static error Convert_Pointer_int64_To_int64(ж<ж<int64>> Ꮡin, ж<int64> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (@in == nil) {
        @out = 0;
        return default;
    }
    @out = (int64)(@in.Value);
    return default;
}

public static error Convert_int64_To_Pointer_int64(ж<int64> Ꮡin, ж<ж<int64>> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    ref var temp = ref heap<int64>((int64)(@in), out var Ꮡtemp);
    @out = Ꮡtemp;
    return default;
}

public static error Convert_Pointer_int64_To_int(ж<ж<int64>> Ꮡin, ж<nint> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (@in == nil) {
        @out = 0;
        return default;
    }
    @out = (nint)(@in.Value);
    return default;
}

public static error Convert_int_To_Pointer_int64(ж<nint> Ꮡin, ж<ж<int64>> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    ref var temp = ref heap<int64>((int64)(@in), out var Ꮡtemp);
    @out = Ꮡtemp;
    return default;
}

public static error Convert_Pointer_string_To_string(ж<ж<@string>> Ꮡin, ж<@string> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (@in == nil) {
        @out = "";
        return default;
    }
    @out = @in.Value;
    return default;
}

public static error Convert_string_To_Pointer_string(ж<@string> @in, ж<ж<@string>> Ꮡout, conversion.Scope s) {
    ref var @out = ref Ꮡout.DerefOrNull();

    if (@in == nil) {
        ref var stringVar = ref heap<@string>("", out var ᏑstringVar);
        @out = ᏑstringVar;
        return default;
    }
    @out = @in;
    return default;
}

public static error Convert_Pointer_bool_To_bool(ж<ж<bool>> Ꮡin, ж<bool> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (@in == nil) {
        @out = false;
        return default;
    }
    @out = @in.Value;
    return default;
}

public static error Convert_bool_To_Pointer_bool(ж<bool> @in, ж<ж<bool>> Ꮡout, conversion.Scope s) {
    ref var @out = ref Ꮡout.DerefOrNull();

    if (@in == nil) {
        ref var boolVar = ref heap<bool>(false, out var ᏑboolVar);
        @out = ᏑboolVar;
        return default;
    }
    @out = @in;
    return default;
}

public static error Convert_v1_TypeMeta_To_v1_TypeMeta(ж<TypeMeta> @in, ж<TypeMeta> @out, conversion.Scope s) {
    return default;
}

public static error Convert_v1_ListMeta_To_v1_ListMeta(ж<ListMeta> Ꮡin, ж<ListMeta> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return default;
}

public static error Convert_v1_DeleteOptions_To_v1_DeleteOptions(ж<DeleteOptions> Ꮡin, ж<DeleteOptions> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return default;
}

public static error Convert_intstr_IntOrString_To_intstr_IntOrString(ж<intstr.IntOrString> Ꮡin, ж<intstr.IntOrString> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return default;
}

public static error Convert_Pointer_intstr_IntOrString_To_intstr_IntOrString(ж<ж<intstr.IntOrString>> Ꮡin, ж<intstr.IntOrString> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (@in == nil) {
        @out = new intstr.IntOrString();
        return default;
    }
    @out = @in.Value;
    return default;
}

public static error Convert_intstr_IntOrString_To_Pointer_intstr_IntOrString(ж<intstr.IntOrString> Ꮡin, ж<ж<intstr.IntOrString>> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    ref var temp = ref heap<intstr.IntOrString>(@in, out var Ꮡtemp);
    @out = Ꮡtemp;
    return default;
}

public static error Convert_v1_Time_To_v1_Time(ж<Time> Ꮡin, ж<Time> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return default;
}

public static error Convert_v1_MicroTime_To_v1_MicroTime(ж<MicroTime> Ꮡin, ж<MicroTime> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return default;
}

public static error Convert_Pointer_v1_Duration_To_v1_Duration(ж<ж<Duration>> Ꮡin, ж<Duration> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (@in == nil) {
        @out = new Duration();
        return default;
    }
    @out = @in.Value;
    return default;
}

public static error Convert_v1_Duration_To_Pointer_v1_Duration(ж<Duration> Ꮡin, ж<ж<Duration>> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    ref var temp = ref heap<Duration>(@in, out var Ꮡtemp);
    @out = Ꮡtemp;
    return default;
}

public static error Convert_Slice_string_To_v1_Time(ж<slice<@string>> Ꮡin, ж<Time> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @string str = "";
    if (len(@in) > 0) {
        str = (@in)[0];
    }
    return @out.UnmarshalQueryParameter(str);
}

public static error Convert_Slice_string_To_Pointer_v1_Time(ж<slice<@string>> Ꮡin, ж<ж<Time>> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    @string str = "";
    if (len(@in) > 0) {
        str = (@in)[0];
    }
    ref var temp = ref heap<Time>(new Time(), out var Ꮡtemp);
    var err = temp.UnmarshalQueryParameter(str); if (err != nil) {
        return err;
    }
    @out = Ꮡtemp;
    return default;
}

public static error Convert_string_To_labels_Selector(ж<@string> Ꮡin, ж<labels.Selector> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    var (selector, err) = labels.Parse(@in);
    if (err != nil) {
        return err;
    }
    @out = selector;
    return default;
}

public static error Convert_string_To_fields_Selector(ж<@string> Ꮡin, ж<fields.Selector> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    var (selector, err) = fields.ParseSelector(@in);
    if (err != nil) {
        return err;
    }
    @out = selector;
    return default;
}

public static partial error Convert_labels_Selector_To_string(ж<labels.Selector> Ꮡin, ж<@string> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (@in == nil) {
        return default;
    }
    @out = (@in).String();
    return default;
}

public static partial error Convert_fields_Selector_To_string(ж<fields.Selector> Ꮡin, ж<@string> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (@in == nil) {
        return default;
    }
    @out = (@in).String();
    return default;
}

public static error Convert_resource_Quantity_To_resource_Quantity(ж<resource.Quantity> Ꮡin, ж<resource.Quantity> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return default;
}

public static error Convert_Map_string_To_string_To_v1_LabelSelector(ж<map<@string, @string>> Ꮡin, ж<LabelSelector> @out, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    foreach (var (labelKey, labelValue) in @in) {
        AddLabelToSelector(@out, labelKey, labelValue);
    }
    return default;
}

public static error Convert_v1_LabelSelector_To_Map_string_To_string(ж<LabelSelector> @in, ж<map<@string, @string>> Ꮡout, conversion.Scope s) {
    ref var @out = ref Ꮡout.DerefOrNull();

    error err = default;
    (@out, err) = LabelSelectorAsMap(@in);
    return err;
}

public static error Convert_Slice_string_To_Slice_int32(ж<slice<@string>> Ꮡin, ж<slice<int32>> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    foreach (var (_, sΔ1) in range(@in)) {
        foreach (var (_, v) in range(strings.Split(sΔ1, ","))) {
            var (x, err) = strconv.ParseUint(v, 10, 16);
            if (err != nil) {
                return fmt.Errorf("cannot convert to []int32: %v"u8, err);
            }
            @out = append(@out, (int32)x);
        }
    }
    return default;
}

public static error Convert_Slice_string_To_Pointer_v1_DeletionPropagation(ж<slice<@string>> Ꮡin, ж<ж<DeletionPropagation>> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @string str = default;
    if (len(@in) > 0) {
        str = (@in)[0];
    } else {
        str = "";
    }
    ref var temp = ref heap<DeletionPropagation>((DeletionPropagation)str, out var Ꮡtemp);
    @out = Ꮡtemp;
    return default;
}

public static error Convert_Slice_string_To_v1_IncludeObjectPolicy(ж<slice<@string>> Ꮡin, ж<IncludeObjectPolicy> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (len(@in) > 0) {
        @out = (IncludeObjectPolicy)(@in)[0];
    }
    return default;
}

public static error Convert_url_Values_To_v1_DeleteOptions(ж<url.Values> Ꮡin, ж<DeleteOptions> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    var err = autoConvert_url_Values_To_v1_DeleteOptions(ref (Ꮡin).DerefOrNull(), Ꮡout, s); if (err != nil) {
        return err;
    }

    ref var uid = ref heap<types.UID>((types.UID)(@string)""u8, out var Ꮡuid);
    {
        var (values, ok) = (@in)["uid", ꟷ]; if (ok && len(values) > 0) {
            uid = (types.UID)values[0];
        }
    }

    ref var resourceVersion = ref heap<@string>("", out var ᏑresourceVersion);
    {
        var (values, ok) = (@in)["resourceVersion", ꟷ]; if (ok && len(values) > 0) {
            resourceVersion = values[0];
        }
    }

    if (len(uid) > 0 || len(resourceVersion) > 0) {
        if (@out.Preconditions == nil) {
            @out.Preconditions = Ꮡ(new Preconditions());
        }
        if (len(uid) > 0) {
            @out.Preconditions.UID = Ꮡuid;
        }
        if (len(resourceVersion) > 0) {
            @out.Preconditions.ResourceVersion = ᏑresourceVersion;
        }
    }
    return default;
}

public static error Convert_Slice_string_To_v1_ResourceVersionMatch(ж<slice<@string>> Ꮡin, ж<ResourceVersionMatch> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (len(@in) > 0) {
        @out = (ResourceVersionMatch)(@in)[0];
    }
    return default;
}

} // end v1_package
