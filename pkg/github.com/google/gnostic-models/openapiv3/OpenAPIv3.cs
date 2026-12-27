// Copyright 2020 Google LLC. All Rights Reserved.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//    http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

namespace go.github.com.google.gnostic_models.openapiv3;

using fmt = fmt_package;
using regexp = regexp_package;
using strings = strings_package;
using yaml = global::go.go.yaml.@in.yaml.v3.yaml_package;
using compiler = global::go.github.com.google.gnostic_models.compiler_package;
using anypb = global::go.google.golang.org.protobuf.types.known.anypb_package;
using global::go.github.com.google.gnostic_models;

partial class openapi_v3_package {

public static @string Version() {
    return "openapi_v3";
}

public static (ж<AdditionalPropertiesItem>, error) NewAdditionalPropertiesItem(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new AdditionalPropertiesItem());
    var matched = false;
    {
        var (m, okΔ1) = compiler.UnpackMap(@in);
        if (okΔ1) {
            var (t, matchingError) = NewSchemaOrReference(m, compiler.NewContext("schemaOrReference", m, context));
            if (matchingError == nil) {
                x.Oneof = new AdditionalPropertiesItem_SchemaOrReferenceжisAdditionalPropertiesItem_Oneof(Ꮡ(new AdditionalPropertiesItem_SchemaOrReference(SchemaOrReference: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    ref var boolValue = ref heap<bool>(out var ᏑboolValue);
    (boolValue, var ok) = compiler.BoolForScalarNode(@in);
    if (ok) {
        x.Oneof = new AdditionalPropertiesItem_BooleanжisAdditionalPropertiesItem_Oneof(Ꮡ(new AdditionalPropertiesItem_Boolean(Boolean: boolValue)));
        matched = true;
    }
    if (matched) {
        errors = new slice<error>(0);
    } else {
        @string message = "contains an invalid AdditionalPropertiesItem";
        var err = compiler.NewError(context, message);
        errors = [new compiler.Errorжerror(err)];
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Any>, error) NewAny(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Any());
    var bytes = compiler.Marshal(@in);
    x.Yaml = (@string)bytes;
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<AnyOrExpression>, error) NewAnyOrExpression(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new AnyOrExpression());
    var matched = false;
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewAny(m, compiler.NewContext("any", m, context));
            if (matchingError == nil) {
                x.Oneof = new AnyOrExpression_AnyжisAnyOrExpression_Oneof(Ꮡ(new AnyOrExpression_Any(Any: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewExpression(m, compiler.NewContext("expression", m, context));
            if (matchingError == nil) {
                x.Oneof = new AnyOrExpression_ExpressionжisAnyOrExpression_Oneof(Ꮡ(new AnyOrExpression_Expression(Expression: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    if (matched) {
        errors = new slice<error>(0);
    } else {
        @string message = "contains an invalid AnyOrExpression";
        var err = compiler.NewError(context, message);
        errors = [new compiler.Errorжerror(err)];
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Callback>, error) NewCallback(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Callback());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>([]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0, pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        x.Path = new slice<ж<NamedPathItem>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (true) {
                    var pair = Ꮡ(new NamedPathItem());
                    pair.Name = k;
                    error err = default;
                    (pair.Value.Value, err) = NewPathItem(v, compiler.NewContext(k, v, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Path = append(x.Path, pair);
                }
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ2) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ2) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<CallbackOrReference>, error) NewCallbackOrReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new CallbackOrReference());
    var matched = false;
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewCallback(m, compiler.NewContext("callback", m, context));
            if (matchingError == nil) {
                x.Oneof = new CallbackOrReference_CallbackжisCallbackOrReference_Oneof(Ꮡ(new CallbackOrReference_Callback(Callback: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewReference(m, compiler.NewContext("reference", m, context));
            if (matchingError == nil) {
                x.Oneof = new CallbackOrReference_ReferenceжisCallbackOrReference_Oneof(Ꮡ(new CallbackOrReference_Reference(Reference: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    if (matched) {
        errors = new slice<error>(0);
    } else {
        @string message = "contains an invalid CallbackOrReference";
        var err = compiler.NewError(context, message);
        errors = [new compiler.Errorжerror(err)];
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<CallbacksOrReferences>, error) NewCallbacksOrReferences(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new CallbacksOrReferences());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedCallbackOrReference>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedCallbackOrReference());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewCallbackOrReference(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Components>, error) NewComponents(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Components());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["callbacks", "examples", "headers", "links", "parameters", "requestBodies", "responses", "schemas", "securitySchemes"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "schemas");
        if (v1 != nil) {
            error err = default;
            (x.Schemas, err) = NewSchemasOrReferences(v1, compiler.NewContext("schemas", v1, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v2 = compiler.MapValueForKey(m, "responses");
        if (v2 != nil) {
            error err = default;
            (x.Responses, err) = NewResponsesOrReferences(v2, compiler.NewContext("responses", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v3 = compiler.MapValueForKey(m, "parameters");
        if (v3 != nil) {
            error err = default;
            (x.Parameters, err) = NewParametersOrReferences(v3, compiler.NewContext("parameters", v3, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v4 = compiler.MapValueForKey(m, "examples");
        if (v4 != nil) {
            error err = default;
            (x.Examples, err) = NewExamplesOrReferences(v4, compiler.NewContext("examples", v4, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v5 = compiler.MapValueForKey(m, "requestBodies");
        if (v5 != nil) {
            error err = default;
            (x.RequestBodies, err) = NewRequestBodiesOrReferences(v5, compiler.NewContext("requestBodies", v5, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v6 = compiler.MapValueForKey(m, "headers");
        if (v6 != nil) {
            error err = default;
            (x.Headers, err) = NewHeadersOrReferences(v6, compiler.NewContext("headers", v6, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v7 = compiler.MapValueForKey(m, "securitySchemes");
        if (v7 != nil) {
            error err = default;
            (x.SecuritySchemes, err) = NewSecuritySchemesOrReferences(v7, compiler.NewContext("securitySchemes", v7, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v8 = compiler.MapValueForKey(m, "links");
        if (v8 != nil) {
            error err = default;
            (x.Links, err) = NewLinksOrReferences(v8, compiler.NewContext("links", v8, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v9 = compiler.MapValueForKey(m, "callbacks");
        if (v9 != nil) {
            error err = default;
            (x.Callbacks, err) = NewCallbacksOrReferences(v9, compiler.NewContext("callbacks", v9, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Contact>, error) NewContact(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Contact());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["email", "name", "url"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "url");
        if (v2 != nil) {
            (x.Url, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for url: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "email");
        if (v3 != nil) {
            (x.Email, ok) = compiler.StringForScalarNode(v3);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for email: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<DefaultType>, error) NewDefaultType(ж<yaml.Node> Ꮡin, ж<compiler.Context> context) {
    ref var @in = ref Ꮡin.DerefOrNull();

    var errors = new slice<error>(0);
    var x = Ꮡ(new DefaultType());
    var matched = false;
    var exprᴛ1 = @in.Tag;
    switch (ᐧ) {
    case {} when exprᴛ1 == "!!bool"u8: {
        ref var v = ref heap(new bool(), out var Ꮡv);
        (v, matched) = compiler.BoolForScalarNode(Ꮡin);
        x.Oneof = new DefaultType_BooleanжisDefaultType_Oneof(Ꮡ(new DefaultType_Boolean(Boolean: v)));
        break;
    }
    case {} when exprᴛ1 == "!!str"u8: {
        ref var v = ref heap(new @string(), out var Ꮡv);
        (v, matched) = compiler.StringForScalarNode(Ꮡin);
        x.Oneof = new DefaultType_String_жisDefaultType_Oneof(Ꮡ(new DefaultType_String_(String_: v)));
        break;
    }
    case {} when exprᴛ1 == "!!float"u8: {
        ref var v = ref heap(new float64(), out var Ꮡv);
        (v, matched) = compiler.FloatForScalarNode(Ꮡin);
        x.Oneof = new DefaultType_NumberжisDefaultType_Oneof(Ꮡ(new DefaultType_Number(Number: v)));
        break;
    }
    case {} when exprᴛ1 == "!!int"u8: {
        int64 v = default;
        (v, matched) = compiler.IntForScalarNode(Ꮡin);
        x.Oneof = new DefaultType_NumberжisDefaultType_Oneof(Ꮡ(new DefaultType_Number(Number: (float64)v)));
        break;
    }}

    if (matched) {
        errors = new slice<error>(0);
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Discriminator>, error) NewDiscriminator(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Discriminator());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["propertyName"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["mapping", "propertyName"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "propertyName");
        if (v1 != nil) {
            (x.PropertyName, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for propertyName: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "mapping");
        if (v2 != nil) {
            error err = default;
            (x.Mapping, err) = NewStrings(v2, compiler.NewContext("mapping", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Document>, error) NewDocument(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Document());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["info", "openapi", "paths"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["components", "externalDocs", "info", "openapi", "paths", "security", "servers", "tags"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "openapi");
        if (v1 != nil) {
            (x.Openapi, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for openapi: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "info");
        if (v2 != nil) {
            error err = default;
            (x.Info, err) = NewInfo(v2, compiler.NewContext("info", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v3 = compiler.MapValueForKey(m, "servers");
        if (v3 != nil) {
            x.Servers = new slice<ж<Server>>(0);
            var (a, okΔ1) = compiler.SequenceNodeForNode(v3);
            if (okΔ1) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewServer(item, compiler.NewContext("servers", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Servers = append(x.Servers, y);
                }
            }
        }
        var v4 = compiler.MapValueForKey(m, "paths");
        if (v4 != nil) {
            error err = default;
            (x.Paths, err) = NewPaths(v4, compiler.NewContext("paths", v4, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v5 = compiler.MapValueForKey(m, "components");
        if (v5 != nil) {
            error err = default;
            (x.Components, err) = NewComponents(v5, compiler.NewContext("components", v5, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v6 = compiler.MapValueForKey(m, "security");
        if (v6 != nil) {
            x.Security = new slice<ж<SecurityRequirement>>(0);
            var (a, okΔ2) = compiler.SequenceNodeForNode(v6);
            if (okΔ2) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewSecurityRequirement(item, compiler.NewContext("security", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Security = append(x.Security, y);
                }
            }
        }
        var v7 = compiler.MapValueForKey(m, "tags");
        if (v7 != nil) {
            x.Tags = new slice<ж<Tag>>(0);
            var (a, okΔ3) = compiler.SequenceNodeForNode(v7);
            if (okΔ3) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewTag(item, compiler.NewContext("tags", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Tags = append(x.Tags, y);
                }
            }
        }
        var v8 = compiler.MapValueForKey(m, "externalDocs");
        if (v8 != nil) {
            error err = default;
            (x.ExternalDocs, err) = NewExternalDocs(v8, compiler.NewContext("externalDocs", v8, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ4) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ4) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Encoding>, error) NewEncoding(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Encoding());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["allowReserved", "contentType", "explode", "headers", "style"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "contentType");
        if (v1 != nil) {
            (x.ContentType, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for contentType: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "headers");
        if (v2 != nil) {
            error err = default;
            (x.Headers, err) = NewHeadersOrReferences(v2, compiler.NewContext("headers", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v3 = compiler.MapValueForKey(m, "style");
        if (v3 != nil) {
            (x.Style, ok) = compiler.StringForScalarNode(v3);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for style: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v4 = compiler.MapValueForKey(m, "explode");
        if (v4 != nil) {
            (x.Explode, ok) = compiler.BoolForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for explode: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v5 = compiler.MapValueForKey(m, "allowReserved");
        if (v5 != nil) {
            (x.AllowReserved, ok) = compiler.BoolForScalarNode(v5);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for allowReserved: %s"u8, compiler.Display(v5));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Encodings>, error) NewEncodings(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Encodings());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedEncoding>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedEncoding());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewEncoding(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Example>, error) NewExample(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Example());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["description", "externalValue", "summary", "value"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "summary");
        if (v1 != nil) {
            (x.Summary, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for summary: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "description");
        if (v2 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "value");
        if (v3 != nil) {
            error err = default;
            (x.Value.Value, err) = NewAny(v3, compiler.NewContext("value", v3, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v4 = compiler.MapValueForKey(m, "externalValue");
        if (v4 != nil) {
            (x.ExternalValue, ok) = compiler.StringForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for externalValue: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<ExampleOrReference>, error) NewExampleOrReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new ExampleOrReference());
    var matched = false;
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewExample(m, compiler.NewContext("example", m, context));
            if (matchingError == nil) {
                x.Oneof = new ExampleOrReference_ExampleжisExampleOrReference_Oneof(Ꮡ(new ExampleOrReference_Example(Example: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewReference(m, compiler.NewContext("reference", m, context));
            if (matchingError == nil) {
                x.Oneof = new ExampleOrReference_ReferenceжisExampleOrReference_Oneof(Ꮡ(new ExampleOrReference_Reference(Reference: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    if (matched) {
        errors = new slice<error>(0);
    } else {
        @string message = "contains an invalid ExampleOrReference";
        var err = compiler.NewError(context, message);
        errors = [new compiler.Errorжerror(err)];
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<ExamplesOrReferences>, error) NewExamplesOrReferences(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new ExamplesOrReferences());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedExampleOrReference>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedExampleOrReference());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewExampleOrReference(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Expression>, error) NewExpression(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Expression());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedAny());
                pair.Name = k;
                var result = Ꮡ(new Any());
                var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                if (handled) {
                    if (err != nil) {
                        errors = append(errors, err);
                    } else {
                        var bytes = compiler.Marshal(v);
                        result.Yaml = (@string)bytes;
                        result.Value.Value = resultFromExt;
                        pair.Value.Value = result;
                    }
                } else {
                    (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<ExternalDocs>, error) NewExternalDocs(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new ExternalDocs());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["url"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["description", "url"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "description");
        if (v1 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "url");
        if (v2 != nil) {
            (x.Url, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for url: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Header>, error) NewHeader(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Header());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["allowEmptyValue", "allowReserved", "content", "deprecated", "description", "example", "examples", "explode", "required", "schema", "style"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "description");
        if (v1 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "required");
        if (v2 != nil) {
            (x.Required, ok) = compiler.BoolForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for required: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "deprecated");
        if (v3 != nil) {
            (x.Deprecated, ok) = compiler.BoolForScalarNode(v3);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for deprecated: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v4 = compiler.MapValueForKey(m, "allowEmptyValue");
        if (v4 != nil) {
            (x.AllowEmptyValue, ok) = compiler.BoolForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for allowEmptyValue: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v5 = compiler.MapValueForKey(m, "style");
        if (v5 != nil) {
            (x.Style, ok) = compiler.StringForScalarNode(v5);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for style: %s"u8, compiler.Display(v5));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v6 = compiler.MapValueForKey(m, "explode");
        if (v6 != nil) {
            (x.Explode, ok) = compiler.BoolForScalarNode(v6);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for explode: %s"u8, compiler.Display(v6));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v7 = compiler.MapValueForKey(m, "allowReserved");
        if (v7 != nil) {
            (x.AllowReserved, ok) = compiler.BoolForScalarNode(v7);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for allowReserved: %s"u8, compiler.Display(v7));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v8 = compiler.MapValueForKey(m, "schema");
        if (v8 != nil) {
            error err = default;
            (x.Schema, err) = NewSchemaOrReference(v8, compiler.NewContext("schema", v8, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v9 = compiler.MapValueForKey(m, "example");
        if (v9 != nil) {
            error err = default;
            (x.Example, err) = NewAny(v9, compiler.NewContext("example", v9, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v10 = compiler.MapValueForKey(m, "examples");
        if (v10 != nil) {
            error err = default;
            (x.Examples, err) = NewExamplesOrReferences(v10, compiler.NewContext("examples", v10, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v11 = compiler.MapValueForKey(m, "content");
        if (v11 != nil) {
            error err = default;
            (x.Content, err) = NewMediaTypes(v11, compiler.NewContext("content", v11, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<HeaderOrReference>, error) NewHeaderOrReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new HeaderOrReference());
    var matched = false;
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewHeader(m, compiler.NewContext("header", m, context));
            if (matchingError == nil) {
                x.Oneof = new HeaderOrReference_HeaderжisHeaderOrReference_Oneof(Ꮡ(new HeaderOrReference_Header(Header: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewReference(m, compiler.NewContext("reference", m, context));
            if (matchingError == nil) {
                x.Oneof = new HeaderOrReference_ReferenceжisHeaderOrReference_Oneof(Ꮡ(new HeaderOrReference_Reference(Reference: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    if (matched) {
        errors = new slice<error>(0);
    } else {
        @string message = "contains an invalid HeaderOrReference";
        var err = compiler.NewError(context, message);
        errors = [new compiler.Errorжerror(err)];
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<HeadersOrReferences>, error) NewHeadersOrReferences(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new HeadersOrReferences());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedHeaderOrReference>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedHeaderOrReference());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewHeaderOrReference(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Info>, error) NewInfo(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Info());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["title", "version"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["contact", "description", "license", "summary", "termsOfService", "title", "version"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "title");
        if (v1 != nil) {
            (x.Title, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for title: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "description");
        if (v2 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "termsOfService");
        if (v3 != nil) {
            (x.TermsOfService, ok) = compiler.StringForScalarNode(v3);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for termsOfService: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v4 = compiler.MapValueForKey(m, "contact");
        if (v4 != nil) {
            error err = default;
            (x.Contact, err) = NewContact(v4, compiler.NewContext("contact", v4, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v5 = compiler.MapValueForKey(m, "license");
        if (v5 != nil) {
            error err = default;
            (x.License, err) = NewLicense(v5, compiler.NewContext("license", v5, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v6 = compiler.MapValueForKey(m, "version");
        if (v6 != nil) {
            (x.Version, ok) = compiler.StringForScalarNode(v6);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for version: %s"u8, compiler.Display(v6));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v7 = compiler.MapValueForKey(m, "summary");
        if (v7 != nil) {
            (x.Summary, ok) = compiler.StringForScalarNode(v7);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for summary: %s"u8, compiler.Display(v7));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<ItemsItem>, error) NewItemsItem(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new ItemsItem());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value for item array: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.SchemaOrReference = new slice<ж<SchemaOrReference>>(0);
        var (y, err) = NewSchemaOrReference(m, compiler.NewContext("<array>", m, context));
        if (err != nil) {
            return (default, err);
        }
        x.SchemaOrReference = append(x.SchemaOrReference, y);
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<License>, error) NewLicense(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new License());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["name"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["name", "url"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "url");
        if (v2 != nil) {
            (x.Url, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for url: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Link>, error) NewLink(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Link());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["description", "operationId", "operationRef", "parameters", "requestBody", "server"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "operationRef");
        if (v1 != nil) {
            (x.OperationRef, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for operationRef: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "operationId");
        if (v2 != nil) {
            (x.OperationId, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for operationId: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "parameters");
        if (v3 != nil) {
            error err = default;
            (x.Parameters, err) = NewAnyOrExpression(v3, compiler.NewContext("parameters", v3, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v4 = compiler.MapValueForKey(m, "requestBody");
        if (v4 != nil) {
            error err = default;
            (x.RequestBody, err) = NewAnyOrExpression(v4, compiler.NewContext("requestBody", v4, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v5 = compiler.MapValueForKey(m, "description");
        if (v5 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v5);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v5));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v6 = compiler.MapValueForKey(m, "server");
        if (v6 != nil) {
            error err = default;
            (x.Server, err) = NewServer(v6, compiler.NewContext("server", v6, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<LinkOrReference>, error) NewLinkOrReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new LinkOrReference());
    var matched = false;
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewLink(m, compiler.NewContext("link", m, context));
            if (matchingError == nil) {
                x.Oneof = new LinkOrReference_LinkжisLinkOrReference_Oneof(Ꮡ(new LinkOrReference_Link(Link: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewReference(m, compiler.NewContext("reference", m, context));
            if (matchingError == nil) {
                x.Oneof = new LinkOrReference_ReferenceжisLinkOrReference_Oneof(Ꮡ(new LinkOrReference_Reference(Reference: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    if (matched) {
        errors = new slice<error>(0);
    } else {
        @string message = "contains an invalid LinkOrReference";
        var err = compiler.NewError(context, message);
        errors = [new compiler.Errorжerror(err)];
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<LinksOrReferences>, error) NewLinksOrReferences(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new LinksOrReferences());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedLinkOrReference>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedLinkOrReference());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewLinkOrReference(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<MediaType>, error) NewMediaType(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new MediaType());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["encoding", "example", "examples", "schema"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "schema");
        if (v1 != nil) {
            error err = default;
            (x.Schema, err) = NewSchemaOrReference(v1, compiler.NewContext("schema", v1, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v2 = compiler.MapValueForKey(m, "example");
        if (v2 != nil) {
            error err = default;
            (x.Example, err) = NewAny(v2, compiler.NewContext("example", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v3 = compiler.MapValueForKey(m, "examples");
        if (v3 != nil) {
            error err = default;
            (x.Examples, err) = NewExamplesOrReferences(v3, compiler.NewContext("examples", v3, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v4 = compiler.MapValueForKey(m, "encoding");
        if (v4 != nil) {
            error err = default;
            (x.Encoding, err) = NewEncodings(v4, compiler.NewContext("encoding", v4, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<MediaTypes>, error) NewMediaTypes(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new MediaTypes());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedMediaType>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedMediaType());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewMediaType(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedAny>, error) NewNamedAny(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedAny());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["name", "value"]);
        slice<ж<regexp.Regexp>> allowedPatterns = default;
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "value");
        if (v2 != nil) {
            error err = default;
            (x.Value.Value, err) = NewAny(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedCallbackOrReference>, error) NewNamedCallbackOrReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedCallbackOrReference());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["name", "value"]);
        slice<ж<regexp.Regexp>> allowedPatterns = default;
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "value");
        if (v2 != nil) {
            error err = default;
            (x.Value.Value, err) = NewCallbackOrReference(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedEncoding>, error) NewNamedEncoding(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedEncoding());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["name", "value"]);
        slice<ж<regexp.Regexp>> allowedPatterns = default;
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "value");
        if (v2 != nil) {
            error err = default;
            (x.Value.Value, err) = NewEncoding(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedExampleOrReference>, error) NewNamedExampleOrReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedExampleOrReference());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["name", "value"]);
        slice<ж<regexp.Regexp>> allowedPatterns = default;
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "value");
        if (v2 != nil) {
            error err = default;
            (x.Value.Value, err) = NewExampleOrReference(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedHeaderOrReference>, error) NewNamedHeaderOrReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedHeaderOrReference());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["name", "value"]);
        slice<ж<regexp.Regexp>> allowedPatterns = default;
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "value");
        if (v2 != nil) {
            error err = default;
            (x.Value.Value, err) = NewHeaderOrReference(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedLinkOrReference>, error) NewNamedLinkOrReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedLinkOrReference());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["name", "value"]);
        slice<ж<regexp.Regexp>> allowedPatterns = default;
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "value");
        if (v2 != nil) {
            error err = default;
            (x.Value.Value, err) = NewLinkOrReference(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedMediaType>, error) NewNamedMediaType(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedMediaType());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["name", "value"]);
        slice<ж<regexp.Regexp>> allowedPatterns = default;
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "value");
        if (v2 != nil) {
            error err = default;
            (x.Value.Value, err) = NewMediaType(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedParameterOrReference>, error) NewNamedParameterOrReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedParameterOrReference());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["name", "value"]);
        slice<ж<regexp.Regexp>> allowedPatterns = default;
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "value");
        if (v2 != nil) {
            error err = default;
            (x.Value.Value, err) = NewParameterOrReference(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedPathItem>, error) NewNamedPathItem(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedPathItem());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["name", "value"]);
        slice<ж<regexp.Regexp>> allowedPatterns = default;
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "value");
        if (v2 != nil) {
            error err = default;
            (x.Value.Value, err) = NewPathItem(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedRequestBodyOrReference>, error) NewNamedRequestBodyOrReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedRequestBodyOrReference());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["name", "value"]);
        slice<ж<regexp.Regexp>> allowedPatterns = default;
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "value");
        if (v2 != nil) {
            error err = default;
            (x.Value.Value, err) = NewRequestBodyOrReference(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedResponseOrReference>, error) NewNamedResponseOrReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedResponseOrReference());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["name", "value"]);
        slice<ж<regexp.Regexp>> allowedPatterns = default;
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "value");
        if (v2 != nil) {
            error err = default;
            (x.Value.Value, err) = NewResponseOrReference(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedSchemaOrReference>, error) NewNamedSchemaOrReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedSchemaOrReference());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["name", "value"]);
        slice<ж<regexp.Regexp>> allowedPatterns = default;
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "value");
        if (v2 != nil) {
            error err = default;
            (x.Value.Value, err) = NewSchemaOrReference(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedSecuritySchemeOrReference>, error) NewNamedSecuritySchemeOrReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedSecuritySchemeOrReference());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["name", "value"]);
        slice<ж<regexp.Regexp>> allowedPatterns = default;
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "value");
        if (v2 != nil) {
            error err = default;
            (x.Value.Value, err) = NewSecuritySchemeOrReference(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedServerVariable>, error) NewNamedServerVariable(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedServerVariable());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["name", "value"]);
        slice<ж<regexp.Regexp>> allowedPatterns = default;
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "value");
        if (v2 != nil) {
            error err = default;
            (x.Value.Value, err) = NewServerVariable(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedString>, error) NewNamedString(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedString());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["name", "value"]);
        slice<ж<regexp.Regexp>> allowedPatterns = default;
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "value");
        if (v2 != nil) {
            (x.Value.Value, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for value: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedStringArray>, error) NewNamedStringArray(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedStringArray());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["name", "value"]);
        slice<ж<regexp.Regexp>> allowedPatterns = default;
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "value");
        if (v2 != nil) {
            error err = default;
            (x.Value.Value, err) = NewStringArray(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<OauthFlow>, error) NewOauthFlow(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new OauthFlow());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["authorizationUrl", "refreshUrl", "scopes", "tokenUrl"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "authorizationUrl");
        if (v1 != nil) {
            (x.AuthorizationUrl, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for authorizationUrl: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "tokenUrl");
        if (v2 != nil) {
            (x.TokenUrl, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for tokenUrl: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "refreshUrl");
        if (v3 != nil) {
            (x.RefreshUrl, ok) = compiler.StringForScalarNode(v3);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for refreshUrl: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v4 = compiler.MapValueForKey(m, "scopes");
        if (v4 != nil) {
            error err = default;
            (x.Scopes, err) = NewStrings(v4, compiler.NewContext("scopes", v4, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<OauthFlows>, error) NewOauthFlows(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new OauthFlows());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["authorizationCode", "clientCredentials", "implicit", "password"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "implicit");
        if (v1 != nil) {
            error err = default;
            (x.Implicit, err) = NewOauthFlow(v1, compiler.NewContext("implicit", v1, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v2 = compiler.MapValueForKey(m, "password");
        if (v2 != nil) {
            error err = default;
            (x.Password, err) = NewOauthFlow(v2, compiler.NewContext("password", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v3 = compiler.MapValueForKey(m, "clientCredentials");
        if (v3 != nil) {
            error err = default;
            (x.ClientCredentials, err) = NewOauthFlow(v3, compiler.NewContext("clientCredentials", v3, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v4 = compiler.MapValueForKey(m, "authorizationCode");
        if (v4 != nil) {
            error err = default;
            (x.AuthorizationCode, err) = NewOauthFlow(v4, compiler.NewContext("authorizationCode", v4, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Object>, error) NewObject(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Object());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedAny());
                pair.Name = k;
                var result = Ꮡ(new Any());
                var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                if (handled) {
                    if (err != nil) {
                        errors = append(errors, err);
                    } else {
                        var bytes = compiler.Marshal(v);
                        result.Yaml = (@string)bytes;
                        result.Value.Value = resultFromExt;
                        pair.Value.Value = result;
                    }
                } else {
                    (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Operation>, error) NewOperation(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Operation());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["responses"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["callbacks", "deprecated", "description", "externalDocs", "operationId", "parameters", "requestBody", "responses", "security", "servers", "summary", "tags"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "tags");
        if (v1 != nil) {
            var (v, okΔ1) = compiler.SequenceNodeForNode(v1);
            if (okΔ1) {
                x.Tags = compiler.StringArrayForSequenceNode(v);
            } else {
                @string message = fmt.Sprintf("has unexpected value for tags: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "summary");
        if (v2 != nil) {
            (x.Summary, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for summary: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "description");
        if (v3 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v3);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v4 = compiler.MapValueForKey(m, "externalDocs");
        if (v4 != nil) {
            error err = default;
            (x.ExternalDocs, err) = NewExternalDocs(v4, compiler.NewContext("externalDocs", v4, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v5 = compiler.MapValueForKey(m, "operationId");
        if (v5 != nil) {
            (x.OperationId, ok) = compiler.StringForScalarNode(v5);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for operationId: %s"u8, compiler.Display(v5));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v6 = compiler.MapValueForKey(m, "parameters");
        if (v6 != nil) {
            x.Parameters = new slice<ж<ParameterOrReference>>(0);
            var (a, okΔ2) = compiler.SequenceNodeForNode(v6);
            if (okΔ2) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewParameterOrReference(item, compiler.NewContext("parameters", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Parameters = append(x.Parameters, y);
                }
            }
        }
        var v7 = compiler.MapValueForKey(m, "requestBody");
        if (v7 != nil) {
            error err = default;
            (x.RequestBody, err) = NewRequestBodyOrReference(v7, compiler.NewContext("requestBody", v7, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v8 = compiler.MapValueForKey(m, "responses");
        if (v8 != nil) {
            error err = default;
            (x.Responses, err) = NewResponses(v8, compiler.NewContext("responses", v8, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v9 = compiler.MapValueForKey(m, "callbacks");
        if (v9 != nil) {
            error err = default;
            (x.Callbacks, err) = NewCallbacksOrReferences(v9, compiler.NewContext("callbacks", v9, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v10 = compiler.MapValueForKey(m, "deprecated");
        if (v10 != nil) {
            (x.Deprecated, ok) = compiler.BoolForScalarNode(v10);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for deprecated: %s"u8, compiler.Display(v10));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v11 = compiler.MapValueForKey(m, "security");
        if (v11 != nil) {
            x.Security = new slice<ж<SecurityRequirement>>(0);
            var (a, okΔ3) = compiler.SequenceNodeForNode(v11);
            if (okΔ3) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewSecurityRequirement(item, compiler.NewContext("security", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Security = append(x.Security, y);
                }
            }
        }
        var v12 = compiler.MapValueForKey(m, "servers");
        if (v12 != nil) {
            x.Servers = new slice<ж<Server>>(0);
            var (a, okΔ4) = compiler.SequenceNodeForNode(v12);
            if (okΔ4) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewServer(item, compiler.NewContext("servers", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Servers = append(x.Servers, y);
                }
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ5) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ5) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Parameter>, error) NewParameter(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Parameter());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["in", "name"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["allowEmptyValue", "allowReserved", "content", "deprecated", "description", "example", "examples", "explode", "in", "name", "required", "schema", "style"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "in");
        if (v2 != nil) {
            (x.In, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for in: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "description");
        if (v3 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v3);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v4 = compiler.MapValueForKey(m, "required");
        if (v4 != nil) {
            (x.Required, ok) = compiler.BoolForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for required: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v5 = compiler.MapValueForKey(m, "deprecated");
        if (v5 != nil) {
            (x.Deprecated, ok) = compiler.BoolForScalarNode(v5);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for deprecated: %s"u8, compiler.Display(v5));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v6 = compiler.MapValueForKey(m, "allowEmptyValue");
        if (v6 != nil) {
            (x.AllowEmptyValue, ok) = compiler.BoolForScalarNode(v6);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for allowEmptyValue: %s"u8, compiler.Display(v6));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v7 = compiler.MapValueForKey(m, "style");
        if (v7 != nil) {
            (x.Style, ok) = compiler.StringForScalarNode(v7);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for style: %s"u8, compiler.Display(v7));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v8 = compiler.MapValueForKey(m, "explode");
        if (v8 != nil) {
            (x.Explode, ok) = compiler.BoolForScalarNode(v8);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for explode: %s"u8, compiler.Display(v8));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v9 = compiler.MapValueForKey(m, "allowReserved");
        if (v9 != nil) {
            (x.AllowReserved, ok) = compiler.BoolForScalarNode(v9);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for allowReserved: %s"u8, compiler.Display(v9));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v10 = compiler.MapValueForKey(m, "schema");
        if (v10 != nil) {
            error err = default;
            (x.Schema, err) = NewSchemaOrReference(v10, compiler.NewContext("schema", v10, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v11 = compiler.MapValueForKey(m, "example");
        if (v11 != nil) {
            error err = default;
            (x.Example, err) = NewAny(v11, compiler.NewContext("example", v11, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v12 = compiler.MapValueForKey(m, "examples");
        if (v12 != nil) {
            error err = default;
            (x.Examples, err) = NewExamplesOrReferences(v12, compiler.NewContext("examples", v12, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v13 = compiler.MapValueForKey(m, "content");
        if (v13 != nil) {
            error err = default;
            (x.Content, err) = NewMediaTypes(v13, compiler.NewContext("content", v13, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<ParameterOrReference>, error) NewParameterOrReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new ParameterOrReference());
    var matched = false;
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewParameter(m, compiler.NewContext("parameter", m, context));
            if (matchingError == nil) {
                x.Oneof = new ParameterOrReference_ParameterжisParameterOrReference_Oneof(Ꮡ(new ParameterOrReference_Parameter(Parameter: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewReference(m, compiler.NewContext("reference", m, context));
            if (matchingError == nil) {
                x.Oneof = new ParameterOrReference_ReferenceжisParameterOrReference_Oneof(Ꮡ(new ParameterOrReference_Reference(Reference: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    if (matched) {
        errors = new slice<error>(0);
    } else {
        @string message = "contains an invalid ParameterOrReference";
        var err = compiler.NewError(context, message);
        errors = [new compiler.Errorжerror(err)];
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<ParametersOrReferences>, error) NewParametersOrReferences(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new ParametersOrReferences());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedParameterOrReference>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedParameterOrReference());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewParameterOrReference(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<PathItem>, error) NewPathItem(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new PathItem());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["$ref", "delete", "description", "get", "head", "options", "parameters", "patch", "post", "put", "servers", "summary", "trace"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "$ref");
        if (v1 != nil) {
            (x.XRef, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for $ref: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "summary");
        if (v2 != nil) {
            (x.Summary, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for summary: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "description");
        if (v3 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v3);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v4 = compiler.MapValueForKey(m, "get");
        if (v4 != nil) {
            error err = default;
            (x.Get, err) = NewOperation(v4, compiler.NewContext("get", v4, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v5 = compiler.MapValueForKey(m, "put");
        if (v5 != nil) {
            error err = default;
            (x.Put, err) = NewOperation(v5, compiler.NewContext("put", v5, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v6 = compiler.MapValueForKey(m, "post");
        if (v6 != nil) {
            error err = default;
            (x.Post, err) = NewOperation(v6, compiler.NewContext("post", v6, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v7 = compiler.MapValueForKey(m, "delete");
        if (v7 != nil) {
            error err = default;
            (x.Delete, err) = NewOperation(v7, compiler.NewContext("delete", v7, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v8 = compiler.MapValueForKey(m, "options");
        if (v8 != nil) {
            error err = default;
            (x.Options, err) = NewOperation(v8, compiler.NewContext("options", v8, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v9 = compiler.MapValueForKey(m, "head");
        if (v9 != nil) {
            error err = default;
            (x.Head, err) = NewOperation(v9, compiler.NewContext("head", v9, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v10 = compiler.MapValueForKey(m, "patch");
        if (v10 != nil) {
            error err = default;
            (x.Patch, err) = NewOperation(v10, compiler.NewContext("patch", v10, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v11 = compiler.MapValueForKey(m, "trace");
        if (v11 != nil) {
            error err = default;
            (x.Trace, err) = NewOperation(v11, compiler.NewContext("trace", v11, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v12 = compiler.MapValueForKey(m, "servers");
        if (v12 != nil) {
            x.Servers = new slice<ж<Server>>(0);
            var (a, okΔ1) = compiler.SequenceNodeForNode(v12);
            if (okΔ1) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewServer(item, compiler.NewContext("servers", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Servers = append(x.Servers, y);
                }
            }
        }
        var v13 = compiler.MapValueForKey(m, "parameters");
        if (v13 != nil) {
            x.Parameters = new slice<ж<ParameterOrReference>>(0);
            var (a, okΔ2) = compiler.SequenceNodeForNode(v13);
            if (okΔ2) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewParameterOrReference(item, compiler.NewContext("parameters", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Parameters = append(x.Parameters, y);
                }
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ3) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ3) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Paths>, error) NewPaths(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Paths());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>([]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern2, pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        x.Path = new slice<ж<NamedPathItem>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "/")) {
                    var pair = Ꮡ(new NamedPathItem());
                    pair.Name = k;
                    error err = default;
                    (pair.Value.Value, err) = NewPathItem(v, compiler.NewContext(k, v, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Path = append(x.Path, pair);
                }
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ2) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ2) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Properties>, error) NewProperties(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Properties());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedSchemaOrReference>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedSchemaOrReference());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewSchemaOrReference(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Reference>, error) NewReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Reference());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["$ref"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "$ref");
        if (v1 != nil) {
            (x.XRef, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for $ref: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "summary");
        if (v2 != nil) {
            (x.Summary, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for summary: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "description");
        if (v3 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v3);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<RequestBodiesOrReferences>, error) NewRequestBodiesOrReferences(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new RequestBodiesOrReferences());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedRequestBodyOrReference>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedRequestBodyOrReference());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewRequestBodyOrReference(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<RequestBody>, error) NewRequestBody(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new RequestBody());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["content"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["content", "description", "required"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "description");
        if (v1 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "content");
        if (v2 != nil) {
            error err = default;
            (x.Content, err) = NewMediaTypes(v2, compiler.NewContext("content", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v3 = compiler.MapValueForKey(m, "required");
        if (v3 != nil) {
            (x.Required, ok) = compiler.BoolForScalarNode(v3);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for required: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<RequestBodyOrReference>, error) NewRequestBodyOrReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new RequestBodyOrReference());
    var matched = false;
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewRequestBody(m, compiler.NewContext("requestBody", m, context));
            if (matchingError == nil) {
                x.Oneof = new RequestBodyOrReference_RequestBodyжisRequestBodyOrReference_Oneof(Ꮡ(new RequestBodyOrReference_RequestBody(RequestBody: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewReference(m, compiler.NewContext("reference", m, context));
            if (matchingError == nil) {
                x.Oneof = new RequestBodyOrReference_ReferenceжisRequestBodyOrReference_Oneof(Ꮡ(new RequestBodyOrReference_Reference(Reference: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    if (matched) {
        errors = new slice<error>(0);
    } else {
        @string message = "contains an invalid RequestBodyOrReference";
        var err = compiler.NewError(context, message);
        errors = [new compiler.Errorжerror(err)];
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Response>, error) NewResponse(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Response());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["description"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["content", "description", "headers", "links"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "description");
        if (v1 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "headers");
        if (v2 != nil) {
            error err = default;
            (x.Headers, err) = NewHeadersOrReferences(v2, compiler.NewContext("headers", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v3 = compiler.MapValueForKey(m, "content");
        if (v3 != nil) {
            error err = default;
            (x.Content, err) = NewMediaTypes(v3, compiler.NewContext("content", v3, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v4 = compiler.MapValueForKey(m, "links");
        if (v4 != nil) {
            error err = default;
            (x.Links, err) = NewLinksOrReferences(v4, compiler.NewContext("links", v4, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<ResponseOrReference>, error) NewResponseOrReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new ResponseOrReference());
    var matched = false;
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewResponse(m, compiler.NewContext("response", m, context));
            if (matchingError == nil) {
                x.Oneof = new ResponseOrReference_ResponseжisResponseOrReference_Oneof(Ꮡ(new ResponseOrReference_Response(Response: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewReference(m, compiler.NewContext("reference", m, context));
            if (matchingError == nil) {
                x.Oneof = new ResponseOrReference_ReferenceжisResponseOrReference_Oneof(Ꮡ(new ResponseOrReference_Reference(Reference: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    if (matched) {
        errors = new slice<error>(0);
    } else {
        @string message = "contains an invalid ResponseOrReference";
        var err = compiler.NewError(context, message);
        errors = [new compiler.Errorжerror(err)];
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Responses>, error) NewResponses(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Responses());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["default"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern3, pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "default");
        if (v1 != nil) {
            error err = default;
            (x.Default, err) = NewResponseOrReference(v1, compiler.NewContext("default", v1, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.ResponseOrReference = new slice<ж<NamedResponseOrReference>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (pattern3.MatchString(k)) {
                    var pair = Ꮡ(new NamedResponseOrReference());
                    pair.Name = k;
                    error err = default;
                    (pair.Value.Value, err) = NewResponseOrReference(v, compiler.NewContext(k, v, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.ResponseOrReference = append(x.ResponseOrReference, pair);
                }
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ2) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ2) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<ResponsesOrReferences>, error) NewResponsesOrReferences(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new ResponsesOrReferences());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedResponseOrReference>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedResponseOrReference());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewResponseOrReference(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Schema>, error) NewSchema(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Schema());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["additionalProperties", "allOf", "anyOf", "default", "deprecated", "description", "discriminator", "enum", "example", "exclusiveMaximum", "exclusiveMinimum", "externalDocs", "format", "items", "maxItems", "maxLength", "maxProperties", "maximum", "minItems", "minLength", "minProperties", "minimum", "multipleOf", "not", "nullable", "oneOf", "pattern", "properties", "readOnly", "required", "title", "type", "uniqueItems", "writeOnly", "xml"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "nullable");
        if (v1 != nil) {
            (x.Nullable, ok) = compiler.BoolForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for nullable: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "discriminator");
        if (v2 != nil) {
            error err = default;
            (x.Discriminator, err) = NewDiscriminator(v2, compiler.NewContext("discriminator", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v3 = compiler.MapValueForKey(m, "readOnly");
        if (v3 != nil) {
            (x.ReadOnly, ok) = compiler.BoolForScalarNode(v3);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for readOnly: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v4 = compiler.MapValueForKey(m, "writeOnly");
        if (v4 != nil) {
            (x.WriteOnly, ok) = compiler.BoolForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for writeOnly: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v5 = compiler.MapValueForKey(m, "xml");
        if (v5 != nil) {
            error err = default;
            (x.Xml, err) = NewXml(v5, compiler.NewContext("xml", v5, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v6 = compiler.MapValueForKey(m, "externalDocs");
        if (v6 != nil) {
            error err = default;
            (x.ExternalDocs, err) = NewExternalDocs(v6, compiler.NewContext("externalDocs", v6, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v7 = compiler.MapValueForKey(m, "example");
        if (v7 != nil) {
            error err = default;
            (x.Example, err) = NewAny(v7, compiler.NewContext("example", v7, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v8 = compiler.MapValueForKey(m, "deprecated");
        if (v8 != nil) {
            (x.Deprecated, ok) = compiler.BoolForScalarNode(v8);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for deprecated: %s"u8, compiler.Display(v8));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v9 = compiler.MapValueForKey(m, "title");
        if (v9 != nil) {
            (x.Title, ok) = compiler.StringForScalarNode(v9);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for title: %s"u8, compiler.Display(v9));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v10 = compiler.MapValueForKey(m, "multipleOf");
        if (v10 != nil) {
            var (v, okΔ1) = compiler.FloatForScalarNode(v10);
            if (okΔ1) {
                x.MultipleOf = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for multipleOf: %s"u8, compiler.Display(v10));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v11 = compiler.MapValueForKey(m, "maximum");
        if (v11 != nil) {
            var (v, okΔ2) = compiler.FloatForScalarNode(v11);
            if (okΔ2) {
                x.Maximum = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maximum: %s"u8, compiler.Display(v11));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v12 = compiler.MapValueForKey(m, "exclusiveMaximum");
        if (v12 != nil) {
            (x.ExclusiveMaximum, ok) = compiler.BoolForScalarNode(v12);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for exclusiveMaximum: %s"u8, compiler.Display(v12));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v13 = compiler.MapValueForKey(m, "minimum");
        if (v13 != nil) {
            var (v, okΔ3) = compiler.FloatForScalarNode(v13);
            if (okΔ3) {
                x.Minimum = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minimum: %s"u8, compiler.Display(v13));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v14 = compiler.MapValueForKey(m, "exclusiveMinimum");
        if (v14 != nil) {
            (x.ExclusiveMinimum, ok) = compiler.BoolForScalarNode(v14);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for exclusiveMinimum: %s"u8, compiler.Display(v14));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v15 = compiler.MapValueForKey(m, "maxLength");
        if (v15 != nil) {
            var (t, okΔ4) = compiler.IntForScalarNode(v15);
            if (okΔ4) {
                x.MaxLength = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maxLength: %s"u8, compiler.Display(v15));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v16 = compiler.MapValueForKey(m, "minLength");
        if (v16 != nil) {
            var (t, okΔ5) = compiler.IntForScalarNode(v16);
            if (okΔ5) {
                x.MinLength = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minLength: %s"u8, compiler.Display(v16));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v17 = compiler.MapValueForKey(m, "pattern");
        if (v17 != nil) {
            (x.Pattern, ok) = compiler.StringForScalarNode(v17);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for pattern: %s"u8, compiler.Display(v17));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v18 = compiler.MapValueForKey(m, "maxItems");
        if (v18 != nil) {
            var (t, okΔ6) = compiler.IntForScalarNode(v18);
            if (okΔ6) {
                x.MaxItems = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maxItems: %s"u8, compiler.Display(v18));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v19 = compiler.MapValueForKey(m, "minItems");
        if (v19 != nil) {
            var (t, okΔ7) = compiler.IntForScalarNode(v19);
            if (okΔ7) {
                x.MinItems = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minItems: %s"u8, compiler.Display(v19));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v20 = compiler.MapValueForKey(m, "uniqueItems");
        if (v20 != nil) {
            (x.UniqueItems, ok) = compiler.BoolForScalarNode(v20);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for uniqueItems: %s"u8, compiler.Display(v20));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v21 = compiler.MapValueForKey(m, "maxProperties");
        if (v21 != nil) {
            var (t, okΔ8) = compiler.IntForScalarNode(v21);
            if (okΔ8) {
                x.MaxProperties = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maxProperties: %s"u8, compiler.Display(v21));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v22 = compiler.MapValueForKey(m, "minProperties");
        if (v22 != nil) {
            var (t, okΔ9) = compiler.IntForScalarNode(v22);
            if (okΔ9) {
                x.MinProperties = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minProperties: %s"u8, compiler.Display(v22));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v23 = compiler.MapValueForKey(m, "required");
        if (v23 != nil) {
            var (v, okΔ10) = compiler.SequenceNodeForNode(v23);
            if (okΔ10) {
                x.Required = compiler.StringArrayForSequenceNode(v);
            } else {
                @string message = fmt.Sprintf("has unexpected value for required: %s"u8, compiler.Display(v23));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v24 = compiler.MapValueForKey(m, "enum");
        if (v24 != nil) {
            x.Enum = new slice<ж<Any>>(0);
            var (a, okΔ11) = compiler.SequenceNodeForNode(v24);
            if (okΔ11) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewAny(item, compiler.NewContext("enum", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Enum = append(x.Enum, y);
                }
            }
        }
        var v25 = compiler.MapValueForKey(m, "type");
        if (v25 != nil) {
            (x.Type, ok) = compiler.StringForScalarNode(v25);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v25));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v26 = compiler.MapValueForKey(m, "allOf");
        if (v26 != nil) {
            x.AllOf = new slice<ж<SchemaOrReference>>(0);
            var (a, okΔ12) = compiler.SequenceNodeForNode(v26);
            if (okΔ12) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewSchemaOrReference(item, compiler.NewContext("allOf", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.AllOf = append(x.AllOf, y);
                }
            }
        }
        var v27 = compiler.MapValueForKey(m, "oneOf");
        if (v27 != nil) {
            x.OneOf = new slice<ж<SchemaOrReference>>(0);
            var (a, okΔ13) = compiler.SequenceNodeForNode(v27);
            if (okΔ13) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewSchemaOrReference(item, compiler.NewContext("oneOf", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.OneOf = append(x.OneOf, y);
                }
            }
        }
        var v28 = compiler.MapValueForKey(m, "anyOf");
        if (v28 != nil) {
            x.AnyOf = new slice<ж<SchemaOrReference>>(0);
            var (a, okΔ14) = compiler.SequenceNodeForNode(v28);
            if (okΔ14) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewSchemaOrReference(item, compiler.NewContext("anyOf", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.AnyOf = append(x.AnyOf, y);
                }
            }
        }
        var v29 = compiler.MapValueForKey(m, "not");
        if (v29 != nil) {
            error err = default;
            (x.Not, err) = NewSchema(v29, compiler.NewContext("not", v29, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v30 = compiler.MapValueForKey(m, "items");
        if (v30 != nil) {
            error err = default;
            (x.Items, err) = NewItemsItem(v30, compiler.NewContext("items", v30, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v31 = compiler.MapValueForKey(m, "properties");
        if (v31 != nil) {
            error err = default;
            (x.Properties, err) = NewProperties(v31, compiler.NewContext("properties", v31, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v32 = compiler.MapValueForKey(m, "additionalProperties");
        if (v32 != nil) {
            error err = default;
            (x.AdditionalProperties, err) = NewAdditionalPropertiesItem(v32, compiler.NewContext("additionalProperties", v32, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v33 = compiler.MapValueForKey(m, "default");
        if (v33 != nil) {
            error err = default;
            (x.Default, err) = NewDefaultType(v33, compiler.NewContext("default", v33, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v34 = compiler.MapValueForKey(m, "description");
        if (v34 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v34);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v34));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v35 = compiler.MapValueForKey(m, "format");
        if (v35 != nil) {
            (x.Format, ok) = compiler.StringForScalarNode(v35);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for format: %s"u8, compiler.Display(v35));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ15) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ15) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<SchemaOrReference>, error) NewSchemaOrReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new SchemaOrReference());
    var matched = false;
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewSchema(m, compiler.NewContext("schema", m, context));
            if (matchingError == nil) {
                x.Oneof = new SchemaOrReference_SchemaжisSchemaOrReference_Oneof(Ꮡ(new SchemaOrReference_Schema(Schema: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewReference(m, compiler.NewContext("reference", m, context));
            if (matchingError == nil) {
                x.Oneof = new SchemaOrReference_ReferenceжisSchemaOrReference_Oneof(Ꮡ(new SchemaOrReference_Reference(Reference: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    if (matched) {
        errors = new slice<error>(0);
    } else {
        @string message = "contains an invalid SchemaOrReference";
        var err = compiler.NewError(context, message);
        errors = [new compiler.Errorжerror(err)];
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<SchemasOrReferences>, error) NewSchemasOrReferences(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new SchemasOrReferences());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedSchemaOrReference>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedSchemaOrReference());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewSchemaOrReference(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<SecurityRequirement>, error) NewSecurityRequirement(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new SecurityRequirement());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedStringArray>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedStringArray());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewStringArray(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<SecurityScheme>, error) NewSecurityScheme(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new SecurityScheme());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["type"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["bearerFormat", "description", "flows", "in", "name", "openIdConnectUrl", "scheme", "type"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "type");
        if (v1 != nil) {
            (x.Type, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "description");
        if (v2 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "name");
        if (v3 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v3);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v4 = compiler.MapValueForKey(m, "in");
        if (v4 != nil) {
            (x.In, ok) = compiler.StringForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for in: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v5 = compiler.MapValueForKey(m, "scheme");
        if (v5 != nil) {
            (x.Scheme, ok) = compiler.StringForScalarNode(v5);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for scheme: %s"u8, compiler.Display(v5));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v6 = compiler.MapValueForKey(m, "bearerFormat");
        if (v6 != nil) {
            (x.BearerFormat, ok) = compiler.StringForScalarNode(v6);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for bearerFormat: %s"u8, compiler.Display(v6));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v7 = compiler.MapValueForKey(m, "flows");
        if (v7 != nil) {
            error err = default;
            (x.Flows, err) = NewOauthFlows(v7, compiler.NewContext("flows", v7, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v8 = compiler.MapValueForKey(m, "openIdConnectUrl");
        if (v8 != nil) {
            (x.OpenIdConnectUrl, ok) = compiler.StringForScalarNode(v8);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for openIdConnectUrl: %s"u8, compiler.Display(v8));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<SecuritySchemeOrReference>, error) NewSecuritySchemeOrReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new SecuritySchemeOrReference());
    var matched = false;
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewSecurityScheme(m, compiler.NewContext("securityScheme", m, context));
            if (matchingError == nil) {
                x.Oneof = new SecuritySchemeOrReference_SecuritySchemeжisSecuritySchemeOrReference_Oneof(Ꮡ(new SecuritySchemeOrReference_SecurityScheme(SecurityScheme: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewReference(m, compiler.NewContext("reference", m, context));
            if (matchingError == nil) {
                x.Oneof = new SecuritySchemeOrReference_ReferenceжisSecuritySchemeOrReference_Oneof(Ꮡ(new SecuritySchemeOrReference_Reference(Reference: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    if (matched) {
        errors = new slice<error>(0);
    } else {
        @string message = "contains an invalid SecuritySchemeOrReference";
        var err = compiler.NewError(context, message);
        errors = [new compiler.Errorжerror(err)];
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<SecuritySchemesOrReferences>, error) NewSecuritySchemesOrReferences(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new SecuritySchemesOrReferences());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedSecuritySchemeOrReference>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedSecuritySchemeOrReference());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewSecuritySchemeOrReference(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Server>, error) NewServer(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Server());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["url"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["description", "url", "variables"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "url");
        if (v1 != nil) {
            (x.Url, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for url: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "description");
        if (v2 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "variables");
        if (v3 != nil) {
            error err = default;
            (x.Variables, err) = NewServerVariables(v3, compiler.NewContext("variables", v3, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<ServerVariable>, error) NewServerVariable(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new ServerVariable());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["default"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["default", "description", "enum"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "enum");
        if (v1 != nil) {
            var (v, okΔ1) = compiler.SequenceNodeForNode(v1);
            if (okΔ1) {
                x.Enum = compiler.StringArrayForSequenceNode(v);
            } else {
                @string message = fmt.Sprintf("has unexpected value for enum: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "default");
        if (v2 != nil) {
            (x.Default, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for default: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "description");
        if (v3 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v3);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ2) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ2) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<ServerVariables>, error) NewServerVariables(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new ServerVariables());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedServerVariable>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedServerVariable());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewServerVariable(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<SpecificationExtension>, error) NewSpecificationExtension(ж<yaml.Node> Ꮡin, ж<compiler.Context> context) {
    ref var @in = ref Ꮡin.DerefOrNull();

    var errors = new slice<error>(0);
    var x = Ꮡ(new SpecificationExtension());
    var matched = false;
    var exprᴛ1 = @in.Tag;
    switch (ᐧ) {
    case {} when exprᴛ1 == "!!bool"u8: {
        ref var v = ref heap(new bool(), out var Ꮡv);
        (v, matched) = compiler.BoolForScalarNode(Ꮡin);
        x.Oneof = new SpecificationExtension_BooleanжisSpecificationExtension_Oneof(Ꮡ(new SpecificationExtension_Boolean(Boolean: v)));
        break;
    }
    case {} when exprᴛ1 == "!!str"u8: {
        ref var v = ref heap(new @string(), out var Ꮡv);
        (v, matched) = compiler.StringForScalarNode(Ꮡin);
        x.Oneof = new SpecificationExtension_String_жisSpecificationExtension_Oneof(Ꮡ(new SpecificationExtension_String_(String_: v)));
        break;
    }
    case {} when exprᴛ1 == "!!float"u8: {
        ref var v = ref heap(new float64(), out var Ꮡv);
        (v, matched) = compiler.FloatForScalarNode(Ꮡin);
        x.Oneof = new SpecificationExtension_NumberжisSpecificationExtension_Oneof(Ꮡ(new SpecificationExtension_Number(Number: v)));
        break;
    }
    case {} when exprᴛ1 == "!!int"u8: {
        int64 v = default;
        (v, matched) = compiler.IntForScalarNode(Ꮡin);
        x.Oneof = new SpecificationExtension_NumberжisSpecificationExtension_Oneof(Ꮡ(new SpecificationExtension_Number(Number: (float64)v)));
        break;
    }}

    if (matched) {
        errors = new slice<error>(0);
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<StringArray>, error) NewStringArray(ж<yaml.Node> Ꮡin, ж<compiler.Context> context) {
    ref var @in = ref Ꮡin.DerefOrNull();

    var errors = new slice<error>(0);
    var x = Ꮡ(new StringArray());
    x.Value.Value = new slice<@string>(0);
    foreach (var (_, node) in range(@in.Content)) {
        var (s, _) = compiler.StringForScalarNode(node);
        x.Value.Value = append((~x).Value, s);
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Strings>, error) NewStrings(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Strings());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedString>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedString());
                pair.Name = k;
                (pair.Value.Value, _) = compiler.StringForScalarNode(v);
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Tag>, error) NewTag(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Tag());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["name"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["description", "externalDocs", "name"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "description");
        if (v2 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "externalDocs");
        if (v3 != nil) {
            error err = default;
            (x.ExternalDocs, err) = NewExternalDocs(v3, compiler.NewContext("externalDocs", v3, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Xml>, error) NewXml(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Xml());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["attribute", "name", "namespace", "prefix", "wrapped"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "name");
        if (v1 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "namespace");
        if (v2 != nil) {
            (x.Namespace, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for namespace: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "prefix");
        if (v3 != nil) {
            (x.Prefix, ok) = compiler.StringForScalarNode(v3);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for prefix: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v4 = compiler.MapValueForKey(m, "attribute");
        if (v4 != nil) {
            (x.Attribute, ok) = compiler.BoolForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for attribute: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v5 = compiler.MapValueForKey(m, "wrapped");
        if (v5 != nil) {
            (x.Wrapped, ok) = compiler.BoolForScalarNode(v5);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for wrapped: %s"u8, compiler.Display(v5));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.SpecificationExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (strings.HasPrefix(k, "x-")) {
                    var pair = Ꮡ(new NamedAny());
                    pair.Name = k;
                    var result = Ꮡ(new Any());
                    var (handled, resultFromExt, err) = compiler.CallExtension(context, v, k);
                    if (handled) {
                        if (err != nil) {
                            errors = append(errors, err);
                        } else {
                            var bytes = compiler.Marshal(v);
                            result.Yaml = (@string)bytes;
                            result.Value.Value = resultFromExt;
                            pair.Value.Value = result;
                        }
                    } else {
                        (pair.Value.Value, err) = NewAny(v, compiler.NewContext(k, v, context));
                        if (err != nil) {
                            errors = append(errors, err);
                        }
                    }
                    x.SpecificationExtension = append(x.SpecificationExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref AdditionalPropertiesItem m, @string root) {
    var errors = new slice<error>(0);
    {
        var (p, ok) = m.Oneof._<ж<AdditionalPropertiesItem_SchemaOrReference>>(ᐧ);
        if (ok) {
            var (_, err) = p.SchemaOrReference.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Any m, @string root) {
    var errors = new slice<error>(0);
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref AnyOrExpression m, @string root) {
    var errors = new slice<error>(0);
    {
        var (p, ok) = m.Oneof._<ж<AnyOrExpression_Any>>(ᐧ);
        if (ok) {
            var (_, err) = p.Any.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<AnyOrExpression_Expression>>(ᐧ);
        if (ok) {
            var (_, err) = p.Expression.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Callback m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.Path)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref CallbackOrReference m, @string root) {
    var errors = new slice<error>(0);
    {
        var (p, ok) = m.Oneof._<ж<CallbackOrReference_Callback>>(ᐧ);
        if (ok) {
            var (_, err) = p.Callback.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<CallbackOrReference_Reference>>(ᐧ);
        if (ok) {
            var (_, err) = p.Reference.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref CallbacksOrReferences m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.AdditionalProperties)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Components m, @string root) {
    var errors = new slice<error>(0);
    if (m.Schemas != nil) {
        var (_, err) = m.Schemas.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Responses != nil) {
        var (_, err) = m.Responses.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Parameters != nil) {
        var (_, err) = m.Parameters.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Examples != nil) {
        var (_, err) = m.Examples.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.RequestBodies != nil) {
        var (_, err) = m.RequestBodies.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Headers != nil) {
        var (_, err) = m.Headers.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.SecuritySchemes != nil) {
        var (_, err) = m.SecuritySchemes.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Links != nil) {
        var (_, err) = m.Links.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Callbacks != nil) {
        var (_, err) = m.Callbacks.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Contact m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref DefaultType m, @string root) {
    var errors = new slice<error>(0);
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Discriminator m, @string root) {
    var errors = new slice<error>(0);
    if (m.Mapping != nil) {
        var (_, err) = m.Mapping.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Document m, @string root) {
    var errors = new slice<error>(0);
    if (m.Info != nil) {
        var (_, err) = m.Info.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.Servers)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    if (m.Paths != nil) {
        var (_, err) = m.Paths.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Components != nil) {
        var (_, err) = m.Components.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.Security)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.Tags)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    if (m.ExternalDocs != nil) {
        var (_, err) = m.ExternalDocs.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Encoding m, @string root) {
    var errors = new slice<error>(0);
    if (m.Headers != nil) {
        var (_, err) = m.Headers.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Encodings m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.AdditionalProperties)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Example m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref ExampleOrReference m, @string root) {
    var errors = new slice<error>(0);
    {
        var (p, ok) = m.Oneof._<ж<ExampleOrReference_Example>>(ᐧ);
        if (ok) {
            var (_, err) = p.Example.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<ExampleOrReference_Reference>>(ᐧ);
        if (ok) {
            var (_, err) = p.Reference.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref ExamplesOrReferences m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.AdditionalProperties)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Expression m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.AdditionalProperties)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref ExternalDocs m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Header m, @string root) {
    var errors = new slice<error>(0);
    if (m.Schema != nil) {
        var (_, err) = m.Schema.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Example != nil) {
        var (_, err) = m.Example.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Examples != nil) {
        var (_, err) = m.Examples.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Content != nil) {
        var (_, err) = m.Content.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref HeaderOrReference m, @string root) {
    var errors = new slice<error>(0);
    {
        var (p, ok) = m.Oneof._<ж<HeaderOrReference_Header>>(ᐧ);
        if (ok) {
            var (_, err) = p.Header.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<HeaderOrReference_Reference>>(ᐧ);
        if (ok) {
            var (_, err) = p.Reference.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref HeadersOrReferences m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.AdditionalProperties)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Info m, @string root) {
    var errors = new slice<error>(0);
    if (m.Contact != nil) {
        var (_, err) = m.Contact.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.License != nil) {
        var (_, err) = m.License.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref ItemsItem m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.SchemaOrReference)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref License m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Link m, @string root) {
    var errors = new slice<error>(0);
    if (m.Parameters != nil) {
        var (_, err) = m.Parameters.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.RequestBody != nil) {
        var (_, err) = m.RequestBody.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Server != nil) {
        var (_, err) = m.Server.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref LinkOrReference m, @string root) {
    var errors = new slice<error>(0);
    {
        var (p, ok) = m.Oneof._<ж<LinkOrReference_Link>>(ᐧ);
        if (ok) {
            var (_, err) = p.Link.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<LinkOrReference_Reference>>(ᐧ);
        if (ok) {
            var (_, err) = p.Reference.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref LinksOrReferences m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.AdditionalProperties)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref MediaType m, @string root) {
    var errors = new slice<error>(0);
    if (m.Schema != nil) {
        var (_, err) = m.Schema.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Example != nil) {
        var (_, err) = m.Example.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Examples != nil) {
        var (_, err) = m.Examples.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Encoding != nil) {
        var (_, err) = m.Encoding.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref MediaTypes m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.AdditionalProperties)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedAny m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedCallbackOrReference m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedEncoding m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedExampleOrReference m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedHeaderOrReference m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedLinkOrReference m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedMediaType m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedParameterOrReference m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedPathItem m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedRequestBodyOrReference m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedResponseOrReference m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedSchemaOrReference m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedSecuritySchemeOrReference m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedServerVariable m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedString m, @string root) {
    var errors = new slice<error>(0);
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedStringArray m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref OauthFlow m, @string root) {
    var errors = new slice<error>(0);
    if (m.Scopes != nil) {
        var (_, err) = m.Scopes.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref OauthFlows m, @string root) {
    var errors = new slice<error>(0);
    if (m.Implicit != nil) {
        var (_, err) = m.Implicit.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Password != nil) {
        var (_, err) = m.Password.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.ClientCredentials != nil) {
        var (_, err) = m.ClientCredentials.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.AuthorizationCode != nil) {
        var (_, err) = m.AuthorizationCode.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Object m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.AdditionalProperties)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Operation m, @string root) {
    var errors = new slice<error>(0);
    if (m.ExternalDocs != nil) {
        var (_, err) = m.ExternalDocs.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.Parameters)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    if (m.RequestBody != nil) {
        var (_, err) = m.RequestBody.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Responses != nil) {
        var (_, err) = m.Responses.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Callbacks != nil) {
        var (_, err) = m.Callbacks.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.Security)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.Servers)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Parameter m, @string root) {
    var errors = new slice<error>(0);
    if (m.Schema != nil) {
        var (_, err) = m.Schema.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Example != nil) {
        var (_, err) = m.Example.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Examples != nil) {
        var (_, err) = m.Examples.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Content != nil) {
        var (_, err) = m.Content.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref ParameterOrReference m, @string root) {
    var errors = new slice<error>(0);
    {
        var (p, ok) = m.Oneof._<ж<ParameterOrReference_Parameter>>(ᐧ);
        if (ok) {
            var (_, err) = p.Parameter.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<ParameterOrReference_Reference>>(ᐧ);
        if (ok) {
            var (_, err) = p.Reference.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref ParametersOrReferences m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.AdditionalProperties)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref PathItem m, @string root) {
    var errors = new slice<error>(0);
    if (m.XRef != ""u8) {
        var (info, err) = compiler.ReadInfoForRef(root, m.XRef);
        if (err != nil) {
            return (default, err);
        }
        if (info != nil) {
            var (replacement, errΔ1) = NewPathItem(info, nil);
            if (errΔ1 == nil) {
                m = replacement.Value;
                return m.ResolveReferences(root);
            }
        }
        return (info, default);
    }
    if (m.Get != nil) {
        var (_, err) = m.Get.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Put != nil) {
        var (_, err) = m.Put.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Post != nil) {
        var (_, err) = m.Post.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Delete != nil) {
        var (_, err) = m.Delete.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Options != nil) {
        var (_, err) = m.Options.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Head != nil) {
        var (_, err) = m.Head.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Patch != nil) {
        var (_, err) = m.Patch.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Trace != nil) {
        var (_, err) = m.Trace.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.Servers)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.Parameters)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Paths m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.Path)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Properties m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.AdditionalProperties)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Reference m, @string root) {
    var errors = new slice<error>(0);
    if (m.XRef != ""u8) {
        var (info, err) = compiler.ReadInfoForRef(root, m.XRef);
        if (err != nil) {
            return (default, err);
        }
        if (info != nil) {
            var (replacement, errΔ1) = NewReference(info, nil);
            if (errΔ1 == nil) {
                m = replacement.Value;
                return m.ResolveReferences(root);
            }
        }
        return (info, default);
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref RequestBodiesOrReferences m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.AdditionalProperties)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref RequestBody m, @string root) {
    var errors = new slice<error>(0);
    if (m.Content != nil) {
        var (_, err) = m.Content.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref RequestBodyOrReference m, @string root) {
    var errors = new slice<error>(0);
    {
        var (p, ok) = m.Oneof._<ж<RequestBodyOrReference_RequestBody>>(ᐧ);
        if (ok) {
            var (_, err) = p.RequestBody.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<RequestBodyOrReference_Reference>>(ᐧ);
        if (ok) {
            var (_, err) = p.Reference.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Response m, @string root) {
    var errors = new slice<error>(0);
    if (m.Headers != nil) {
        var (_, err) = m.Headers.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Content != nil) {
        var (_, err) = m.Content.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Links != nil) {
        var (_, err) = m.Links.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref ResponseOrReference m, @string root) {
    var errors = new slice<error>(0);
    {
        var (p, ok) = m.Oneof._<ж<ResponseOrReference_Response>>(ᐧ);
        if (ok) {
            var (_, err) = p.Response.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<ResponseOrReference_Reference>>(ᐧ);
        if (ok) {
            var (_, err) = p.Reference.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Responses m, @string root) {
    var errors = new slice<error>(0);
    if (m.Default != nil) {
        var (_, err) = m.Default.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.ResponseOrReference)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref ResponsesOrReferences m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.AdditionalProperties)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Schema m, @string root) {
    var errors = new slice<error>(0);
    if (m.Discriminator != nil) {
        var (_, err) = m.Discriminator.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Xml != nil) {
        var (_, err) = m.Xml.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.ExternalDocs != nil) {
        var (_, err) = m.ExternalDocs.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Example != nil) {
        var (_, err) = m.Example.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.Enum)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.AllOf)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.OneOf)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.AnyOf)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    if (m.Not != nil) {
        var (_, err) = m.Not.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Items != nil) {
        var (_, err) = m.Items.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Properties != nil) {
        var (_, err) = m.Properties.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.AdditionalProperties != nil) {
        var (_, err) = m.AdditionalProperties.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Default != nil) {
        var (_, err) = m.Default.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref SchemaOrReference m, @string root) {
    var errors = new slice<error>(0);
    {
        var (p, ok) = m.Oneof._<ж<SchemaOrReference_Schema>>(ᐧ);
        if (ok) {
            var (_, err) = p.Schema.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<SchemaOrReference_Reference>>(ᐧ);
        if (ok) {
            var (_, err) = p.Reference.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref SchemasOrReferences m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.AdditionalProperties)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref SecurityRequirement m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.AdditionalProperties)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref SecurityScheme m, @string root) {
    var errors = new slice<error>(0);
    if (m.Flows != nil) {
        var (_, err) = m.Flows.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref SecuritySchemeOrReference m, @string root) {
    var errors = new slice<error>(0);
    {
        var (p, ok) = m.Oneof._<ж<SecuritySchemeOrReference_SecurityScheme>>(ᐧ);
        if (ok) {
            var (_, err) = p.SecurityScheme.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<SecuritySchemeOrReference_Reference>>(ᐧ);
        if (ok) {
            var (_, err) = p.Reference.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref SecuritySchemesOrReferences m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.AdditionalProperties)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Server m, @string root) {
    var errors = new slice<error>(0);
    if (m.Variables != nil) {
        var (_, err) = m.Variables.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref ServerVariable m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref ServerVariables m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.AdditionalProperties)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref SpecificationExtension m, @string root) {
    var errors = new slice<error>(0);
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref StringArray m, @string root) {
    var errors = new slice<error>(0);
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Strings m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.AdditionalProperties)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Tag m, @string root) {
    var errors = new slice<error>(0);
    if (m.ExternalDocs != nil) {
        var (_, err) = m.ExternalDocs.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Xml m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.SpecificationExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<AdditionalPropertiesItem> Ꮡm) {
    var v0 = Ꮡm.GetSchemaOrReference();
    if (v0 != nil) {
        return v0.ToRawInfo();
    }
    var (v1, ok) = Ꮡm.GetOneof()._<ж<AdditionalPropertiesItem_Boolean>>(ᐧ); if (ok) {
        return compiler.NewScalarNodeForBool(v1.Boolean);
    }
    return compiler.NewNullNode();
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ref Any m) {
    error err = default;
    ref var node = ref heap(new yaml.Node(), out var Ꮡnode);
    err = yaml.Unmarshal(slice<byte>(m.Yaml), Ꮡnode);
    if (err == nil) {
        if (node.Kind == yaml.DocumentNode) {
            return node.Content[0];
        }
        return Ꮡnode;
    }
    return compiler.NewNullNode();
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<AnyOrExpression> Ꮡm) {
    var v0 = Ꮡm.GetAny();
    if (v0 != nil) {
        return v0.ToRawInfo();
    }
    var v1 = Ꮡm.GetExpression();
    if (v1 != nil) {
        return v1.ToRawInfo();
    }
    return compiler.NewNullNode();
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Callback> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Path != nil) {
        foreach (var (_, item) in range(m.Path)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ3 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ3);
            var evalᴛ4 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ4);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<CallbackOrReference> Ꮡm) {
    var v0 = Ꮡm.GetCallback();
    if (v0 != nil) {
        return v0.ToRawInfo();
    }
    var v1 = Ꮡm.GetReference();
    if (v1 != nil) {
        return v1.ToRawInfo();
    }
    return compiler.NewNullNode();
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<CallbacksOrReferences> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.AdditionalProperties != nil) {
        foreach (var (_, item) in range(m.AdditionalProperties)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Components> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Schemas != nil) {
        var evalᴛ1 = compiler.NewScalarNodeForString("schemas");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = m.Schemas.ToRawInfo();
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.Responses != nil) {
        var evalᴛ3 = compiler.NewScalarNodeForString("responses");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = m.Responses.ToRawInfo();
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Parameters != nil) {
        var evalᴛ5 = compiler.NewScalarNodeForString("parameters");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = m.Parameters.ToRawInfo();
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.Examples != nil) {
        var evalᴛ7 = compiler.NewScalarNodeForString("examples");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = m.Examples.ToRawInfo();
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.RequestBodies != nil) {
        var evalᴛ9 = compiler.NewScalarNodeForString("requestBodies");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = m.RequestBodies.ToRawInfo();
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.Headers != nil) {
        var evalᴛ11 = compiler.NewScalarNodeForString("headers");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = m.Headers.ToRawInfo();
        info.Content = append(info.Content, evalᴛ12);
    }
    if (m.SecuritySchemes != nil) {
        var evalᴛ13 = compiler.NewScalarNodeForString("securitySchemes");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = m.SecuritySchemes.ToRawInfo();
        info.Content = append(info.Content, evalᴛ14);
    }
    if (m.Links != nil) {
        var evalᴛ15 = compiler.NewScalarNodeForString("links");
        info.Content = append(info.Content, evalᴛ15);
        var evalᴛ16 = m.Links.ToRawInfo();
        info.Content = append(info.Content, evalᴛ16);
    }
    if (m.Callbacks != nil) {
        var evalᴛ17 = compiler.NewScalarNodeForString("callbacks");
        info.Content = append(info.Content, evalᴛ17);
        var evalᴛ18 = m.Callbacks.ToRawInfo();
        info.Content = append(info.Content, evalᴛ18);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ19 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ19);
            var evalᴛ20 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ20);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Contact> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Name != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.Url != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("url");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.Url);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Email != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("email");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.Email);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ7 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ7);
            var evalᴛ8 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ8);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<DefaultType> Ꮡm) {
    if (Ꮡm.GetOneof()._<ж<DefaultType_Number>>(out var v0)) {
        return compiler.NewScalarNodeForFloat(v0.Number);
    }
    if (Ꮡm.GetOneof()._<ж<DefaultType_Boolean>>(out var v1)) {
        return compiler.NewScalarNodeForBool(v1.Boolean);
    }
    if (Ꮡm.GetOneof()._<ж<DefaultType_String_>>(out var v2)) {
        return compiler.NewScalarNodeForString(v2.String_);
    }
    return compiler.NewNullNode();
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Discriminator> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    var evalᴛ1 = compiler.NewScalarNodeForString("propertyName");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForString(m.PropertyName);
    info.Content = append(info.Content, evalᴛ2);
    if (m.Mapping != nil) {
        var evalᴛ3 = compiler.NewScalarNodeForString("mapping");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = m.Mapping.ToRawInfo();
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ5 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ5);
            var evalᴛ6 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ6);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Document> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    var evalᴛ1 = compiler.NewScalarNodeForString("openapi");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForString(m.Openapi);
    info.Content = append(info.Content, evalᴛ2);
    var evalᴛ3 = compiler.NewScalarNodeForString("info");
    info.Content = append(info.Content, evalᴛ3);
    var evalᴛ4 = m.Info.ToRawInfo();
    info.Content = append(info.Content, evalᴛ4);
    if (len(m.Servers) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Servers)) {
            var evalᴛ5 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ5);
        }
        var evalᴛ6 = compiler.NewScalarNodeForString("servers");
        info.Content = append(info.Content, evalᴛ6);
        info.Content = append(info.Content, items);
    }
    var evalᴛ7 = compiler.NewScalarNodeForString("paths");
    info.Content = append(info.Content, evalᴛ7);
    var evalᴛ8 = m.Paths.ToRawInfo();
    info.Content = append(info.Content, evalᴛ8);
    if (m.Components != nil) {
        var evalᴛ9 = compiler.NewScalarNodeForString("components");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = m.Components.ToRawInfo();
        info.Content = append(info.Content, evalᴛ10);
    }
    if (len(m.Security) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Security)) {
            var evalᴛ11 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ11);
        }
        var evalᴛ12 = compiler.NewScalarNodeForString("security");
        info.Content = append(info.Content, evalᴛ12);
        info.Content = append(info.Content, items);
    }
    if (len(m.Tags) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Tags)) {
            var evalᴛ13 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ13);
        }
        var evalᴛ14 = compiler.NewScalarNodeForString("tags");
        info.Content = append(info.Content, evalᴛ14);
        info.Content = append(info.Content, items);
    }
    if (m.ExternalDocs != nil) {
        var evalᴛ15 = compiler.NewScalarNodeForString("externalDocs");
        info.Content = append(info.Content, evalᴛ15);
        var evalᴛ16 = m.ExternalDocs.ToRawInfo();
        info.Content = append(info.Content, evalᴛ16);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ17 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ17);
            var evalᴛ18 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ18);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Encoding> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.ContentType != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("contentType");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.ContentType);
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.Headers != nil) {
        var evalᴛ3 = compiler.NewScalarNodeForString("headers");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = m.Headers.ToRawInfo();
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Style != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("style");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.Style);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.Explode != false) {
        var evalᴛ7 = compiler.NewScalarNodeForString("explode");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForBool(m.Explode);
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.AllowReserved != false) {
        var evalᴛ9 = compiler.NewScalarNodeForString("allowReserved");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = compiler.NewScalarNodeForBool(m.AllowReserved);
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ11 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ11);
            var evalᴛ12 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ12);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Encodings> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.AdditionalProperties != nil) {
        foreach (var (_, item) in range(m.AdditionalProperties)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Example> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Summary != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("summary");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Summary);
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.Description != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Value != nil) {
        var evalᴛ5 = compiler.NewScalarNodeForString("value");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = m.Value.ToRawInfo();
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.ExternalValue != ""u8) {
        var evalᴛ7 = compiler.NewScalarNodeForString("externalValue");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForString(m.ExternalValue);
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ9 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ9);
            var evalᴛ10 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ10);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<ExampleOrReference> Ꮡm) {
    var v0 = Ꮡm.GetExample();
    if (v0 != nil) {
        return v0.ToRawInfo();
    }
    var v1 = Ꮡm.GetReference();
    if (v1 != nil) {
        return v1.ToRawInfo();
    }
    return compiler.NewNullNode();
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<ExamplesOrReferences> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.AdditionalProperties != nil) {
        foreach (var (_, item) in range(m.AdditionalProperties)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Expression> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.AdditionalProperties != nil) {
        foreach (var (_, item) in range(m.AdditionalProperties)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<ExternalDocs> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Description != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ2);
    }
    var evalᴛ3 = compiler.NewScalarNodeForString("url");
    info.Content = append(info.Content, evalᴛ3);
    var evalᴛ4 = compiler.NewScalarNodeForString(m.Url);
    info.Content = append(info.Content, evalᴛ4);
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ5 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ5);
            var evalᴛ6 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ6);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Header> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Description != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.Required != false) {
        var evalᴛ3 = compiler.NewScalarNodeForString("required");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForBool(m.Required);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Deprecated != false) {
        var evalᴛ5 = compiler.NewScalarNodeForString("deprecated");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForBool(m.Deprecated);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.AllowEmptyValue != false) {
        var evalᴛ7 = compiler.NewScalarNodeForString("allowEmptyValue");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForBool(m.AllowEmptyValue);
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.Style != ""u8) {
        var evalᴛ9 = compiler.NewScalarNodeForString("style");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = compiler.NewScalarNodeForString(m.Style);
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.Explode != false) {
        var evalᴛ11 = compiler.NewScalarNodeForString("explode");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = compiler.NewScalarNodeForBool(m.Explode);
        info.Content = append(info.Content, evalᴛ12);
    }
    if (m.AllowReserved != false) {
        var evalᴛ13 = compiler.NewScalarNodeForString("allowReserved");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = compiler.NewScalarNodeForBool(m.AllowReserved);
        info.Content = append(info.Content, evalᴛ14);
    }
    if (m.Schema != nil) {
        var evalᴛ15 = compiler.NewScalarNodeForString("schema");
        info.Content = append(info.Content, evalᴛ15);
        var evalᴛ16 = m.Schema.ToRawInfo();
        info.Content = append(info.Content, evalᴛ16);
    }
    if (m.Example != nil) {
        var evalᴛ17 = compiler.NewScalarNodeForString("example");
        info.Content = append(info.Content, evalᴛ17);
        var evalᴛ18 = m.Example.ToRawInfo();
        info.Content = append(info.Content, evalᴛ18);
    }
    if (m.Examples != nil) {
        var evalᴛ19 = compiler.NewScalarNodeForString("examples");
        info.Content = append(info.Content, evalᴛ19);
        var evalᴛ20 = m.Examples.ToRawInfo();
        info.Content = append(info.Content, evalᴛ20);
    }
    if (m.Content != nil) {
        var evalᴛ21 = compiler.NewScalarNodeForString("content");
        info.Content = append(info.Content, evalᴛ21);
        var evalᴛ22 = m.Content.ToRawInfo();
        info.Content = append(info.Content, evalᴛ22);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ23 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ23);
            var evalᴛ24 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ24);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<HeaderOrReference> Ꮡm) {
    var v0 = Ꮡm.GetHeader();
    if (v0 != nil) {
        return v0.ToRawInfo();
    }
    var v1 = Ꮡm.GetReference();
    if (v1 != nil) {
        return v1.ToRawInfo();
    }
    return compiler.NewNullNode();
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<HeadersOrReferences> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.AdditionalProperties != nil) {
        foreach (var (_, item) in range(m.AdditionalProperties)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Info> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    var evalᴛ1 = compiler.NewScalarNodeForString("title");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForString(m.Title);
    info.Content = append(info.Content, evalᴛ2);
    if (m.Description != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.TermsOfService != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("termsOfService");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.TermsOfService);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.Contact != nil) {
        var evalᴛ7 = compiler.NewScalarNodeForString("contact");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = m.Contact.ToRawInfo();
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.License != nil) {
        var evalᴛ9 = compiler.NewScalarNodeForString("license");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = m.License.ToRawInfo();
        info.Content = append(info.Content, evalᴛ10);
    }
    var evalᴛ11 = compiler.NewScalarNodeForString("version");
    info.Content = append(info.Content, evalᴛ11);
    var evalᴛ12 = compiler.NewScalarNodeForString(m.Version);
    info.Content = append(info.Content, evalᴛ12);
    if (m.Summary != ""u8) {
        var evalᴛ13 = compiler.NewScalarNodeForString("summary");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = compiler.NewScalarNodeForString(m.Summary);
        info.Content = append(info.Content, evalᴛ14);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ15 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ15);
            var evalᴛ16 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ16);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<ItemsItem> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (len(m.SchemaOrReference) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.SchemaOrReference)) {
            var evalᴛ1 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ1);
        }
        var evalᴛ2 = compiler.NewScalarNodeForString("schemaOrReference");
        info.Content = append(info.Content, evalᴛ2);
        info.Content = append(info.Content, items);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<License> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    var evalᴛ1 = compiler.NewScalarNodeForString("name");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
    info.Content = append(info.Content, evalᴛ2);
    if (m.Url != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("url");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.Url);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ5 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ5);
            var evalᴛ6 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ6);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Link> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.OperationRef != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("operationRef");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.OperationRef);
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.OperationId != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("operationId");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.OperationId);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Parameters != nil) {
        var evalᴛ5 = compiler.NewScalarNodeForString("parameters");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = m.Parameters.ToRawInfo();
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.RequestBody != nil) {
        var evalᴛ7 = compiler.NewScalarNodeForString("requestBody");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = m.RequestBody.ToRawInfo();
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.Description != ""u8) {
        var evalᴛ9 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.Server != nil) {
        var evalᴛ11 = compiler.NewScalarNodeForString("server");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = m.Server.ToRawInfo();
        info.Content = append(info.Content, evalᴛ12);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ13 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ13);
            var evalᴛ14 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ14);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<LinkOrReference> Ꮡm) {
    var v0 = Ꮡm.GetLink();
    if (v0 != nil) {
        return v0.ToRawInfo();
    }
    var v1 = Ꮡm.GetReference();
    if (v1 != nil) {
        return v1.ToRawInfo();
    }
    return compiler.NewNullNode();
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<LinksOrReferences> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.AdditionalProperties != nil) {
        foreach (var (_, item) in range(m.AdditionalProperties)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<MediaType> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Schema != nil) {
        var evalᴛ1 = compiler.NewScalarNodeForString("schema");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = m.Schema.ToRawInfo();
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.Example != nil) {
        var evalᴛ3 = compiler.NewScalarNodeForString("example");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = m.Example.ToRawInfo();
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Examples != nil) {
        var evalᴛ5 = compiler.NewScalarNodeForString("examples");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = m.Examples.ToRawInfo();
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.Encoding != nil) {
        var evalᴛ7 = compiler.NewScalarNodeForString("encoding");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = m.Encoding.ToRawInfo();
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ9 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ9);
            var evalᴛ10 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ10);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<MediaTypes> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.AdditionalProperties != nil) {
        foreach (var (_, item) in range(m.AdditionalProperties)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedAny> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Name != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.Value != nil) {
        var evalᴛ3 = compiler.NewScalarNodeForString("value");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = m.Value.ToRawInfo();
        info.Content = append(info.Content, evalᴛ4);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedCallbackOrReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Name != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ2);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedEncoding> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Name != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ2);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedExampleOrReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Name != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ2);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedHeaderOrReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Name != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ2);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedLinkOrReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Name != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ2);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedMediaType> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Name != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ2);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedParameterOrReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Name != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ2);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedPathItem> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Name != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ2);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedRequestBodyOrReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Name != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ2);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedResponseOrReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Name != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ2);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedSchemaOrReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Name != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ2);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedSecuritySchemeOrReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Name != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ2);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedServerVariable> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Name != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ2);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedString> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Name != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.Value != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("value");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.Value);
        info.Content = append(info.Content, evalᴛ4);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedStringArray> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Name != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ2);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<OauthFlow> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.AuthorizationUrl != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("authorizationUrl");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.AuthorizationUrl);
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.TokenUrl != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("tokenUrl");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.TokenUrl);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.RefreshUrl != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("refreshUrl");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.RefreshUrl);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.Scopes != nil) {
        var evalᴛ7 = compiler.NewScalarNodeForString("scopes");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = m.Scopes.ToRawInfo();
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ9 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ9);
            var evalᴛ10 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ10);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<OauthFlows> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Implicit != nil) {
        var evalᴛ1 = compiler.NewScalarNodeForString("implicit");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = m.Implicit.ToRawInfo();
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.Password != nil) {
        var evalᴛ3 = compiler.NewScalarNodeForString("password");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = m.Password.ToRawInfo();
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.ClientCredentials != nil) {
        var evalᴛ5 = compiler.NewScalarNodeForString("clientCredentials");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = m.ClientCredentials.ToRawInfo();
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.AuthorizationCode != nil) {
        var evalᴛ7 = compiler.NewScalarNodeForString("authorizationCode");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = m.AuthorizationCode.ToRawInfo();
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ9 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ9);
            var evalᴛ10 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ10);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Object> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.AdditionalProperties != nil) {
        foreach (var (_, item) in range(m.AdditionalProperties)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Operation> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (len(m.Tags) != 0) {
        var evalᴛ1 = compiler.NewScalarNodeForString("tags");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewSequenceNodeForStringArray(m.Tags);
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.Summary != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("summary");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.Summary);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Description != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.ExternalDocs != nil) {
        var evalᴛ7 = compiler.NewScalarNodeForString("externalDocs");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = m.ExternalDocs.ToRawInfo();
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.OperationId != ""u8) {
        var evalᴛ9 = compiler.NewScalarNodeForString("operationId");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = compiler.NewScalarNodeForString(m.OperationId);
        info.Content = append(info.Content, evalᴛ10);
    }
    if (len(m.Parameters) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Parameters)) {
            var evalᴛ11 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ11);
        }
        var evalᴛ12 = compiler.NewScalarNodeForString("parameters");
        info.Content = append(info.Content, evalᴛ12);
        info.Content = append(info.Content, items);
    }
    if (m.RequestBody != nil) {
        var evalᴛ13 = compiler.NewScalarNodeForString("requestBody");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = m.RequestBody.ToRawInfo();
        info.Content = append(info.Content, evalᴛ14);
    }
    var evalᴛ15 = compiler.NewScalarNodeForString("responses");
    info.Content = append(info.Content, evalᴛ15);
    var evalᴛ16 = m.Responses.ToRawInfo();
    info.Content = append(info.Content, evalᴛ16);
    if (m.Callbacks != nil) {
        var evalᴛ17 = compiler.NewScalarNodeForString("callbacks");
        info.Content = append(info.Content, evalᴛ17);
        var evalᴛ18 = m.Callbacks.ToRawInfo();
        info.Content = append(info.Content, evalᴛ18);
    }
    if (m.Deprecated != false) {
        var evalᴛ19 = compiler.NewScalarNodeForString("deprecated");
        info.Content = append(info.Content, evalᴛ19);
        var evalᴛ20 = compiler.NewScalarNodeForBool(m.Deprecated);
        info.Content = append(info.Content, evalᴛ20);
    }
    if (len(m.Security) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Security)) {
            var evalᴛ21 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ21);
        }
        var evalᴛ22 = compiler.NewScalarNodeForString("security");
        info.Content = append(info.Content, evalᴛ22);
        info.Content = append(info.Content, items);
    }
    if (len(m.Servers) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Servers)) {
            var evalᴛ23 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ23);
        }
        var evalᴛ24 = compiler.NewScalarNodeForString("servers");
        info.Content = append(info.Content, evalᴛ24);
        info.Content = append(info.Content, items);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ25 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ25);
            var evalᴛ26 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ26);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Parameter> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    var evalᴛ1 = compiler.NewScalarNodeForString("name");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
    info.Content = append(info.Content, evalᴛ2);
    var evalᴛ3 = compiler.NewScalarNodeForString("in");
    info.Content = append(info.Content, evalᴛ3);
    var evalᴛ4 = compiler.NewScalarNodeForString(m.In);
    info.Content = append(info.Content, evalᴛ4);
    if (m.Description != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.Required != false) {
        var evalᴛ7 = compiler.NewScalarNodeForString("required");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForBool(m.Required);
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.Deprecated != false) {
        var evalᴛ9 = compiler.NewScalarNodeForString("deprecated");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = compiler.NewScalarNodeForBool(m.Deprecated);
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.AllowEmptyValue != false) {
        var evalᴛ11 = compiler.NewScalarNodeForString("allowEmptyValue");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = compiler.NewScalarNodeForBool(m.AllowEmptyValue);
        info.Content = append(info.Content, evalᴛ12);
    }
    if (m.Style != ""u8) {
        var evalᴛ13 = compiler.NewScalarNodeForString("style");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = compiler.NewScalarNodeForString(m.Style);
        info.Content = append(info.Content, evalᴛ14);
    }
    if (m.Explode != false) {
        var evalᴛ15 = compiler.NewScalarNodeForString("explode");
        info.Content = append(info.Content, evalᴛ15);
        var evalᴛ16 = compiler.NewScalarNodeForBool(m.Explode);
        info.Content = append(info.Content, evalᴛ16);
    }
    if (m.AllowReserved != false) {
        var evalᴛ17 = compiler.NewScalarNodeForString("allowReserved");
        info.Content = append(info.Content, evalᴛ17);
        var evalᴛ18 = compiler.NewScalarNodeForBool(m.AllowReserved);
        info.Content = append(info.Content, evalᴛ18);
    }
    if (m.Schema != nil) {
        var evalᴛ19 = compiler.NewScalarNodeForString("schema");
        info.Content = append(info.Content, evalᴛ19);
        var evalᴛ20 = m.Schema.ToRawInfo();
        info.Content = append(info.Content, evalᴛ20);
    }
    if (m.Example != nil) {
        var evalᴛ21 = compiler.NewScalarNodeForString("example");
        info.Content = append(info.Content, evalᴛ21);
        var evalᴛ22 = m.Example.ToRawInfo();
        info.Content = append(info.Content, evalᴛ22);
    }
    if (m.Examples != nil) {
        var evalᴛ23 = compiler.NewScalarNodeForString("examples");
        info.Content = append(info.Content, evalᴛ23);
        var evalᴛ24 = m.Examples.ToRawInfo();
        info.Content = append(info.Content, evalᴛ24);
    }
    if (m.Content != nil) {
        var evalᴛ25 = compiler.NewScalarNodeForString("content");
        info.Content = append(info.Content, evalᴛ25);
        var evalᴛ26 = m.Content.ToRawInfo();
        info.Content = append(info.Content, evalᴛ26);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ27 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ27);
            var evalᴛ28 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ28);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<ParameterOrReference> Ꮡm) {
    var v0 = Ꮡm.GetParameter();
    if (v0 != nil) {
        return v0.ToRawInfo();
    }
    var v1 = Ꮡm.GetReference();
    if (v1 != nil) {
        return v1.ToRawInfo();
    }
    return compiler.NewNullNode();
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<ParametersOrReferences> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.AdditionalProperties != nil) {
        foreach (var (_, item) in range(m.AdditionalProperties)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<PathItem> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.XRef != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("$ref");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.XRef);
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.Summary != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("summary");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.Summary);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Description != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.Get != nil) {
        var evalᴛ7 = compiler.NewScalarNodeForString("get");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = m.Get.ToRawInfo();
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.Put != nil) {
        var evalᴛ9 = compiler.NewScalarNodeForString("put");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = m.Put.ToRawInfo();
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.Post != nil) {
        var evalᴛ11 = compiler.NewScalarNodeForString("post");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = m.Post.ToRawInfo();
        info.Content = append(info.Content, evalᴛ12);
    }
    if (m.Delete != nil) {
        var evalᴛ13 = compiler.NewScalarNodeForString("delete");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = m.Delete.ToRawInfo();
        info.Content = append(info.Content, evalᴛ14);
    }
    if (m.Options != nil) {
        var evalᴛ15 = compiler.NewScalarNodeForString("options");
        info.Content = append(info.Content, evalᴛ15);
        var evalᴛ16 = m.Options.ToRawInfo();
        info.Content = append(info.Content, evalᴛ16);
    }
    if (m.Head != nil) {
        var evalᴛ17 = compiler.NewScalarNodeForString("head");
        info.Content = append(info.Content, evalᴛ17);
        var evalᴛ18 = m.Head.ToRawInfo();
        info.Content = append(info.Content, evalᴛ18);
    }
    if (m.Patch != nil) {
        var evalᴛ19 = compiler.NewScalarNodeForString("patch");
        info.Content = append(info.Content, evalᴛ19);
        var evalᴛ20 = m.Patch.ToRawInfo();
        info.Content = append(info.Content, evalᴛ20);
    }
    if (m.Trace != nil) {
        var evalᴛ21 = compiler.NewScalarNodeForString("trace");
        info.Content = append(info.Content, evalᴛ21);
        var evalᴛ22 = m.Trace.ToRawInfo();
        info.Content = append(info.Content, evalᴛ22);
    }
    if (len(m.Servers) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Servers)) {
            var evalᴛ23 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ23);
        }
        var evalᴛ24 = compiler.NewScalarNodeForString("servers");
        info.Content = append(info.Content, evalᴛ24);
        info.Content = append(info.Content, items);
    }
    if (len(m.Parameters) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Parameters)) {
            var evalᴛ25 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ25);
        }
        var evalᴛ26 = compiler.NewScalarNodeForString("parameters");
        info.Content = append(info.Content, evalᴛ26);
        info.Content = append(info.Content, items);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ27 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ27);
            var evalᴛ28 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ28);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Paths> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Path != nil) {
        foreach (var (_, item) in range(m.Path)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ3 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ3);
            var evalᴛ4 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ4);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Properties> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.AdditionalProperties != nil) {
        foreach (var (_, item) in range(m.AdditionalProperties)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Reference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    var evalᴛ1 = compiler.NewScalarNodeForString("$ref");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForString(m.XRef);
    info.Content = append(info.Content, evalᴛ2);
    if (m.Summary != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("summary");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.Summary);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Description != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ6);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<RequestBodiesOrReferences> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.AdditionalProperties != nil) {
        foreach (var (_, item) in range(m.AdditionalProperties)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<RequestBody> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Description != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ2);
    }
    var evalᴛ3 = compiler.NewScalarNodeForString("content");
    info.Content = append(info.Content, evalᴛ3);
    var evalᴛ4 = m.Content.ToRawInfo();
    info.Content = append(info.Content, evalᴛ4);
    if (m.Required != false) {
        var evalᴛ5 = compiler.NewScalarNodeForString("required");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForBool(m.Required);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ7 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ7);
            var evalᴛ8 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ8);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<RequestBodyOrReference> Ꮡm) {
    var v0 = Ꮡm.GetRequestBody();
    if (v0 != nil) {
        return v0.ToRawInfo();
    }
    var v1 = Ꮡm.GetReference();
    if (v1 != nil) {
        return v1.ToRawInfo();
    }
    return compiler.NewNullNode();
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Response> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    var evalᴛ1 = compiler.NewScalarNodeForString("description");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForString(m.Description);
    info.Content = append(info.Content, evalᴛ2);
    if (m.Headers != nil) {
        var evalᴛ3 = compiler.NewScalarNodeForString("headers");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = m.Headers.ToRawInfo();
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Content != nil) {
        var evalᴛ5 = compiler.NewScalarNodeForString("content");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = m.Content.ToRawInfo();
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.Links != nil) {
        var evalᴛ7 = compiler.NewScalarNodeForString("links");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = m.Links.ToRawInfo();
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ9 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ9);
            var evalᴛ10 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ10);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<ResponseOrReference> Ꮡm) {
    var v0 = Ꮡm.GetResponse();
    if (v0 != nil) {
        return v0.ToRawInfo();
    }
    var v1 = Ꮡm.GetReference();
    if (v1 != nil) {
        return v1.ToRawInfo();
    }
    return compiler.NewNullNode();
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Responses> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Default != nil) {
        var evalᴛ1 = compiler.NewScalarNodeForString("default");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = m.Default.ToRawInfo();
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.ResponseOrReference != nil) {
        foreach (var (_, item) in range(m.ResponseOrReference)) {
            var evalᴛ3 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ3);
            var evalᴛ4 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ4);
        }
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ5 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ5);
            var evalᴛ6 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ6);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<ResponsesOrReferences> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.AdditionalProperties != nil) {
        foreach (var (_, item) in range(m.AdditionalProperties)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Schema> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Nullable != false) {
        var evalᴛ1 = compiler.NewScalarNodeForString("nullable");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForBool(m.Nullable);
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.Discriminator != nil) {
        var evalᴛ3 = compiler.NewScalarNodeForString("discriminator");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = m.Discriminator.ToRawInfo();
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.ReadOnly != false) {
        var evalᴛ5 = compiler.NewScalarNodeForString("readOnly");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForBool(m.ReadOnly);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.WriteOnly != false) {
        var evalᴛ7 = compiler.NewScalarNodeForString("writeOnly");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForBool(m.WriteOnly);
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.Xml != nil) {
        var evalᴛ9 = compiler.NewScalarNodeForString("xml");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = m.Xml.ToRawInfo();
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.ExternalDocs != nil) {
        var evalᴛ11 = compiler.NewScalarNodeForString("externalDocs");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = m.ExternalDocs.ToRawInfo();
        info.Content = append(info.Content, evalᴛ12);
    }
    if (m.Example != nil) {
        var evalᴛ13 = compiler.NewScalarNodeForString("example");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = m.Example.ToRawInfo();
        info.Content = append(info.Content, evalᴛ14);
    }
    if (m.Deprecated != false) {
        var evalᴛ15 = compiler.NewScalarNodeForString("deprecated");
        info.Content = append(info.Content, evalᴛ15);
        var evalᴛ16 = compiler.NewScalarNodeForBool(m.Deprecated);
        info.Content = append(info.Content, evalᴛ16);
    }
    if (m.Title != ""u8) {
        var evalᴛ17 = compiler.NewScalarNodeForString("title");
        info.Content = append(info.Content, evalᴛ17);
        var evalᴛ18 = compiler.NewScalarNodeForString(m.Title);
        info.Content = append(info.Content, evalᴛ18);
    }
    if (m.MultipleOf != 0.0D) {
        var evalᴛ19 = compiler.NewScalarNodeForString("multipleOf");
        info.Content = append(info.Content, evalᴛ19);
        var evalᴛ20 = compiler.NewScalarNodeForFloat(m.MultipleOf);
        info.Content = append(info.Content, evalᴛ20);
    }
    if (m.Maximum != 0.0D) {
        var evalᴛ21 = compiler.NewScalarNodeForString("maximum");
        info.Content = append(info.Content, evalᴛ21);
        var evalᴛ22 = compiler.NewScalarNodeForFloat(m.Maximum);
        info.Content = append(info.Content, evalᴛ22);
    }
    if (m.ExclusiveMaximum != false) {
        var evalᴛ23 = compiler.NewScalarNodeForString("exclusiveMaximum");
        info.Content = append(info.Content, evalᴛ23);
        var evalᴛ24 = compiler.NewScalarNodeForBool(m.ExclusiveMaximum);
        info.Content = append(info.Content, evalᴛ24);
    }
    if (m.Minimum != 0.0D) {
        var evalᴛ25 = compiler.NewScalarNodeForString("minimum");
        info.Content = append(info.Content, evalᴛ25);
        var evalᴛ26 = compiler.NewScalarNodeForFloat(m.Minimum);
        info.Content = append(info.Content, evalᴛ26);
    }
    if (m.ExclusiveMinimum != false) {
        var evalᴛ27 = compiler.NewScalarNodeForString("exclusiveMinimum");
        info.Content = append(info.Content, evalᴛ27);
        var evalᴛ28 = compiler.NewScalarNodeForBool(m.ExclusiveMinimum);
        info.Content = append(info.Content, evalᴛ28);
    }
    if (m.MaxLength != 0) {
        var evalᴛ29 = compiler.NewScalarNodeForString("maxLength");
        info.Content = append(info.Content, evalᴛ29);
        var evalᴛ30 = compiler.NewScalarNodeForInt(m.MaxLength);
        info.Content = append(info.Content, evalᴛ30);
    }
    if (m.MinLength != 0) {
        var evalᴛ31 = compiler.NewScalarNodeForString("minLength");
        info.Content = append(info.Content, evalᴛ31);
        var evalᴛ32 = compiler.NewScalarNodeForInt(m.MinLength);
        info.Content = append(info.Content, evalᴛ32);
    }
    if (m.Pattern != ""u8) {
        var evalᴛ33 = compiler.NewScalarNodeForString("pattern");
        info.Content = append(info.Content, evalᴛ33);
        var evalᴛ34 = compiler.NewScalarNodeForString(m.Pattern);
        info.Content = append(info.Content, evalᴛ34);
    }
    if (m.MaxItems != 0) {
        var evalᴛ35 = compiler.NewScalarNodeForString("maxItems");
        info.Content = append(info.Content, evalᴛ35);
        var evalᴛ36 = compiler.NewScalarNodeForInt(m.MaxItems);
        info.Content = append(info.Content, evalᴛ36);
    }
    if (m.MinItems != 0) {
        var evalᴛ37 = compiler.NewScalarNodeForString("minItems");
        info.Content = append(info.Content, evalᴛ37);
        var evalᴛ38 = compiler.NewScalarNodeForInt(m.MinItems);
        info.Content = append(info.Content, evalᴛ38);
    }
    if (m.UniqueItems != false) {
        var evalᴛ39 = compiler.NewScalarNodeForString("uniqueItems");
        info.Content = append(info.Content, evalᴛ39);
        var evalᴛ40 = compiler.NewScalarNodeForBool(m.UniqueItems);
        info.Content = append(info.Content, evalᴛ40);
    }
    if (m.MaxProperties != 0) {
        var evalᴛ41 = compiler.NewScalarNodeForString("maxProperties");
        info.Content = append(info.Content, evalᴛ41);
        var evalᴛ42 = compiler.NewScalarNodeForInt(m.MaxProperties);
        info.Content = append(info.Content, evalᴛ42);
    }
    if (m.MinProperties != 0) {
        var evalᴛ43 = compiler.NewScalarNodeForString("minProperties");
        info.Content = append(info.Content, evalᴛ43);
        var evalᴛ44 = compiler.NewScalarNodeForInt(m.MinProperties);
        info.Content = append(info.Content, evalᴛ44);
    }
    if (len(m.Required) != 0) {
        var evalᴛ45 = compiler.NewScalarNodeForString("required");
        info.Content = append(info.Content, evalᴛ45);
        var evalᴛ46 = compiler.NewSequenceNodeForStringArray(m.Required);
        info.Content = append(info.Content, evalᴛ46);
    }
    if (len(m.Enum) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Enum)) {
            var evalᴛ47 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ47);
        }
        var evalᴛ48 = compiler.NewScalarNodeForString("enum");
        info.Content = append(info.Content, evalᴛ48);
        info.Content = append(info.Content, items);
    }
    if (m.Type != ""u8) {
        var evalᴛ49 = compiler.NewScalarNodeForString("type");
        info.Content = append(info.Content, evalᴛ49);
        var evalᴛ50 = compiler.NewScalarNodeForString(m.Type);
        info.Content = append(info.Content, evalᴛ50);
    }
    if (len(m.AllOf) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.AllOf)) {
            var evalᴛ51 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ51);
        }
        var evalᴛ52 = compiler.NewScalarNodeForString("allOf");
        info.Content = append(info.Content, evalᴛ52);
        info.Content = append(info.Content, items);
    }
    if (len(m.OneOf) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.OneOf)) {
            var evalᴛ53 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ53);
        }
        var evalᴛ54 = compiler.NewScalarNodeForString("oneOf");
        info.Content = append(info.Content, evalᴛ54);
        info.Content = append(info.Content, items);
    }
    if (len(m.AnyOf) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.AnyOf)) {
            var evalᴛ55 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ55);
        }
        var evalᴛ56 = compiler.NewScalarNodeForString("anyOf");
        info.Content = append(info.Content, evalᴛ56);
        info.Content = append(info.Content, items);
    }
    if (m.Not != nil) {
        var evalᴛ57 = compiler.NewScalarNodeForString("not");
        info.Content = append(info.Content, evalᴛ57);
        var evalᴛ58 = m.Not.ToRawInfo();
        info.Content = append(info.Content, evalᴛ58);
    }
    if (m.Items != nil) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Items.SchemaOrReference)) {
            var evalᴛ59 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ59);
        }
        if (len(items.Content) == 1) {
            items = items.Content[0];
        }
        var evalᴛ60 = compiler.NewScalarNodeForString("items");
        info.Content = append(info.Content, evalᴛ60);
        info.Content = append(info.Content, items);
    }
    if (m.Properties != nil) {
        var evalᴛ61 = compiler.NewScalarNodeForString("properties");
        info.Content = append(info.Content, evalᴛ61);
        var evalᴛ62 = m.Properties.ToRawInfo();
        info.Content = append(info.Content, evalᴛ62);
    }
    if (m.AdditionalProperties != nil) {
        var evalᴛ63 = compiler.NewScalarNodeForString("additionalProperties");
        info.Content = append(info.Content, evalᴛ63);
        var evalᴛ64 = m.AdditionalProperties.ToRawInfo();
        info.Content = append(info.Content, evalᴛ64);
    }
    if (m.Default != nil) {
        var evalᴛ65 = compiler.NewScalarNodeForString("default");
        info.Content = append(info.Content, evalᴛ65);
        var evalᴛ66 = m.Default.ToRawInfo();
        info.Content = append(info.Content, evalᴛ66);
    }
    if (m.Description != ""u8) {
        var evalᴛ67 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ67);
        var evalᴛ68 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ68);
    }
    if (m.Format != ""u8) {
        var evalᴛ69 = compiler.NewScalarNodeForString("format");
        info.Content = append(info.Content, evalᴛ69);
        var evalᴛ70 = compiler.NewScalarNodeForString(m.Format);
        info.Content = append(info.Content, evalᴛ70);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ71 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ71);
            var evalᴛ72 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ72);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<SchemaOrReference> Ꮡm) {
    var v0 = Ꮡm.GetSchema();
    if (v0 != nil) {
        return v0.ToRawInfo();
    }
    var v1 = Ꮡm.GetReference();
    if (v1 != nil) {
        return v1.ToRawInfo();
    }
    return compiler.NewNullNode();
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<SchemasOrReferences> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.AdditionalProperties != nil) {
        foreach (var (_, item) in range(m.AdditionalProperties)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<SecurityRequirement> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.AdditionalProperties != nil) {
        foreach (var (_, item) in range(m.AdditionalProperties)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<SecurityScheme> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    var evalᴛ1 = compiler.NewScalarNodeForString("type");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForString(m.Type);
    info.Content = append(info.Content, evalᴛ2);
    if (m.Description != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Name != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.In != ""u8) {
        var evalᴛ7 = compiler.NewScalarNodeForString("in");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForString(m.In);
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.Scheme != ""u8) {
        var evalᴛ9 = compiler.NewScalarNodeForString("scheme");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = compiler.NewScalarNodeForString(m.Scheme);
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.BearerFormat != ""u8) {
        var evalᴛ11 = compiler.NewScalarNodeForString("bearerFormat");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = compiler.NewScalarNodeForString(m.BearerFormat);
        info.Content = append(info.Content, evalᴛ12);
    }
    if (m.Flows != nil) {
        var evalᴛ13 = compiler.NewScalarNodeForString("flows");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = m.Flows.ToRawInfo();
        info.Content = append(info.Content, evalᴛ14);
    }
    if (m.OpenIdConnectUrl != ""u8) {
        var evalᴛ15 = compiler.NewScalarNodeForString("openIdConnectUrl");
        info.Content = append(info.Content, evalᴛ15);
        var evalᴛ16 = compiler.NewScalarNodeForString(m.OpenIdConnectUrl);
        info.Content = append(info.Content, evalᴛ16);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ17 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ17);
            var evalᴛ18 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ18);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<SecuritySchemeOrReference> Ꮡm) {
    var v0 = Ꮡm.GetSecurityScheme();
    if (v0 != nil) {
        return v0.ToRawInfo();
    }
    var v1 = Ꮡm.GetReference();
    if (v1 != nil) {
        return v1.ToRawInfo();
    }
    return compiler.NewNullNode();
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<SecuritySchemesOrReferences> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.AdditionalProperties != nil) {
        foreach (var (_, item) in range(m.AdditionalProperties)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Server> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    var evalᴛ1 = compiler.NewScalarNodeForString("url");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForString(m.Url);
    info.Content = append(info.Content, evalᴛ2);
    if (m.Description != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Variables != nil) {
        var evalᴛ5 = compiler.NewScalarNodeForString("variables");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = m.Variables.ToRawInfo();
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ7 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ7);
            var evalᴛ8 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ8);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<ServerVariable> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (len(m.Enum) != 0) {
        var evalᴛ1 = compiler.NewScalarNodeForString("enum");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewSequenceNodeForStringArray(m.Enum);
        info.Content = append(info.Content, evalᴛ2);
    }
    var evalᴛ3 = compiler.NewScalarNodeForString("default");
    info.Content = append(info.Content, evalᴛ3);
    var evalᴛ4 = compiler.NewScalarNodeForString(m.Default);
    info.Content = append(info.Content, evalᴛ4);
    if (m.Description != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ7 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ7);
            var evalᴛ8 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ8);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<ServerVariables> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.AdditionalProperties != nil) {
        foreach (var (_, item) in range(m.AdditionalProperties)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<SpecificationExtension> Ꮡm) {
    if (Ꮡm.GetOneof()._<ж<SpecificationExtension_Number>>(out var v0)) {
        return compiler.NewScalarNodeForFloat(v0.Number);
    }
    if (Ꮡm.GetOneof()._<ж<SpecificationExtension_Boolean>>(out var v1)) {
        return compiler.NewScalarNodeForBool(v1.Boolean);
    }
    if (Ꮡm.GetOneof()._<ж<SpecificationExtension_String_>>(out var v2)) {
        return compiler.NewScalarNodeForString(v2.String_);
    }
    return compiler.NewNullNode();
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ref StringArray m) {
    return compiler.NewSequenceNodeForStringArray(m.Value);
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Strings> Ꮡm) {
    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Tag> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    var evalᴛ1 = compiler.NewScalarNodeForString("name");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
    info.Content = append(info.Content, evalᴛ2);
    if (m.Description != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.ExternalDocs != nil) {
        var evalᴛ5 = compiler.NewScalarNodeForString("externalDocs");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = m.ExternalDocs.ToRawInfo();
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ7 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ7);
            var evalᴛ8 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ8);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Xml> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Name != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.Namespace != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("namespace");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.Namespace);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Prefix != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("prefix");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.Prefix);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.Attribute != false) {
        var evalᴛ7 = compiler.NewScalarNodeForString("attribute");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForBool(m.Attribute);
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.Wrapped != false) {
        var evalᴛ9 = compiler.NewScalarNodeForString("wrapped");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = compiler.NewScalarNodeForBool(m.Wrapped);
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.SpecificationExtension != nil) {
        foreach (var (_, item) in range(m.SpecificationExtension)) {
            var evalᴛ11 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ11);
            var evalᴛ12 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ12);
        }
    }
    return info;
}

internal static ж<regexp.Regexp> pattern0 = regexp.MustCompile("^");
internal static ж<regexp.Regexp> pattern1 = regexp.MustCompile("^x-");
internal static ж<regexp.Regexp> pattern2 = regexp.MustCompile("^/");
internal static ж<regexp.Regexp> pattern3 = regexp.MustCompile("^([0-9X]{3})$");

} // end openapi_v3_package
