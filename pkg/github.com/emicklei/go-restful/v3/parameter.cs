namespace go.github.com.emicklei.go_restful.v3;

using sort = sort_package;

partial class restful_package {

public static UntypedInt PathParameterKind => iota;
public static UntypedInt QueryParameterKind => 1;
public static UntypedInt BodyParameterKind => 2;
public static UntypedInt HeaderParameterKind => 3;
public static UntypedInt FormParameterKind => 4;
public static UntypedInt MultiPartFormParameterKind => 5;
public static readonly CollectionFormat CollectionFormatCSV = "csv"u8;
public static readonly CollectionFormat CollectionFormatSSV = "ssv"u8;
public static readonly CollectionFormat CollectionFormatTSV = "tsv"u8;
public static readonly CollectionFormat CollectionFormatPipes = "pipes"u8;
public static readonly CollectionFormat CollectionFormatMulti = "multi"u8;

partial struct CollectionFormat /*@string*/;

internal static @string String⁔(/*this*/ CollectionFormat cf) {
    return (@string)cf;
}

partial struct Parameter {
    internal ж<ParameterData> data;
}

partial struct ParameterData {
    /*embed*/ public ExtensionProperties ExtensionProperties;
    public @string Name, Description, DataType, DataFormat;
    public nint Kind;
    public bool Required;
    public map<@string, @string> AllowableValues;
    public slice<@string> PossibleValues;
    public bool AllowMultiple;
    public bool AllowEmptyValue;
    public @string DefaultValue;
    public @string CollectionFormat;
    public @string Pattern;
    public ж<float64> Minimum;
    public ж<float64> Maximum;
    public ж<int64> MinLength;
    public ж<int64> MaxLength;
    public ж<int64> MinItems;
    public ж<int64> MaxItems;
    public bool UniqueItems;
}

internal static ParameterData Data⁔(/*this*/ ref Parameter p) {
    return p.data.Value;
}

internal static nint Kind⁔(/*this*/ ref Parameter p) {
    return p.data.Kind;
}

internal static ж<Parameter> bePath⁔(/*this*/ ж<Parameter> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.data.Kind = PathParameterKind;
    return Ꮡp;
}
internal static ж<Parameter> beQuery⁔(/*this*/ ж<Parameter> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.data.Kind = QueryParameterKind;
    return Ꮡp;
}
internal static ж<Parameter> beBody⁔(/*this*/ ж<Parameter> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.data.Kind = BodyParameterKind;
    return Ꮡp;
}

internal static ж<Parameter> beHeader⁔(/*this*/ ж<Parameter> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.data.Kind = HeaderParameterKind;
    return Ꮡp;
}

internal static ж<Parameter> beForm⁔(/*this*/ ж<Parameter> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.data.Kind = FormParameterKind;
    return Ꮡp;
}

internal static ж<Parameter> beMultiPartForm⁔(/*this*/ ж<Parameter> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.data.Kind = MultiPartFormParameterKind;
    return Ꮡp;
}

internal static ж<Parameter> Required⁔(/*this*/ ж<Parameter> Ꮡp, bool @required) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.data.Required = @required;
    return Ꮡp;
}

internal static ж<Parameter> AllowMultiple⁔(/*this*/ ж<Parameter> Ꮡp, bool multiple) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.data.AllowMultiple = multiple;
    return Ꮡp;
}

internal static ж<Parameter> AddExtension⁔(/*this*/ ж<Parameter> Ꮡp, @string key, any value) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.data.of(ParameterData.ᏑExtensionProperties).AddExtension(key, value);
    return Ꮡp;
}

internal static ж<Parameter> AllowEmptyValue⁔(/*this*/ ж<Parameter> Ꮡp, bool multiple) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.data.AllowEmptyValue = multiple;
    return Ꮡp;
}

internal static ж<Parameter> AllowableValues⁔(/*this*/ ж<Parameter> Ꮡp, map<@string, @string> values) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.data.AllowableValues = values;

    var allowableSortedKeys = new slice<@string>(0, len(values));
    foreach (var (k, _) in values) {
        allowableSortedKeys = append(allowableSortedKeys, k);
    }
    sort.Strings(allowableSortedKeys);

    p.data.PossibleValues = new slice<@string>(0, len(values));
    foreach (var (_, k) in range(allowableSortedKeys)) {
        p.data.PossibleValues = append(p.data.PossibleValues, values[k]);
    }
    return Ꮡp;
}

internal static ж<Parameter> PossibleValues⁔(/*this*/ ж<Parameter> Ꮡp, slice<@string> values) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.data.PossibleValues = values;
    return Ꮡp;
}

internal static ж<Parameter> DataType⁔(/*this*/ ж<Parameter> Ꮡp, @string typeName) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.data.DataType = typeName;
    return Ꮡp;
}

internal static ж<Parameter> DataFormat⁔(/*this*/ ж<Parameter> Ꮡp, @string formatName) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.data.DataFormat = formatName;
    return Ꮡp;
}

internal static ж<Parameter> DefaultValue⁔(/*this*/ ж<Parameter> Ꮡp, @string stringRepresentation) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.data.DefaultValue = stringRepresentation;
    return Ꮡp;
}

internal static ж<Parameter> Description⁔(/*this*/ ж<Parameter> Ꮡp, @string doc) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.data.Description = doc;
    return Ꮡp;
}

internal static ж<Parameter> CollectionFormat⁔(/*this*/ ж<Parameter> Ꮡp, CollectionFormat format) {
    ref var p = ref Ꮡp.DerefOrNull();

    var evalᴛ1 = format.String();
    p.data.CollectionFormat = evalᴛ1;
    return Ꮡp;
}

internal static ж<Parameter> Pattern⁔(/*this*/ ж<Parameter> Ꮡp, @string pattern) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.data.Pattern = pattern;
    return Ꮡp;
}

internal static ж<Parameter> Minimum⁔(/*this*/ ж<Parameter> Ꮡp, float64 minimumʗp) {
    ref var p = ref Ꮡp.DerefOrNull();
    ref var minimum = ref heap(minimumʗp, out var Ꮡminimum);

    p.data.Minimum = Ꮡminimum;
    return Ꮡp;
}

internal static ж<Parameter> Maximum⁔(/*this*/ ж<Parameter> Ꮡp, float64 maximumʗp) {
    ref var p = ref Ꮡp.DerefOrNull();
    ref var maximum = ref heap(maximumʗp, out var Ꮡmaximum);

    p.data.Maximum = Ꮡmaximum;
    return Ꮡp;
}

internal static ж<Parameter> MinLength⁔(/*this*/ ж<Parameter> Ꮡp, int64 minLengthʗp) {
    ref var p = ref Ꮡp.DerefOrNull();
    ref var minLength = ref heap(minLengthʗp, out var ᏑminLength);

    p.data.MinLength = ᏑminLength;
    return Ꮡp;
}

internal static ж<Parameter> MaxLength⁔(/*this*/ ж<Parameter> Ꮡp, int64 maxLengthʗp) {
    ref var p = ref Ꮡp.DerefOrNull();
    ref var maxLength = ref heap(maxLengthʗp, out var ᏑmaxLength);

    p.data.MaxLength = ᏑmaxLength;
    return Ꮡp;
}

internal static ж<Parameter> MinItems⁔(/*this*/ ж<Parameter> Ꮡp, int64 minItemsʗp) {
    ref var p = ref Ꮡp.DerefOrNull();
    ref var minItems = ref heap(minItemsʗp, out var ᏑminItems);

    p.data.MinItems = ᏑminItems;
    return Ꮡp;
}

internal static ж<Parameter> MaxItems⁔(/*this*/ ж<Parameter> Ꮡp, int64 maxItemsʗp) {
    ref var p = ref Ꮡp.DerefOrNull();
    ref var maxItems = ref heap(maxItemsʗp, out var ᏑmaxItems);

    p.data.MaxItems = ᏑmaxItems;
    return Ꮡp;
}

internal static ж<Parameter> UniqueItems⁔(/*this*/ ж<Parameter> Ꮡp, bool uniqueItems) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.data.UniqueItems = uniqueItems;
    return Ꮡp;
}

} // end restful_package
