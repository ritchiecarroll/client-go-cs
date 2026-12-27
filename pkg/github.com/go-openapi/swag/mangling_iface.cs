// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi;

using mangling = global::go.github.com.go_openapi.swag.mangling_package;
using global::go.github.com.go_openapi.swag;
using ꓸꓸꓸstring = variadic<@string>;

partial class swag_package {

public static readonly ж<mangling.PrefixFunc> ᏑGoNamePrefixFunc = new StaticBox<mangling.PrefixFunc>(default(mangling.PrefixFunc));
public static ref mangling.PrefixFunc GoNamePrefixFunc => ref ((StaticBox<mangling.PrefixFunc>)ᏑGoNamePrefixFunc).ValueSlot;

internal static readonly ж<mangling.NameMangler> ᏑswagNameMangler = new StaticBox<mangling.NameMangler>(default(mangling.NameMangler));
internal static ref mangling.NameMangler swagNameMangler => ref ((StaticBox<mangling.NameMangler>)ᏑswagNameMangler).ValueSlot;
internal static void initᴛswagNameMangler() { swagNameMangler = mangling.NewNameMangler(
    mangling.WithGoNamePrefixFuncPtr(ᏑGoNamePrefixFunc)); }

public static void AddInitialisms(params ꓸꓸꓸstring wordsʗp) {
    var words = wordsʗp;

    swagNameMangler.AddInitialisms(words.ꓸꓸꓸ);
}

public static @string Camelize(@string word) { return swagNameMangler.Camelize(word); }

public static @string ToFileName(@string name) { return swagNameMangler.ToFileName(name); }

public static @string ToCommandName(@string name) { return swagNameMangler.ToCommandName(name); }

public static @string ToHumanNameLower(@string name) { return swagNameMangler.ToHumanNameLower(name); }

public static @string ToHumanNameTitle(@string name) { return swagNameMangler.ToHumanNameTitle(name); }

public static @string ToJSONName(@string name) { return swagNameMangler.ToJSONName(name); }

public static @string ToVarName(@string name) { return swagNameMangler.ToVarName(name); }

public static @string ToGoName(@string name) { return swagNameMangler.ToGoName(name); }

} // end swag_package
