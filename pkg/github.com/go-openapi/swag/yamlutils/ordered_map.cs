// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

global using YAMLMapItem = go.github.com.go_openapi.swag.jsonutils_package.JSONMapItem;

namespace go.github.com.go_openapi.swag;

using fmt = fmt_package;
using iter = iter_package;
using slices = slices_package;
using sort = sort_package;
using strconv = strconv_package;
using conv = global::go.github.com.go_openapi.swag.conv_package;
using Δjsonutils = global::go.github.com.go_openapi.swag.jsonutils_package;
using ifaces = global::go.github.com.go_openapi.swag.jsonutils.adapters.ifaces_package;
using typeutils = global::go.github.com.go_openapi.swag.typeutils_package;
using yaml = global::go.go.yaml.@in.yaml.v3.yaml_package;
using global::go.github.com.go_openapi.swag;
using global::go.github.com.go_openapi.swag.jsonutils.adapters;

partial class yamlutils_package {

internal static yaml.Marshaler _ᴛ1ʗ = new YAMLMapSlice(new YAMLMapItem[]{}.slice());
internal static yaml.Unmarshaler _ᴛ2ʗ = new YAMLMapSliceжUnmarshaler(Ꮡ(new YAMLMapSlice(new YAMLMapItem[]{}.slice())));

partial struct YAMLMapSlice /*[]YAMLMapItem*/;

internal static iter.Seq2<@string, any> OrderedItems⁔(/*this*/ YAMLMapSlice s) {
    var sʗ1 = s;
    return [GoFunc("YAMLMapSlice.OrderedItems.func1")] (Func<@string, any, bool> yield) => {
        foreach (var (_, item) in range<YAMLMapItem>(sʗ1)) {
            if (!yield(item.Key, item.Value)) {
                return;
            }
        }
    };
}

internal static void SetOrderedItems⁔(/*this*/ ref YAMLMapSlice s, iter.Seq2<@string, any> items) {
    if (items == nil) {
        s = default;

        return;
    }

    ref var m = ref heap<YAMLMapSlice>(s, out var Ꮡm);
    if (len(m) > 0) {
        var idx = new map<@string, nint>(len(m));

        foreach (var (i, item) in range<YAMLMapItem>(m)) {
            idx[item.Key] = i;
        }

        // for k, v := range items
        var rangeᴛ1 = new golib.RangeFuncState();
        var idxʗ1 = idx;
        items([GoFunc("(*YAMLMapSlice).SetOrderedItems-range1")] (@string k, any v) => {
            rangeᴛ1.Enter();
            var (idxΔ1, ok) = idxʗ1[k, ꟷ];
            if (ok) {
                Ꮡm.ValueSlot[idxΔ1].Value = v;

                return rangeᴛ1.Continue();
            }

            Ꮡm.ValueSlot = append(Ꮡm.ValueSlot, new YAMLMapItem(Key: k, Value: v));
            return rangeᴛ1.Continue();
        });
        rangeᴛ1.Exit();

        s = m;

        return;
    }

    // for k, v := range items
    var rangeᴛ2 = new golib.RangeFuncState();
    items([GoFunc("(*YAMLMapSlice).SetOrderedItems-range2")] (@string k, any v) => {
        rangeᴛ2.Enter();
        Ꮡm.ValueSlot = append(Ꮡm.ValueSlot, new YAMLMapItem(Key: k, Value: v));
        return rangeᴛ2.Continue();
    });
    rangeᴛ2.Exit();

    s = m;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ YAMLMapSlice s) {
    return ((Δjsonutils.JSONMapSlice)(slice<Δjsonutils.JSONMapItem>)(s)).MarshalJSON();
}

internal static error UnmarshalJSON⁔(/*this*/ ref YAMLMapSlice s, slice<byte> data) {
    ref var js = ref heap<Δjsonutils.JSONMapSlice>((Δjsonutils.JSONMapSlice)(slice<Δjsonutils.JSONMapItem>)(s), out var Ꮡjs);

    var err = Ꮡjs.UnmarshalJSON(data); if (err != nil) {
        return err;
    }

    s = (YAMLMapSlice)(slice<YAMLMapItem>)(js);

    return default;
}

internal static (any, error) MarshalYAML⁔(/*this*/ YAMLMapSlice s) {
    if (typeutils.IsNil(s)) {
        return (slice<byte>("null\n"u8), default);
    }
    ref var n = ref heap(new yaml.Node(), out var Ꮡn);
    n.Kind = yaml.DocumentNode;
    slice<ж<yaml.Node>> nodes = default;

    foreach (var (_, item) in range<YAMLMapItem>(s)) {
        var (nn, err) = json2yaml(item.Value, 1);
        if (err != nil) {
            return (default, err);
        }

        var ns = slice<ж<yaml.Node>>([
            Ꮡ(new yaml.Node(
                Kind: yaml.ScalarNode,
                Tag: yamlStringScalar,
                Value: item.Key)),
            nn
        ]);
        nodes = appendꓸꓸꓸ(nodes, ns);
    }

    n.Content = [
        Ꮡ(new yaml.Node(
            Kind: yaml.MappingNode,
            Content: nodes))
    ];

    var (ᴛ1, ᴛ2) = yaml.Marshal(Ꮡn);
    return (ᴛ1, ᴛ2);
}

internal static error UnmarshalYAML⁔(/*this*/ ref YAMLMapSlice s, ж<yaml.Node> node) {
    return s.unmarshalYAML(newYAMLWalker(), node, 0);
}

internal static error unmarshalYAML⁔(/*this*/ ref YAMLMapSlice s, ж<yamlWalker> Ꮡw, ж<yaml.Node> Ꮡnode, nint depth) {
    ref var w = ref Ꮡw.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    if (depth > defaultMaxNestingDepth) {
        return errMaxNestingDepth;
    }

    if (typeutils.IsNil(s)) {
        s = new YAMLMapSlice(new YAMLMapItem[]{}.slice());
    }
    if (Ꮡnode == nil) {
        s = default;
        return default;
    }

    const nint sensibleAllocDivider = 2;
    var m = slices.Grow<YAMLMapSlice, YAMLMapItem>(s, len(node.Content) / sensibleAllocDivider);
    m = m[..0];

    for (nint i = 0; i < len(node.Content); i += 2) {
        var errΔ1 = w.account(); if (errΔ1 != nil) {
            return errΔ1;
        }

        YAMLMapItem nmi = default;
        var (k, err) = yamlStringScalarC(node.Content[i]);
        if (err != nil) {
            return fmt.Errorf("unable to decode YAML map key: %w: %w"u8, err, ErrYAML);
        }
        nmi.Key = k;
        (var v, err) = Ꮡw.node(node.Content[i + 1], depth + 1);
        if (err != nil) {
            return fmt.Errorf("unable to process YAML map value for key %q: %w: %w"u8, k, err, ErrYAML);
        }
        nmi.Value = v;
        m = append(m, nmi);
    }

    s = m;

    return default;
}

internal static (ж<yaml.Node>, error) json2yaml(any item, nint depth) {
    if (depth > defaultMaxNestingDepth) {
        return (default, errMaxNestingDepth);
    }

    if (typeutils.IsNil(item)) {
        return (Ꮡ(new yaml.Node(
            Kind: yaml.ScalarNode,
            Value: "null"
        )), default);
    }

    switch (item.type()) {
    case {} Δval when Δval._<ifaces.Ordered>(out var val): {
        return orderedYAML(val, depth);
    }
    case map<@string, any> val: {
        ref var n = ref heap(new yaml.Node(), out var Ꮡn);
        n.Kind = yaml.MappingNode;
        var keys = new slice<@string>(0, len(val));
        foreach (var (k, _) in val) {
            keys = append(keys, k);
        }
        sort.Strings(keys);

        foreach (var (_, vᴛ1) in range(keys)) {
            ref var k = ref heap(new @string(), out var Ꮡk);
            k = vᴛ1;

            var v = val[k];
            var (childNode, err) = json2yaml(v, depth + 1);
            if (err != nil) {
                return (default, err);
            }
            n.Content = append(n.Content, Ꮡ(new yaml.Node(
                Kind: yaml.ScalarNode,
                Tag: yamlStringScalar,
                Value: k
            )), childNode);
        }
        return (Ꮡn, default);
    }
    case slice<any> val: {
        ref var n = ref heap(new yaml.Node(), out var Ꮡn);
        n.Kind = yaml.SequenceNode;
        foreach (var i in range(len(val))) {
            var (childNode, err) = json2yaml(val[i], depth + 1);
            if (err != nil) {
                return (default, err);
            }
            n.Content = append(n.Content, childNode);
        }
        return (Ꮡn, default);
    }
    case @string valᴛ1: {
        ref var val = ref heap(valᴛ1, out var Ꮡval);
        return (Ꮡ(new yaml.Node(
            Kind: yaml.ScalarNode,
            Tag: yamlStringScalar,
            Value: val
        )), default);
    }
    case float32 val: {
        return floatNode(val);
    }
    case float64 val: {
        return floatNode(val);
    }
    case nint val: {
        return integerNode(val);
    }
    case int8 val: {
        return integerNode(val);
    }
    case int16 val: {
        return integerNode(val);
    }
    case int32 val: {
        return integerNode(val);
    }
    case int64 val: {
        return integerNode(val);
    }
    case nuint val: {
        return uintegerNode(val);
    }
    case uint8 val: {
        return uintegerNode(val);
    }
    case uint16 val: {
        return uintegerNode(val);
    }
    case uint32 val: {
        return uintegerNode(val);
    }
    case uint64 val: {
        return uintegerNode(val);
    }
    case bool val: {
        return (Ꮡ(new yaml.Node(
            Kind: yaml.ScalarNode,
            Tag: yamlBoolScalar,
            Value: strconv.FormatBool(val)
        )), default);
    }
    default: {
        var val = item;
        return (default, fmt.Errorf("unhandled type: %T: %w"u8, val, ErrYAML));
    }}
}

internal static (ж<yaml.Node>, error) floatNode<T>(T val)
    where T : /* conv.Float */ IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, T, T>, IDivisionOperators<T, T, T>, IIncrementOperators<T>, IDecrementOperators<T>, IUnaryNegationOperators<T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    return (Ꮡ(new yaml.Node(
        Kind: yaml.ScalarNode,
        Tag: yamlFloatScalar,
        Value: conv.FormatFloat(val)
    )), default);
}

internal static (ж<yaml.Node>, error) integerNode<T>(T val)
    where T : /* conv.Signed */ IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, T, T>, IDivisionOperators<T, T, T>, IIncrementOperators<T>, IDecrementOperators<T>, IUnaryNegationOperators<T, T>, IModulusOperators<T, T, T>, IBitwiseOperators<T, T, T>, IShiftOperators<T, int, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    return (Ꮡ(new yaml.Node(
        Kind: yaml.ScalarNode,
        Tag: yamlIntScalar,
        Value: conv.FormatInteger(val)
    )), default);
}

internal static (ж<yaml.Node>, error) uintegerNode<T>(T val)
    where T : /* conv.Unsigned */ IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, T, T>, IDivisionOperators<T, T, T>, IIncrementOperators<T>, IDecrementOperators<T>, IUnaryNegationOperators<T, T>, IModulusOperators<T, T, T>, IBitwiseOperators<T, T, T>, IShiftOperators<T, int, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    return (Ꮡ(new yaml.Node(
        Kind: yaml.ScalarNode,
        Tag: yamlIntScalar,
        Value: conv.FormatUinteger(val)
    )), default);
}

internal static (ж<yaml.Node>, error) orderedYAML<T>(T val, nint depth)
    where T : ifaces.Ordered
{
    ref var retᴛ1 = ref heap<ж<yaml.Node>>(out var Ꮡretᴛ1);
    ref var retᴛ2 = ref heap<error>(out var Ꮡretᴛ2);
    ref var n = ref heap(new yaml.Node(), out var Ꮡn);
    n.Kind = yaml.MappingNode;
    // for key, value := range val.OrderedItems()
    var seqᴛ1 = val.OrderedItems();
    var rangeᴛ1 = new golib.RangeFuncState();
    nint nextᴛ1 = default;
    seqᴛ1([GoFunc("orderedYAML[...]-range1")] (@string key, any value) => {
        rangeᴛ1.Enter();
        var (childNode, err) = json2yaml(value, depth + 1);
        if (err != nil) {
            (Ꮡretᴛ1.ValueSlot, Ꮡretᴛ2.ValueSlot) = (default, err);
            nextᴛ1 = -1;
            return rangeᴛ1.Break();
        }

        Ꮡn.Value.Content = append(Ꮡn.Value.Content, Ꮡ(new yaml.Node(
            Kind: yaml.ScalarNode,
            Tag: yamlStringScalar,
            Value: key
        )), childNode);
        return rangeᴛ1.Continue();
    });
    rangeᴛ1.Exit();
    if (nextᴛ1 == -1) {
        return (retᴛ1, retᴛ2);
    }
    return (Ꮡn, default);
}

} // end yamlutils_package
