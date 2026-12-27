namespace go.github.com.modern_go;

using reflect = reflect_package;

partial class reflect2_package {

partial struct safeStructType {
    /*embed*/ internal safeType safeType;
}

internal static partial StructField FieldByName⁔(/*this*/ ref safeStructType type2, @string name) {
    ref var field = ref heap<reflect_package.StructField>(out var Ꮡfield);
    (field, var found) = type2.Type.FieldByName(name);
    if (!found) {
        throw panic("field " + name + " not found");
    }
    return new safeFieldжStructField(Ꮡ(new safeField(StructField: field)));
}

internal static partial StructField Field⁔(/*this*/ ref safeStructType type2, nint i) {
    return new safeFieldжStructField(Ꮡ(new safeField(StructField: type2.Type.Field(i))));
}

internal static partial StructField FieldByIndex⁔(/*this*/ ref safeStructType type2, slice<nint> index) {
    return new safeFieldжStructField(Ꮡ(new safeField(StructField: type2.Type.FieldByIndex(index))));
}

internal static partial StructField FieldByNameFunc⁔(/*this*/ ref safeStructType type2, Func<@string, bool> match) {
    ref var field = ref heap<reflect_package.StructField>(out var Ꮡfield);
    (field, var found) = type2.Type.FieldByNameFunc(match);
    if (!found) {
        throw panic("field match condition not found in " + type2.Type.String());
    }
    return new safeFieldжStructField(Ꮡ(new safeField(StructField: field)));
}

} // end reflect2_package
