/*
Copyright 2016 The Kubernetes Authors.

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

using bytes = bytes_package;
using json = encoding.json_package;
using errors = errors_package;
using fmt = fmt_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using cbor = global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.direct_package;
using selection = global::go.k8s.io.apimachinery.pkg.selection_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using utiljson = global::go.k8s.io.apimachinery.pkg.util.json_package;
using encoding;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.util;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;

partial class v1_package {

public static (labels.Selector, error) LabelSelectorAsSelector(ж<LabelSelector> Ꮡps) {
    ref var ps = ref Ꮡps.DerefOrNull();

    if (Ꮡps == nil) {
        return (labels.Nothing(), default);
    }
    if (len(ps.MatchLabels) + len(ps.MatchExpressions) == 0) {
        return (labels.Everything(), default);
    }
    var requirements = new slice<labels.Requirement>(0, len(ps.MatchLabels) + len(ps.MatchExpressions));
    foreach (var (k, v) in ps.MatchLabels) {
        var (r, err) = labels.NewRequirement(k, selection.ΔEquals, [v]);
        if (err != nil) {
            return (default, err);
        }
        requirements = append(requirements, r.Value);
    }
    foreach (var (_, expr) in range(ps.MatchExpressions)) {
        selection.Operator op = default;
        var exprᴛ1 = expr.Operator;
        switch (ᐧ) {
        case {} when exprᴛ1 == LabelSelectorOpIn: {
            op = selection.In;
            break;
        }
        case {} when exprᴛ1 == LabelSelectorOpNotIn: {
            op = selection.NotIn;
            break;
        }
        case {} when exprᴛ1 == LabelSelectorOpExists: {
            op = selection.Exists;
            break;
        }
        case {} when exprᴛ1 == LabelSelectorOpDoesNotExist: {
            op = selection.DoesNotExist;
            break;
        }
        default: {
            return (default, fmt.Errorf("%q is not a valid label selector operator"u8, expr.Operator));
        }}

        var (r, err) = labels.NewRequirement(expr.Key, op, appendꓸꓸꓸ(slice<@string>(default), expr.Values));
        if (err != nil) {
            return (default, err);
        }
        requirements = append(requirements, r.Value);
    }
    var selector = labels.NewSelector();
    selector = selector.Add(requirements.ꓸꓸꓸ);
    return (selector, default);
}

public static (map<@string, @string>, error) LabelSelectorAsMap(ж<LabelSelector> Ꮡps) {
    ref var ps = ref Ꮡps.DerefOrNull();

    if (Ꮡps == nil) {
        return (default, default);
    }
    var selector = new map<@string, @string>{};
    foreach (var (k, v) in ps.MatchLabels) {
        selector[k] = v;
    }
    foreach (var (_, expr) in range(ps.MatchExpressions)) {
        var exprᴛ1 = expr.Operator;
        switch (ᐧ) {
        case {} when exprᴛ1 == LabelSelectorOpIn: {
            if (len(expr.Values) != 1) {
                return (selector, fmt.Errorf("operator %q without a single value cannot be converted into the old label selector format"u8, expr.Operator));
            }
            selector[expr.Key] = expr.Values[0];
            break;
        }
        case {} when exprᴛ1 == LabelSelectorOpNotIn || exprᴛ1 == LabelSelectorOpExists || exprᴛ1 == LabelSelectorOpDoesNotExist: {
            return (selector, fmt.Errorf("operator %q cannot be converted into the old label selector format"u8, expr.Operator));
        }
        default: {
            return (selector, fmt.Errorf("%q is not a valid selector operator"u8, expr.Operator));
        }}

    }
    return (selector, default);
}

public static (ж<LabelSelector>, error) ParseToLabelSelector(@string selector) {
    var (reqs, err) = labels.ParseToRequirements(selector);
    if (err != nil) {
        return (default, fmt.Errorf("couldn't parse the selector string \"%s\": %v"u8, selector, err));
    }

    var labelSelector = Ꮡ(new LabelSelector(
        MatchLabels: new map<@string, @string>{},
        MatchExpressions: []
    ));
    foreach (var (_, vᴛ1) in range(reqs)) {
        var req = vᴛ1;

        LabelSelectorOperator op = default;
        var exprᴛ1 = req.Operator();
        switch (ᐧ) {
        case {} when exprᴛ1 == selection.ΔEquals || exprᴛ1 == selection.DoubleEquals: {
            var vals = req.Values();
            if (vals.Len() != 1) {
                return (default, fmt.Errorf("equals operator must have exactly one value"u8));
            }
            var (val, ok) = vals.PopAny();
            if (!ok) {
                return (default, fmt.Errorf("equals operator has exactly one value but it cannot be retrieved"u8));
            }
            var evalᴛ1 = req.Key();
            labelSelector.MatchLabels[evalᴛ1] = val;
            continue;
            break;
        }
        case {} when exprᴛ1 == selection.In: {
            op = LabelSelectorOpIn;
            break;
        }
        case {} when exprᴛ1 == selection.NotIn: {
            op = LabelSelectorOpNotIn;
            break;
        }
        case {} when exprᴛ1 == selection.Exists: {
            op = LabelSelectorOpExists;
            break;
        }
        case {} when exprᴛ1 == selection.DoesNotExist: {
            op = LabelSelectorOpDoesNotExist;
            break;
        }
        case {} when exprᴛ1 == selection.GreaterThan || exprᴛ1 == selection.LessThan: {
            return (default, fmt.Errorf("%q isn't supported in label selectors"u8, req.Operator()));
        }
        default: {
            return (default, fmt.Errorf("%q is not a valid label selector operator"u8, req.Operator()));
        }}

        var evalᴛ2 = req.Key();
        var evalᴛ3 = req.Values();
        var evalᴛ4 = evalᴛ3.List();
        labelSelector.MatchExpressions = append(labelSelector.MatchExpressions, new LabelSelectorRequirement(
            Key: evalᴛ2,
            Operator: op,
            Values: evalᴛ4
        ));
    }
    return (labelSelector, default);
}

public static ж<LabelSelector> SetAsLabelSelector(labels.Set ls) {
    if (ls == nil) {
        return default;
    }

    var selector = Ꮡ(new LabelSelector(
        MatchLabels: new map<@string, @string>(len(ls))
    ));
    foreach (var (label, value) in ls) {
        selector.MatchLabels[label] = value;
    }

    return selector;
}

public static partial @string FormatLabelSelector(ж<LabelSelector> labelSelector) {
    var (selector, err) = LabelSelectorAsSelector(labelSelector);
    if (err != nil) {
        return "<error>";
    }

    @string l = selector.String();
    if (len(l) == 0) {
        l = "<none>";
    }
    return l;
}

public static slice<@string> ExtractGroupVersions(ж<APIGroupList> Ꮡl) {
    ref var l = ref Ꮡl.DerefOrNull();

    slice<@string> groupVersions = default;
    foreach (var (_, g) in range(l.Groups)) {
        foreach (var (_, gv) in range(g.Versions)) {
            groupVersions = append(groupVersions, gv.GroupVersion);
        }
    }
    return groupVersions;
}

public static bool HasAnnotation(ObjectMeta obj, @string ann) {
    var (_, found) = obj.Annotations[ann, ꟷ];
    return found;
}

public static void SetMetaDataAnnotation(ж<ObjectMeta> Ꮡobj, @string ann, @string value) {
    ref var obj = ref Ꮡobj.DerefOrNull();

    if (obj.Annotations == nil) {
        obj.Annotations = new map<@string, @string>();
    }
    obj.Annotations[ann] = value;
}

public static bool HasLabel(ObjectMeta obj, @string label) {
    var (_, found) = obj.Labels[label, ꟷ];
    return found;
}

public static void SetMetaDataLabel(ж<ObjectMeta> Ꮡobj, @string label, @string value) {
    ref var obj = ref Ꮡobj.DerefOrNull();

    if (obj.Labels == nil) {
        obj.Labels = new map<@string, @string>();
    }
    obj.Labels[label] = value;
}

public static partial ListOptions SingleObject(ObjectMeta meta) {
    return new ListOptions(
        FieldSelector: fields.OneTermEqualSelector("metadata.name", meta.Name).String(),
        ResourceVersion: meta.ResourceVersion
    );
}

public static ж<DeleteOptions> NewDeleteOptions(int64 graceʗp) {
    ref var grace = ref heap(graceʗp, out var Ꮡgrace);

    return Ꮡ(new DeleteOptions(GracePeriodSeconds: Ꮡgrace));
}

public static ж<DeleteOptions> NewPreconditionDeleteOptions(@string uid) {
    ref var u = ref heap<types.UID>((types.UID)uid, out var Ꮡu);
    ref var p = ref heap<Preconditions>(new Preconditions(UID: Ꮡu), out var Ꮡp);
    return Ꮡ(new DeleteOptions(Preconditions: Ꮡp));
}

public static ж<Preconditions> NewUIDPreconditions(@string uid) {
    ref var u = ref heap<types.UID>((types.UID)uid, out var Ꮡu);
    return Ꮡ(new Preconditions(UID: Ꮡu));
}

public static ж<DeleteOptions> NewRVDeletionPrecondition(@string rvʗp) {
    ref var rv = ref heap(rvʗp, out var Ꮡrv);

    ref var p = ref heap<Preconditions>(new Preconditions(ResourceVersion: Ꮡrv), out var Ꮡp);
    return Ꮡ(new DeleteOptions(Preconditions: Ꮡp));
}

public static partial bool HasObjectMetaSystemFieldValues(Object meta) {
    return !meta.GetCreationTimestamp().ΔTime.IsZero() || len(meta.GetUID()) != 0;
}

public static partial void ResetObjectMetaForStatus(Object meta, Object existingMeta) {
    meta.SetDeletionTimestamp(existingMeta.GetDeletionTimestamp());
    meta.SetGeneration(existingMeta.GetGeneration());
    meta.SetSelfLink(existingMeta.GetSelfLink());
    meta.SetLabels(existingMeta.GetLabels());
    meta.SetAnnotations(existingMeta.GetAnnotations());
    meta.SetFinalizers(existingMeta.GetFinalizers());
    meta.SetOwnerReferences(existingMeta.GetOwnerReferences());
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ FieldsV1 fʗp) {
    ref var f = ref heap(fʗp, out var Ꮡf);

    var raw = Ꮡf.GetRawBytes();
    if (len(raw) == 0) {
        return (slice<byte>("null"u8), default);
    }
    if (f.getContentType() == fieldsV1InvalidOrValidCBORObject) {
        ref var u = ref heap<map<@string, any>>(out var Ꮡu);
        var err = cbor.Unmarshal(raw, Ꮡu); if (err != nil) {
            return (default, fmt.Errorf("metav1.FieldsV1 cbor invalid: %w"u8, err));
        }
        return utiljson.Marshal(u);
    }
    return (raw, default);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<FieldsV1> Ꮡf, slice<byte> b) {
    if (Ꮡf == nil) {
        return errors.New("metav1.FieldsV1: UnmarshalJSON on nil pointer");
    }
    if (!bytes.Equal(b, slice<byte>("null"u8))) {
        Ꮡf.SetRawBytes(b);
    }
    return default;
}

internal static json.Marshaler _ᴛ1ʗ = new FieldsV1();
internal static json.Unmarshaler _ᴛ2ʗ = new FieldsV1жUnmarshaler(Ꮡ(new FieldsV1()));

internal static (slice<byte>, error) MarshalCBOR⁔(/*this*/ FieldsV1 fʗp) {
    ref var f = ref heap(fʗp, out var Ꮡf);

    var raw = Ꮡf.GetRawBytes();
    if (len(raw) == 0) {
        return cbor.Marshal(default);
    }
    if (f.getContentType() == fieldsV1InvalidOrValidJSONObject) {
        ref var u = ref heap<map<@string, any>>(out var Ꮡu);
        var err = utiljson.Unmarshal(raw, Ꮡu); if (err != nil) {
            return (default, fmt.Errorf("metav1.FieldsV1 json invalid: %w"u8, err));
        }
        return cbor.Marshal(u);
    }
    return (raw, default);
}

internal static slice<byte> cborNull = [0xf6];

internal static error UnmarshalCBOR⁔(/*this*/ ж<FieldsV1> Ꮡf, slice<byte> b) {
    if (Ꮡf == nil) {
        return errors.New("metav1.FieldsV1: UnmarshalCBOR on nil pointer");
    }
    if (!bytes.Equal(b, cborNull)) {
        Ꮡf.SetRawBytes(b);
    }
    return default;
}

internal static UntypedInt fieldsV1InvalidOrEmpty => iota;
internal static UntypedInt fieldsV1InvalidOrValidJSONObject => 1;
internal static UntypedInt fieldsV1InvalidOrValidCBORObject => 2;

internal static nint getContentType⁔(/*this*/ FieldsV1 fʗp) {
    ref var f = ref heap(fʗp, out var Ꮡf);

    var reader = Ꮡf.GetRawReader();
    if (reader.Size() > 0) {
        array<byte> buf = new(1);
        var (_, err) = reader.Read(buf[..]); if (err != nil) {
            return fieldsV1InvalidOrEmpty;
        }
        var p = buf[0];
        switch (p) {
        case (byte)'n' or (byte)'{' or (byte)'\t' or (byte)'\r' or (byte)'\n' or (byte)' ': {
            return fieldsV1InvalidOrValidJSONObject;
        }
        case 0xf6: {
            return fieldsV1InvalidOrValidCBORObject;
        }
        default: {
            if (p >= 0xa0 && p <= 0xbf || p >= 0xc6 && p <= 0xdb) {
                return fieldsV1InvalidOrValidCBORObject;
            }
            break;
        }}

    }
    return fieldsV1InvalidOrEmpty;
}

} // end v1_package
