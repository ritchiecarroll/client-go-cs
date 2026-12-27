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

namespace go.k8s.io.apimachinery.pkg.util.managedfields;

using json = encoding.json_package;
using errors = global::go.errors_package;
using fmt = fmt_package;
using strconv = strconv_package;
using strings = strings_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using value = sigs.k8s.io.structured_merge_diff.v6.value_package;
using encoding;
using global::go;
using sigs.k8s.io.structured_merge_diff.v6;

partial class internal_package {

public static readonly @string Field = "f"u8;
public static readonly @string Value = "v"u8;
public static readonly @string Index = "i"u8;
public static readonly @string Key = "k"u8;
public static readonly @string Separator = ":"u8;

public static (fieldpath.PathElement, error) NewPathElement(@string s) {
    var split = strings.SplitN(s, Separator, 2);
    if (len(split) < 2) {
        return (new fieldpath.PathElement(), fmt.Errorf("missing colon: %v"u8, s));
    }
    var exprᴛ1 = split[0];
    switch (ᐧ) {
    case {} when exprᴛ1 == Field: {
        return (new fieldpath.PathElement(
            FieldName: Ꮡ(split, 1)
        ), default);
    }
    case {} when exprᴛ1 == Value: {
        ref var val = ref heap<value.Value>(out var Ꮡval);
        (val, var err) = value.FromJSON(slice<byte>(split[1]));
        if (err != nil) {
            return (new fieldpath.PathElement(), err);
        }
        return (new fieldpath.PathElement(
            Value: Ꮡval
        ), default);
    }
    case {} when exprᴛ1 == Index: {
        ref var i = ref heap<nint>(out var Ꮡi);
        (i, var err) = strconv.Atoi(split[1]);
        if (err != nil) {
            return (new fieldpath.PathElement(), err);
        }
        return (new fieldpath.PathElement(
            Index: Ꮡi
        ), default);
    }
    case {} when exprᴛ1 == Key: {
        ref var kv = ref heap<map<@string, json.RawMessage>>(new map<@string, json.RawMessage>{}, out var Ꮡkv);
        var err = json.Unmarshal(slice<byte>(split[1]), Ꮡkv);
        if (err != nil) {
            return (new fieldpath.PathElement(), err);
        }
        ref var fields = ref heap<value.FieldList>(new value.FieldList(new value.Field[]{}.slice()), out var Ꮡfields);
        foreach (var (k, v) in kv) {
            var (b, errΔ1) = json.Marshal(v);
            if (errΔ1 != nil) {
                return (new fieldpath.PathElement(), errΔ1);
            }
            (var val, errΔ1) = value.FromJSON(b);
            if (errΔ1 != nil) {
                return (new fieldpath.PathElement(), errΔ1);
            }

            fields = append(fields, new value.Field(
                Name: k,
                Value: val
            ));
        }
        return (new fieldpath.PathElement(
            Key: Ꮡfields
        ), default);
    }
    default: {
        return (new fieldpath.PathElement(), default);
    }}

}

public static (@string, error) PathElementString(fieldpath.PathElement pe) {
    switch (ᐧ) {
    case {} when pe.FieldName != nil: {
        return (Field + Separator + pe.FieldName.Value, default);
    }
    case {} when pe.Key != nil: {
        var kv = new map<@string, json.RawMessage>{};
        foreach (var (_, k) in range<value.Field>(pe.Key.ValueSlot)) {
            var (bΔ1, errΔ1) = value.ToJSON(k.Value);
            if (errΔ1 != nil) {
                return ("", errΔ1);
            }
            ref var m = ref heap<json.RawMessage>(new json.RawMessage(new byte[]{}.slice()), out var Ꮡm);
            errΔ1 = json.Unmarshal(bΔ1, Ꮡm);
            if (errΔ1 != nil) {
                return ("", errΔ1);
            }
            kv[k.Name] = m;
        }
        var (b, err) = json.Marshal(kv);
        if (err != nil) {
            return ("", err);
        }
        return (Key + ":" + ((@string)b), default);
    }
    case {} when pe.Value != nil: {
        var (b, err) = value.ToJSON(pe.Value.ValueSlot);
        if (err != nil) {
            return ("", err);
        }
        return (Value + ":" + ((@string)b), default);
    }
    case {} when pe.Index != nil: {
        return (Index + ":" + strconv.Itoa(pe.Index.Value), default);
    }
    default: {
        return ("", errors.New("Invalid type of path element"));
    }}

}

} // end internal_package
