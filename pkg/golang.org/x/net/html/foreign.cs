// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using strings = strings_package;

partial class html_package {

internal static void adjustAttributeNames(slice<Attribute> aa, map<@string, @string> nameMap) {
    foreach (var i in range(len(aa))) {
        var (newName, ok) = nameMap[aa[i].Key, ꟷ]; if (ok) {
            aa[i].Key = newName;
        }
    }
}

internal static void adjustForeignAttributes(slice<Attribute> aa) {
    foreach (var (i, a) in range(aa)) {
        if (a.Key == ""u8 || a.Key[0] != 'x') {
            continue;
        }
        var exprᴛ1 = a.Key;
        switch (ᐧ) {
        case {} when exprᴛ1 == "xlink:actuate"u8 || exprᴛ1 == "xlink:arcrole"u8 || exprᴛ1 == "xlink:href"u8 || exprᴛ1 == "xlink:role"u8 || exprᴛ1 == "xlink:show"u8 || exprᴛ1 == "xlink:title"u8 || exprᴛ1 == "xlink:type"u8 || exprᴛ1 == "xml:lang"u8 || exprᴛ1 == "xml:space"u8 || exprᴛ1 == "xmlns:xlink"u8: {
            nint j = strings.Index(a.Key, ":");
            aa[i].Namespace = a.Key.slice(0, j);
            aa[i].Key = a.Key.slice(j + 1);
            break;
        }}

    }
}

internal static bool htmlIntegrationPoint(ref Node n) {
    if (n.Type != ElementNode) {
        return false;
    }
    var exprᴛ1 = n.Namespace;
    switch (ᐧ) {
    case {} when exprᴛ1 == "math"u8: {
        if (n.Data == "annotation-xml"u8) {
            foreach (var (_, a) in range(n.Attr)) {
                if (a.Key == "encoding"u8) {
                    if (strings.EqualFold(a.Val, "text/html") || strings.EqualFold(a.Val, "application/xhtml+xml")) {
                        return true;
                    }
                }
            }
        }
        break;
    }
    case {} when exprᴛ1 == "svg"u8: {
        var exprᴛ2 = n.Data;
        switch (ᐧ) {
        case {} when exprᴛ2 == "desc"u8 || exprᴛ2 == "foreignObject"u8 || exprᴛ2 == "title"u8: {
            return true;
        }}

        break;
    }}

    return false;
}

internal static bool mathMLTextIntegrationPoint(ref Node n) {
    if (n.Namespace != "math"u8) {
        return false;
    }
    var exprᴛ1 = n.Data;
    switch (ᐧ) {
    case {} when exprᴛ1 == "mi"u8 || exprᴛ1 == "mo"u8 || exprᴛ1 == "mn"u8 || exprᴛ1 == "ms"u8 || exprᴛ1 == "mtext"u8: {
        return true;
    }}

    return false;
}

[GoLazy] partial class lazyᴛbreakout { internal static map<@string, bool> breakout = new map<@string, bool>{
    ["b"] = true,
    ["big"] = true,
    ["blockquote"] = true,
    ["body"] = true,
    ["br"] = true,
    ["center"] = true,
    ["code"] = true,
    ["dd"] = true,
    ["div"] = true,
    ["dl"] = true,
    ["dt"] = true,
    ["em"] = true,
    ["embed"] = true,
    ["h1"] = true,
    ["h2"] = true,
    ["h3"] = true,
    ["h4"] = true,
    ["h5"] = true,
    ["h6"] = true,
    ["head"] = true,
    ["hr"] = true,
    ["i"] = true,
    ["img"] = true,
    ["li"] = true,
    ["listing"] = true,
    ["menu"] = true,
    ["meta"] = true,
    ["nobr"] = true,
    ["ol"] = true,
    ["p"] = true,
    ["pre"] = true,
    ["ruby"] = true,
    ["s"] = true,
    ["small"] = true,
    ["span"] = true,
    ["strong"] = true,
    ["strike"] = true,
    ["sub"] = true,
    ["sup"] = true,
    ["table"] = true,
    ["tt"] = true,
    ["u"] = true,
    ["ul"] = true,
    ["var"] = true
}; }

[GoLazy] partial class lazyᴛsvgTagNameAdjustments { internal static map<@string, @string> svgTagNameAdjustments = new map<@string, @string>{
    ["altglyph"] = "altGlyph",
    ["altglyphdef"] = "altGlyphDef",
    ["altglyphitem"] = "altGlyphItem",
    ["animatecolor"] = "animateColor",
    ["animatemotion"] = "animateMotion",
    ["animatetransform"] = "animateTransform",
    ["clippath"] = "clipPath",
    ["feblend"] = "feBlend",
    ["fecolormatrix"] = "feColorMatrix",
    ["fecomponenttransfer"] = "feComponentTransfer",
    ["fecomposite"] = "feComposite",
    ["feconvolvematrix"] = "feConvolveMatrix",
    ["fediffuselighting"] = "feDiffuseLighting",
    ["fedisplacementmap"] = "feDisplacementMap",
    ["fedistantlight"] = "feDistantLight",
    ["feflood"] = "feFlood",
    ["fefunca"] = "feFuncA",
    ["fefuncb"] = "feFuncB",
    ["fefuncg"] = "feFuncG",
    ["fefuncr"] = "feFuncR",
    ["fegaussianblur"] = "feGaussianBlur",
    ["feimage"] = "feImage",
    ["femerge"] = "feMerge",
    ["femergenode"] = "feMergeNode",
    ["femorphology"] = "feMorphology",
    ["feoffset"] = "feOffset",
    ["fepointlight"] = "fePointLight",
    ["fespecularlighting"] = "feSpecularLighting",
    ["fespotlight"] = "feSpotLight",
    ["fetile"] = "feTile",
    ["feturbulence"] = "feTurbulence",
    ["foreignobject"] = "foreignObject",
    ["glyphref"] = "glyphRef",
    ["lineargradient"] = "linearGradient",
    ["radialgradient"] = "radialGradient",
    ["textpath"] = "textPath"
}; }

internal static map<@string, @string> mathMLAttributeAdjustments = new map<@string, @string>{
    ["definitionurl"] = "definitionURL"
};

[GoLazy] partial class lazyᴛsvgAttributeAdjustments { internal static map<@string, @string> svgAttributeAdjustments = new map<@string, @string>{
    ["attributename"] = "attributeName",
    ["attributetype"] = "attributeType",
    ["basefrequency"] = "baseFrequency",
    ["baseprofile"] = "baseProfile",
    ["calcmode"] = "calcMode",
    ["clippathunits"] = "clipPathUnits",
    ["diffuseconstant"] = "diffuseConstant",
    ["edgemode"] = "edgeMode",
    ["filterunits"] = "filterUnits",
    ["glyphref"] = "glyphRef",
    ["gradienttransform"] = "gradientTransform",
    ["gradientunits"] = "gradientUnits",
    ["kernelmatrix"] = "kernelMatrix",
    ["kernelunitlength"] = "kernelUnitLength",
    ["keypoints"] = "keyPoints",
    ["keysplines"] = "keySplines",
    ["keytimes"] = "keyTimes",
    ["lengthadjust"] = "lengthAdjust",
    ["limitingconeangle"] = "limitingConeAngle",
    ["markerheight"] = "markerHeight",
    ["markerunits"] = "markerUnits",
    ["markerwidth"] = "markerWidth",
    ["maskcontentunits"] = "maskContentUnits",
    ["maskunits"] = "maskUnits",
    ["numoctaves"] = "numOctaves",
    ["pathlength"] = "pathLength",
    ["patterncontentunits"] = "patternContentUnits",
    ["patterntransform"] = "patternTransform",
    ["patternunits"] = "patternUnits",
    ["pointsatx"] = "pointsAtX",
    ["pointsaty"] = "pointsAtY",
    ["pointsatz"] = "pointsAtZ",
    ["preservealpha"] = "preserveAlpha",
    ["preserveaspectratio"] = "preserveAspectRatio",
    ["primitiveunits"] = "primitiveUnits",
    ["refx"] = "refX",
    ["refy"] = "refY",
    ["repeatcount"] = "repeatCount",
    ["repeatdur"] = "repeatDur",
    ["requiredextensions"] = "requiredExtensions",
    ["requiredfeatures"] = "requiredFeatures",
    ["specularconstant"] = "specularConstant",
    ["specularexponent"] = "specularExponent",
    ["spreadmethod"] = "spreadMethod",
    ["startoffset"] = "startOffset",
    ["stddeviation"] = "stdDeviation",
    ["stitchtiles"] = "stitchTiles",
    ["surfacescale"] = "surfaceScale",
    ["systemlanguage"] = "systemLanguage",
    ["tablevalues"] = "tableValues",
    ["targetx"] = "targetX",
    ["targety"] = "targetY",
    ["textlength"] = "textLength",
    ["viewbox"] = "viewBox",
    ["viewtarget"] = "viewTarget",
    ["xchannelselector"] = "xChannelSelector",
    ["ychannelselector"] = "yChannelSelector",
    ["zoomandpan"] = "zoomAndPan"
}; }

} // end html_package
