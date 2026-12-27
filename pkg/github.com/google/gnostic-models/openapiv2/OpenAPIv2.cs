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

namespace go.github.com.google.gnostic_models.openapiv2;

using fmt = fmt_package;
using regexp = regexp_package;
using strings = strings_package;
using yaml = global::go.go.yaml.@in.yaml.v3.yaml_package;
using compiler = global::go.github.com.google.gnostic_models.compiler_package;
using anypb = global::go.google.golang.org.protobuf.types.known.anypb_package;
using global::go.github.com.google.gnostic_models;

partial class openapi_v2_package {

public static @string Version() {
    return "openapi_v2";
}

public static (ж<AdditionalPropertiesItem>, error) NewAdditionalPropertiesItem(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new AdditionalPropertiesItem());
    var matched = false;
    {
        var (m, okΔ1) = compiler.UnpackMap(@in);
        if (okΔ1) {
            var (t, matchingError) = NewSchema(m, compiler.NewContext("schema", m, context));
            if (matchingError == nil) {
                x.Oneof = new AdditionalPropertiesItem_SchemaжisAdditionalPropertiesItem_Oneof(Ꮡ(new AdditionalPropertiesItem_Schema(Schema: t)));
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

public static (ж<ApiKeySecurity>, error) NewApiKeySecurity(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new ApiKeySecurity());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["in", "name", "type"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["description", "in", "name", "type"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
            if (ok && !compiler.StringArrayContainsValue(["apiKey"], x.Type)) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "name");
        if (v2 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "in");
        if (v3 != nil) {
            (x.In, ok) = compiler.StringForScalarNode(v3);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for in: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (ok && !compiler.StringArrayContainsValue(["header", "query"], x.In)) {
                @string message = fmt.Sprintf("has unexpected value for in: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v4 = compiler.MapValueForKey(m, "description");
        if (v4 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.VendorExtension = new slice<ж<NamedAny>>(0);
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<BasicAuthenticationSecurity>, error) NewBasicAuthenticationSecurity(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new BasicAuthenticationSecurity());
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
        var allowedKeys = slice<@string>(["description", "type"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
            if (ok && !compiler.StringArrayContainsValue(["basic"], x.Type)) {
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
        x.VendorExtension = new slice<ж<NamedAny>>(0);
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<BodyParameter>, error) NewBodyParameter(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new BodyParameter());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["in", "name", "schema"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["description", "in", "name", "required", "schema"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
        var v2 = compiler.MapValueForKey(m, "name");
        if (v2 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "in");
        if (v3 != nil) {
            (x.In, ok) = compiler.StringForScalarNode(v3);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for in: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (ok && !compiler.StringArrayContainsValue(["body"], x.In)) {
                @string message = fmt.Sprintf("has unexpected value for in: %s"u8, compiler.Display(v3));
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
        var v5 = compiler.MapValueForKey(m, "schema");
        if (v5 != nil) {
            error err = default;
            (x.Schema, err) = NewSchema(v5, compiler.NewContext("schema", v5, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.VendorExtension = new slice<ж<NamedAny>>(0);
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
                    x.VendorExtension = append(x.VendorExtension, pair);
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
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
        x.VendorExtension = new slice<ж<NamedAny>>(0);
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Default>, error) NewDefault(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Default());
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

public static (ж<Definitions>, error) NewDefinitions(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Definitions());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedSchema>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedSchema());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewSchema(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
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
        var requiredKeys = slice<@string>(["info", "paths", "swagger"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["basePath", "consumes", "definitions", "externalDocs", "host", "info", "parameters", "paths", "produces", "responses", "schemes", "security", "securityDefinitions", "swagger", "tags"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "swagger");
        if (v1 != nil) {
            (x.Swagger, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for swagger: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (ok && !compiler.StringArrayContainsValue(["2.0"], x.Swagger)) {
                @string message = fmt.Sprintf("has unexpected value for swagger: %s"u8, compiler.Display(v1));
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
        var v3 = compiler.MapValueForKey(m, "host");
        if (v3 != nil) {
            (x.Host, ok) = compiler.StringForScalarNode(v3);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for host: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v4 = compiler.MapValueForKey(m, "basePath");
        if (v4 != nil) {
            (x.BasePath, ok) = compiler.StringForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for basePath: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v5 = compiler.MapValueForKey(m, "schemes");
        if (v5 != nil) {
            var (v, okΔ1) = compiler.SequenceNodeForNode(v5);
            if (okΔ1) {
                x.Schemes = compiler.StringArrayForSequenceNode(v);
            } else {
                @string message = fmt.Sprintf("has unexpected value for schemes: %s"u8, compiler.Display(v5));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (okΔ1 && !compiler.StringArrayContainsValues(["http", "https", "ws", "wss"], x.Schemes)) {
                @string message = fmt.Sprintf("has unexpected value for schemes: %s"u8, compiler.Display(v5));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v6 = compiler.MapValueForKey(m, "consumes");
        if (v6 != nil) {
            var (v, okΔ2) = compiler.SequenceNodeForNode(v6);
            if (okΔ2) {
                x.Consumes = compiler.StringArrayForSequenceNode(v);
            } else {
                @string message = fmt.Sprintf("has unexpected value for consumes: %s"u8, compiler.Display(v6));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v7 = compiler.MapValueForKey(m, "produces");
        if (v7 != nil) {
            var (v, okΔ3) = compiler.SequenceNodeForNode(v7);
            if (okΔ3) {
                x.Produces = compiler.StringArrayForSequenceNode(v);
            } else {
                @string message = fmt.Sprintf("has unexpected value for produces: %s"u8, compiler.Display(v7));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v8 = compiler.MapValueForKey(m, "paths");
        if (v8 != nil) {
            error err = default;
            (x.Paths, err) = NewPaths(v8, compiler.NewContext("paths", v8, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v9 = compiler.MapValueForKey(m, "definitions");
        if (v9 != nil) {
            error err = default;
            (x.Definitions, err) = NewDefinitions(v9, compiler.NewContext("definitions", v9, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v10 = compiler.MapValueForKey(m, "parameters");
        if (v10 != nil) {
            error err = default;
            (x.Parameters, err) = NewParameterDefinitions(v10, compiler.NewContext("parameters", v10, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v11 = compiler.MapValueForKey(m, "responses");
        if (v11 != nil) {
            error err = default;
            (x.Responses, err) = NewResponseDefinitions(v11, compiler.NewContext("responses", v11, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v12 = compiler.MapValueForKey(m, "security");
        if (v12 != nil) {
            x.Security = new slice<ж<SecurityRequirement>>(0);
            var (a, okΔ4) = compiler.SequenceNodeForNode(v12);
            if (okΔ4) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewSecurityRequirement(item, compiler.NewContext("security", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Security = append(x.Security, y);
                }
            }
        }
        var v13 = compiler.MapValueForKey(m, "securityDefinitions");
        if (v13 != nil) {
            error err = default;
            (x.SecurityDefinitions, err) = NewSecurityDefinitions(v13, compiler.NewContext("securityDefinitions", v13, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v14 = compiler.MapValueForKey(m, "tags");
        if (v14 != nil) {
            x.Tags = new slice<ж<Tag>>(0);
            var (a, okΔ5) = compiler.SequenceNodeForNode(v14);
            if (okΔ5) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewTag(item, compiler.NewContext("tags", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Tags = append(x.Tags, y);
                }
            }
        }
        var v15 = compiler.MapValueForKey(m, "externalDocs");
        if (v15 != nil) {
            error err = default;
            (x.ExternalDocs, err) = NewExternalDocs(v15, compiler.NewContext("externalDocs", v15, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.VendorExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ6) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ6) {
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Examples>, error) NewExamples(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Examples());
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
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
        x.VendorExtension = new slice<ж<NamedAny>>(0);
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<FileSchema>, error) NewFileSchema(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new FileSchema());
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
        var allowedKeys = slice<@string>(["default", "description", "example", "externalDocs", "format", "readOnly", "required", "title", "type"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "format");
        if (v1 != nil) {
            (x.Format, ok) = compiler.StringForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for format: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "title");
        if (v2 != nil) {
            (x.Title, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for title: %s"u8, compiler.Display(v2));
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
        var v4 = compiler.MapValueForKey(m, "default");
        if (v4 != nil) {
            error err = default;
            (x.Default, err) = NewAny(v4, compiler.NewContext("default", v4, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v5 = compiler.MapValueForKey(m, "required");
        if (v5 != nil) {
            var (v, okΔ1) = compiler.SequenceNodeForNode(v5);
            if (okΔ1) {
                x.Required = compiler.StringArrayForSequenceNode(v);
            } else {
                @string message = fmt.Sprintf("has unexpected value for required: %s"u8, compiler.Display(v5));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v6 = compiler.MapValueForKey(m, "type");
        if (v6 != nil) {
            (x.Type, ok) = compiler.StringForScalarNode(v6);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v6));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (ok && !compiler.StringArrayContainsValue(["file"], x.Type)) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v6));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v7 = compiler.MapValueForKey(m, "readOnly");
        if (v7 != nil) {
            (x.ReadOnly, ok) = compiler.BoolForScalarNode(v7);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for readOnly: %s"u8, compiler.Display(v7));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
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
        var v9 = compiler.MapValueForKey(m, "example");
        if (v9 != nil) {
            error err = default;
            (x.Example, err) = NewAny(v9, compiler.NewContext("example", v9, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.VendorExtension = new slice<ж<NamedAny>>(0);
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<FormDataParameterSubSchema>, error) NewFormDataParameterSubSchema(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new FormDataParameterSubSchema());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["allowEmptyValue", "collectionFormat", "default", "description", "enum", "exclusiveMaximum", "exclusiveMinimum", "format", "in", "items", "maxItems", "maxLength", "maximum", "minItems", "minLength", "minimum", "multipleOf", "name", "pattern", "required", "type", "uniqueItems"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "required");
        if (v1 != nil) {
            (x.Required, ok) = compiler.BoolForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for required: %s"u8, compiler.Display(v1));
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
            if (ok && !compiler.StringArrayContainsValue(["formData"], x.In)) {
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
        var v4 = compiler.MapValueForKey(m, "name");
        if (v4 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v5 = compiler.MapValueForKey(m, "allowEmptyValue");
        if (v5 != nil) {
            (x.AllowEmptyValue, ok) = compiler.BoolForScalarNode(v5);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for allowEmptyValue: %s"u8, compiler.Display(v5));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v6 = compiler.MapValueForKey(m, "type");
        if (v6 != nil) {
            (x.Type, ok) = compiler.StringForScalarNode(v6);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v6));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (ok && !compiler.StringArrayContainsValue(["string", "number", "boolean", "integer", "array", "file"], x.Type)) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v6));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v7 = compiler.MapValueForKey(m, "format");
        if (v7 != nil) {
            (x.Format, ok) = compiler.StringForScalarNode(v7);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for format: %s"u8, compiler.Display(v7));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v8 = compiler.MapValueForKey(m, "items");
        if (v8 != nil) {
            error err = default;
            (x.Items, err) = NewPrimitivesItems(v8, compiler.NewContext("items", v8, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v9 = compiler.MapValueForKey(m, "collectionFormat");
        if (v9 != nil) {
            (x.CollectionFormat, ok) = compiler.StringForScalarNode(v9);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for collectionFormat: %s"u8, compiler.Display(v9));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (ok && !compiler.StringArrayContainsValue(["csv", "ssv", "tsv", "pipes", "multi"], x.CollectionFormat)) {
                @string message = fmt.Sprintf("has unexpected value for collectionFormat: %s"u8, compiler.Display(v9));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v10 = compiler.MapValueForKey(m, "default");
        if (v10 != nil) {
            error err = default;
            (x.Default, err) = NewAny(v10, compiler.NewContext("default", v10, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v11 = compiler.MapValueForKey(m, "maximum");
        if (v11 != nil) {
            var (v, okΔ1) = compiler.FloatForScalarNode(v11);
            if (okΔ1) {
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
            var (v, okΔ2) = compiler.FloatForScalarNode(v13);
            if (okΔ2) {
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
            var (t, okΔ3) = compiler.IntForScalarNode(v15);
            if (okΔ3) {
                x.MaxLength = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maxLength: %s"u8, compiler.Display(v15));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v16 = compiler.MapValueForKey(m, "minLength");
        if (v16 != nil) {
            var (t, okΔ4) = compiler.IntForScalarNode(v16);
            if (okΔ4) {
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
            var (t, okΔ5) = compiler.IntForScalarNode(v18);
            if (okΔ5) {
                x.MaxItems = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maxItems: %s"u8, compiler.Display(v18));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v19 = compiler.MapValueForKey(m, "minItems");
        if (v19 != nil) {
            var (t, okΔ6) = compiler.IntForScalarNode(v19);
            if (okΔ6) {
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
        var v21 = compiler.MapValueForKey(m, "enum");
        if (v21 != nil) {
            x.Enum = new slice<ж<Any>>(0);
            var (a, okΔ7) = compiler.SequenceNodeForNode(v21);
            if (okΔ7) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewAny(item, compiler.NewContext("enum", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Enum = append(x.Enum, y);
                }
            }
        }
        var v22 = compiler.MapValueForKey(m, "multipleOf");
        if (v22 != nil) {
            var (v, okΔ8) = compiler.FloatForScalarNode(v22);
            if (okΔ8) {
                x.MultipleOf = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for multipleOf: %s"u8, compiler.Display(v22));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.VendorExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ9) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ9) {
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
                    x.VendorExtension = append(x.VendorExtension, pair);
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
        var requiredKeys = slice<@string>(["type"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["collectionFormat", "default", "description", "enum", "exclusiveMaximum", "exclusiveMinimum", "format", "items", "maxItems", "maxLength", "maximum", "minItems", "minLength", "minimum", "multipleOf", "pattern", "type", "uniqueItems"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
            if (ok && !compiler.StringArrayContainsValue(["string", "number", "integer", "boolean", "array"], x.Type)) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "format");
        if (v2 != nil) {
            (x.Format, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for format: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "items");
        if (v3 != nil) {
            error err = default;
            (x.Items, err) = NewPrimitivesItems(v3, compiler.NewContext("items", v3, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v4 = compiler.MapValueForKey(m, "collectionFormat");
        if (v4 != nil) {
            (x.CollectionFormat, ok) = compiler.StringForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for collectionFormat: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (ok && !compiler.StringArrayContainsValue(["csv", "ssv", "tsv", "pipes"], x.CollectionFormat)) {
                @string message = fmt.Sprintf("has unexpected value for collectionFormat: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v5 = compiler.MapValueForKey(m, "default");
        if (v5 != nil) {
            error err = default;
            (x.Default, err) = NewAny(v5, compiler.NewContext("default", v5, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v6 = compiler.MapValueForKey(m, "maximum");
        if (v6 != nil) {
            var (v, okΔ1) = compiler.FloatForScalarNode(v6);
            if (okΔ1) {
                x.Maximum = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maximum: %s"u8, compiler.Display(v6));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v7 = compiler.MapValueForKey(m, "exclusiveMaximum");
        if (v7 != nil) {
            (x.ExclusiveMaximum, ok) = compiler.BoolForScalarNode(v7);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for exclusiveMaximum: %s"u8, compiler.Display(v7));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v8 = compiler.MapValueForKey(m, "minimum");
        if (v8 != nil) {
            var (v, okΔ2) = compiler.FloatForScalarNode(v8);
            if (okΔ2) {
                x.Minimum = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minimum: %s"u8, compiler.Display(v8));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v9 = compiler.MapValueForKey(m, "exclusiveMinimum");
        if (v9 != nil) {
            (x.ExclusiveMinimum, ok) = compiler.BoolForScalarNode(v9);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for exclusiveMinimum: %s"u8, compiler.Display(v9));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v10 = compiler.MapValueForKey(m, "maxLength");
        if (v10 != nil) {
            var (t, okΔ3) = compiler.IntForScalarNode(v10);
            if (okΔ3) {
                x.MaxLength = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maxLength: %s"u8, compiler.Display(v10));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v11 = compiler.MapValueForKey(m, "minLength");
        if (v11 != nil) {
            var (t, okΔ4) = compiler.IntForScalarNode(v11);
            if (okΔ4) {
                x.MinLength = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minLength: %s"u8, compiler.Display(v11));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v12 = compiler.MapValueForKey(m, "pattern");
        if (v12 != nil) {
            (x.Pattern, ok) = compiler.StringForScalarNode(v12);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for pattern: %s"u8, compiler.Display(v12));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v13 = compiler.MapValueForKey(m, "maxItems");
        if (v13 != nil) {
            var (t, okΔ5) = compiler.IntForScalarNode(v13);
            if (okΔ5) {
                x.MaxItems = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maxItems: %s"u8, compiler.Display(v13));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v14 = compiler.MapValueForKey(m, "minItems");
        if (v14 != nil) {
            var (t, okΔ6) = compiler.IntForScalarNode(v14);
            if (okΔ6) {
                x.MinItems = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minItems: %s"u8, compiler.Display(v14));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v15 = compiler.MapValueForKey(m, "uniqueItems");
        if (v15 != nil) {
            (x.UniqueItems, ok) = compiler.BoolForScalarNode(v15);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for uniqueItems: %s"u8, compiler.Display(v15));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v16 = compiler.MapValueForKey(m, "enum");
        if (v16 != nil) {
            x.Enum = new slice<ж<Any>>(0);
            var (a, okΔ7) = compiler.SequenceNodeForNode(v16);
            if (okΔ7) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewAny(item, compiler.NewContext("enum", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Enum = append(x.Enum, y);
                }
            }
        }
        var v17 = compiler.MapValueForKey(m, "multipleOf");
        if (v17 != nil) {
            var (v, okΔ8) = compiler.FloatForScalarNode(v17);
            if (okΔ8) {
                x.MultipleOf = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for multipleOf: %s"u8, compiler.Display(v17));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v18 = compiler.MapValueForKey(m, "description");
        if (v18 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v18);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v18));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.VendorExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ9) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ9) {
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<HeaderParameterSubSchema>, error) NewHeaderParameterSubSchema(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new HeaderParameterSubSchema());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["collectionFormat", "default", "description", "enum", "exclusiveMaximum", "exclusiveMinimum", "format", "in", "items", "maxItems", "maxLength", "maximum", "minItems", "minLength", "minimum", "multipleOf", "name", "pattern", "required", "type", "uniqueItems"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "required");
        if (v1 != nil) {
            (x.Required, ok) = compiler.BoolForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for required: %s"u8, compiler.Display(v1));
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
            if (ok && !compiler.StringArrayContainsValue(["header"], x.In)) {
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
        var v4 = compiler.MapValueForKey(m, "name");
        if (v4 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v5 = compiler.MapValueForKey(m, "type");
        if (v5 != nil) {
            (x.Type, ok) = compiler.StringForScalarNode(v5);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v5));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (ok && !compiler.StringArrayContainsValue(["string", "number", "boolean", "integer", "array"], x.Type)) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v5));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v6 = compiler.MapValueForKey(m, "format");
        if (v6 != nil) {
            (x.Format, ok) = compiler.StringForScalarNode(v6);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for format: %s"u8, compiler.Display(v6));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v7 = compiler.MapValueForKey(m, "items");
        if (v7 != nil) {
            error err = default;
            (x.Items, err) = NewPrimitivesItems(v7, compiler.NewContext("items", v7, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v8 = compiler.MapValueForKey(m, "collectionFormat");
        if (v8 != nil) {
            (x.CollectionFormat, ok) = compiler.StringForScalarNode(v8);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for collectionFormat: %s"u8, compiler.Display(v8));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (ok && !compiler.StringArrayContainsValue(["csv", "ssv", "tsv", "pipes"], x.CollectionFormat)) {
                @string message = fmt.Sprintf("has unexpected value for collectionFormat: %s"u8, compiler.Display(v8));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v9 = compiler.MapValueForKey(m, "default");
        if (v9 != nil) {
            error err = default;
            (x.Default, err) = NewAny(v9, compiler.NewContext("default", v9, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v10 = compiler.MapValueForKey(m, "maximum");
        if (v10 != nil) {
            var (v, okΔ1) = compiler.FloatForScalarNode(v10);
            if (okΔ1) {
                x.Maximum = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maximum: %s"u8, compiler.Display(v10));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v11 = compiler.MapValueForKey(m, "exclusiveMaximum");
        if (v11 != nil) {
            (x.ExclusiveMaximum, ok) = compiler.BoolForScalarNode(v11);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for exclusiveMaximum: %s"u8, compiler.Display(v11));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v12 = compiler.MapValueForKey(m, "minimum");
        if (v12 != nil) {
            var (v, okΔ2) = compiler.FloatForScalarNode(v12);
            if (okΔ2) {
                x.Minimum = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minimum: %s"u8, compiler.Display(v12));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v13 = compiler.MapValueForKey(m, "exclusiveMinimum");
        if (v13 != nil) {
            (x.ExclusiveMinimum, ok) = compiler.BoolForScalarNode(v13);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for exclusiveMinimum: %s"u8, compiler.Display(v13));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v14 = compiler.MapValueForKey(m, "maxLength");
        if (v14 != nil) {
            var (t, okΔ3) = compiler.IntForScalarNode(v14);
            if (okΔ3) {
                x.MaxLength = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maxLength: %s"u8, compiler.Display(v14));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v15 = compiler.MapValueForKey(m, "minLength");
        if (v15 != nil) {
            var (t, okΔ4) = compiler.IntForScalarNode(v15);
            if (okΔ4) {
                x.MinLength = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minLength: %s"u8, compiler.Display(v15));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v16 = compiler.MapValueForKey(m, "pattern");
        if (v16 != nil) {
            (x.Pattern, ok) = compiler.StringForScalarNode(v16);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for pattern: %s"u8, compiler.Display(v16));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v17 = compiler.MapValueForKey(m, "maxItems");
        if (v17 != nil) {
            var (t, okΔ5) = compiler.IntForScalarNode(v17);
            if (okΔ5) {
                x.MaxItems = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maxItems: %s"u8, compiler.Display(v17));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v18 = compiler.MapValueForKey(m, "minItems");
        if (v18 != nil) {
            var (t, okΔ6) = compiler.IntForScalarNode(v18);
            if (okΔ6) {
                x.MinItems = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minItems: %s"u8, compiler.Display(v18));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v19 = compiler.MapValueForKey(m, "uniqueItems");
        if (v19 != nil) {
            (x.UniqueItems, ok) = compiler.BoolForScalarNode(v19);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for uniqueItems: %s"u8, compiler.Display(v19));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v20 = compiler.MapValueForKey(m, "enum");
        if (v20 != nil) {
            x.Enum = new slice<ж<Any>>(0);
            var (a, okΔ7) = compiler.SequenceNodeForNode(v20);
            if (okΔ7) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewAny(item, compiler.NewContext("enum", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Enum = append(x.Enum, y);
                }
            }
        }
        var v21 = compiler.MapValueForKey(m, "multipleOf");
        if (v21 != nil) {
            var (v, okΔ8) = compiler.FloatForScalarNode(v21);
            if (okΔ8) {
                x.MultipleOf = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for multipleOf: %s"u8, compiler.Display(v21));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.VendorExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ9) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ9) {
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Headers>, error) NewHeaders(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Headers());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedHeader>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedHeader());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewHeader(v, compiler.NewContext(k, v, context));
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
        var allowedKeys = slice<@string>(["contact", "description", "license", "termsOfService", "title", "version"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
        var v2 = compiler.MapValueForKey(m, "version");
        if (v2 != nil) {
            (x.Version, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for version: %s"u8, compiler.Display(v2));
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
        var v4 = compiler.MapValueForKey(m, "termsOfService");
        if (v4 != nil) {
            (x.TermsOfService, ok) = compiler.StringForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for termsOfService: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v5 = compiler.MapValueForKey(m, "contact");
        if (v5 != nil) {
            error err = default;
            (x.Contact, err) = NewContact(v5, compiler.NewContext("contact", v5, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v6 = compiler.MapValueForKey(m, "license");
        if (v6 != nil) {
            error err = default;
            (x.License, err) = NewLicense(v6, compiler.NewContext("license", v6, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.VendorExtension = new slice<ж<NamedAny>>(0);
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
                    x.VendorExtension = append(x.VendorExtension, pair);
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
        x.Schema = new slice<ж<Schema>>(0);
        var (y, err) = NewSchema(m, compiler.NewContext("<array>", m, context));
        if (err != nil) {
            return (default, err);
        }
        x.Schema = append(x.Schema, y);
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<JsonReference>, error) NewJsonReference(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new JsonReference());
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
        var v2 = compiler.MapValueForKey(m, "description");
        if (v2 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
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
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
        x.VendorExtension = new slice<ж<NamedAny>>(0);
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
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

public static (ж<NamedHeader>, error) NewNamedHeader(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedHeader());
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
            (x.Value.Value, err) = NewHeader(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedParameter>, error) NewNamedParameter(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedParameter());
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
            (x.Value.Value, err) = NewParameter(v2, compiler.NewContext("value", v2, context));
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

public static (ж<NamedResponse>, error) NewNamedResponse(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedResponse());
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
            (x.Value.Value, err) = NewResponse(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedResponseValue>, error) NewNamedResponseValue(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedResponseValue());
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
            (x.Value.Value, err) = NewResponseValue(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedSchema>, error) NewNamedSchema(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedSchema());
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
            (x.Value.Value, err) = NewSchema(v2, compiler.NewContext("value", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<NamedSecurityDefinitionsItem>, error) NewNamedSecurityDefinitionsItem(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NamedSecurityDefinitionsItem());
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
            (x.Value.Value, err) = NewSecurityDefinitionsItem(v2, compiler.NewContext("value", v2, context));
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

public static (ж<NonBodyParameter>, error) NewNonBodyParameter(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new NonBodyParameter());
    var matched = false;
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["in", "name", "type"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        {
            var (t, matchingError) = NewHeaderParameterSubSchema(m, compiler.NewContext("headerParameterSubSchema", m, context));
            if (matchingError == nil) {
                x.Oneof = new NonBodyParameter_HeaderParameterSubSchemaжisNonBodyParameter_Oneof(Ꮡ(new NonBodyParameter_HeaderParameterSubSchema(HeaderParameterSubSchema: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
        {
            var (t, matchingError) = NewFormDataParameterSubSchema(m, compiler.NewContext("formDataParameterSubSchema", m, context));
            if (matchingError == nil) {
                x.Oneof = new NonBodyParameter_FormDataParameterSubSchemaжisNonBodyParameter_Oneof(Ꮡ(new NonBodyParameter_FormDataParameterSubSchema(FormDataParameterSubSchema: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
        {
            var (t, matchingError) = NewQueryParameterSubSchema(m, compiler.NewContext("queryParameterSubSchema", m, context));
            if (matchingError == nil) {
                x.Oneof = new NonBodyParameter_QueryParameterSubSchemaжisNonBodyParameter_Oneof(Ꮡ(new NonBodyParameter_QueryParameterSubSchema(QueryParameterSubSchema: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
        {
            var (t, matchingError) = NewPathParameterSubSchema(m, compiler.NewContext("pathParameterSubSchema", m, context));
            if (matchingError == nil) {
                x.Oneof = new NonBodyParameter_PathParameterSubSchemaжisNonBodyParameter_Oneof(Ꮡ(new NonBodyParameter_PathParameterSubSchema(PathParameterSubSchema: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    if (matched) {
        errors = new slice<error>(0);
    } else {
        @string message = "contains an invalid NonBodyParameter";
        var err = compiler.NewError(context, message);
        errors = [new compiler.Errorжerror(err)];
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Oauth2AccessCodeSecurity>, error) NewOauth2AccessCodeSecurity(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Oauth2AccessCodeSecurity());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["authorizationUrl", "flow", "tokenUrl", "type"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["authorizationUrl", "description", "flow", "scopes", "tokenUrl", "type"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
            if (ok && !compiler.StringArrayContainsValue(["oauth2"], x.Type)) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "flow");
        if (v2 != nil) {
            (x.Flow, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for flow: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (ok && !compiler.StringArrayContainsValue(["accessCode"], x.Flow)) {
                @string message = fmt.Sprintf("has unexpected value for flow: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "scopes");
        if (v3 != nil) {
            error err = default;
            (x.Scopes, err) = NewOauth2Scopes(v3, compiler.NewContext("scopes", v3, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v4 = compiler.MapValueForKey(m, "authorizationUrl");
        if (v4 != nil) {
            (x.AuthorizationUrl, ok) = compiler.StringForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for authorizationUrl: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v5 = compiler.MapValueForKey(m, "tokenUrl");
        if (v5 != nil) {
            (x.TokenUrl, ok) = compiler.StringForScalarNode(v5);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for tokenUrl: %s"u8, compiler.Display(v5));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v6 = compiler.MapValueForKey(m, "description");
        if (v6 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v6);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v6));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.VendorExtension = new slice<ж<NamedAny>>(0);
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Oauth2ApplicationSecurity>, error) NewOauth2ApplicationSecurity(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Oauth2ApplicationSecurity());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["flow", "tokenUrl", "type"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["description", "flow", "scopes", "tokenUrl", "type"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
            if (ok && !compiler.StringArrayContainsValue(["oauth2"], x.Type)) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "flow");
        if (v2 != nil) {
            (x.Flow, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for flow: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (ok && !compiler.StringArrayContainsValue(["application"], x.Flow)) {
                @string message = fmt.Sprintf("has unexpected value for flow: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "scopes");
        if (v3 != nil) {
            error err = default;
            (x.Scopes, err) = NewOauth2Scopes(v3, compiler.NewContext("scopes", v3, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v4 = compiler.MapValueForKey(m, "tokenUrl");
        if (v4 != nil) {
            (x.TokenUrl, ok) = compiler.StringForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for tokenUrl: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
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
        x.VendorExtension = new slice<ж<NamedAny>>(0);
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Oauth2ImplicitSecurity>, error) NewOauth2ImplicitSecurity(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Oauth2ImplicitSecurity());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["authorizationUrl", "flow", "type"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["authorizationUrl", "description", "flow", "scopes", "type"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
            if (ok && !compiler.StringArrayContainsValue(["oauth2"], x.Type)) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "flow");
        if (v2 != nil) {
            (x.Flow, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for flow: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (ok && !compiler.StringArrayContainsValue(["implicit"], x.Flow)) {
                @string message = fmt.Sprintf("has unexpected value for flow: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "scopes");
        if (v3 != nil) {
            error err = default;
            (x.Scopes, err) = NewOauth2Scopes(v3, compiler.NewContext("scopes", v3, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v4 = compiler.MapValueForKey(m, "authorizationUrl");
        if (v4 != nil) {
            (x.AuthorizationUrl, ok) = compiler.StringForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for authorizationUrl: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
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
        x.VendorExtension = new slice<ж<NamedAny>>(0);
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Oauth2PasswordSecurity>, error) NewOauth2PasswordSecurity(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Oauth2PasswordSecurity());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["flow", "tokenUrl", "type"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["description", "flow", "scopes", "tokenUrl", "type"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
            if (ok && !compiler.StringArrayContainsValue(["oauth2"], x.Type)) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "flow");
        if (v2 != nil) {
            (x.Flow, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for flow: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (ok && !compiler.StringArrayContainsValue(["password"], x.Flow)) {
                @string message = fmt.Sprintf("has unexpected value for flow: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "scopes");
        if (v3 != nil) {
            error err = default;
            (x.Scopes, err) = NewOauth2Scopes(v3, compiler.NewContext("scopes", v3, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v4 = compiler.MapValueForKey(m, "tokenUrl");
        if (v4 != nil) {
            (x.TokenUrl, ok) = compiler.StringForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for tokenUrl: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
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
        x.VendorExtension = new slice<ж<NamedAny>>(0);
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Oauth2Scopes>, error) NewOauth2Scopes(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Oauth2Scopes());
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
        var allowedKeys = slice<@string>(["consumes", "deprecated", "description", "externalDocs", "operationId", "parameters", "produces", "responses", "schemes", "security", "summary", "tags"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
        var v6 = compiler.MapValueForKey(m, "produces");
        if (v6 != nil) {
            var (v, okΔ2) = compiler.SequenceNodeForNode(v6);
            if (okΔ2) {
                x.Produces = compiler.StringArrayForSequenceNode(v);
            } else {
                @string message = fmt.Sprintf("has unexpected value for produces: %s"u8, compiler.Display(v6));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v7 = compiler.MapValueForKey(m, "consumes");
        if (v7 != nil) {
            var (v, okΔ3) = compiler.SequenceNodeForNode(v7);
            if (okΔ3) {
                x.Consumes = compiler.StringArrayForSequenceNode(v);
            } else {
                @string message = fmt.Sprintf("has unexpected value for consumes: %s"u8, compiler.Display(v7));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v8 = compiler.MapValueForKey(m, "parameters");
        if (v8 != nil) {
            x.Parameters = new slice<ж<ParametersItem>>(0);
            var (a, okΔ4) = compiler.SequenceNodeForNode(v8);
            if (okΔ4) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewParametersItem(item, compiler.NewContext("parameters", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Parameters = append(x.Parameters, y);
                }
            }
        }
        var v9 = compiler.MapValueForKey(m, "responses");
        if (v9 != nil) {
            error err = default;
            (x.Responses, err) = NewResponses(v9, compiler.NewContext("responses", v9, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v10 = compiler.MapValueForKey(m, "schemes");
        if (v10 != nil) {
            var (v, okΔ5) = compiler.SequenceNodeForNode(v10);
            if (okΔ5) {
                x.Schemes = compiler.StringArrayForSequenceNode(v);
            } else {
                @string message = fmt.Sprintf("has unexpected value for schemes: %s"u8, compiler.Display(v10));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (okΔ5 && !compiler.StringArrayContainsValues(["http", "https", "ws", "wss"], x.Schemes)) {
                @string message = fmt.Sprintf("has unexpected value for schemes: %s"u8, compiler.Display(v10));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v11 = compiler.MapValueForKey(m, "deprecated");
        if (v11 != nil) {
            (x.Deprecated, ok) = compiler.BoolForScalarNode(v11);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for deprecated: %s"u8, compiler.Display(v11));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v12 = compiler.MapValueForKey(m, "security");
        if (v12 != nil) {
            x.Security = new slice<ж<SecurityRequirement>>(0);
            var (a, okΔ6) = compiler.SequenceNodeForNode(v12);
            if (okΔ6) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewSecurityRequirement(item, compiler.NewContext("security", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Security = append(x.Security, y);
                }
            }
        }
        x.VendorExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ7) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ7) {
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<Parameter>, error) NewParameter(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Parameter());
    var matched = false;
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewBodyParameter(m, compiler.NewContext("bodyParameter", m, context));
            if (matchingError == nil) {
                x.Oneof = new Parameter_BodyParameterжisParameter_Oneof(Ꮡ(new Parameter_BodyParameter(BodyParameter: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewNonBodyParameter(m, compiler.NewContext("nonBodyParameter", m, context));
            if (matchingError == nil) {
                x.Oneof = new Parameter_NonBodyParameterжisParameter_Oneof(Ꮡ(new Parameter_NonBodyParameter(NonBodyParameter: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    if (matched) {
        errors = new slice<error>(0);
    } else {
        @string message = "contains an invalid Parameter";
        var err = compiler.NewError(context, message);
        errors = [new compiler.Errorжerror(err)];
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<ParameterDefinitions>, error) NewParameterDefinitions(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new ParameterDefinitions());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedParameter>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedParameter());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewParameter(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<ParametersItem>, error) NewParametersItem(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new ParametersItem());
    var matched = false;
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewParameter(m, compiler.NewContext("parameter", m, context));
            if (matchingError == nil) {
                x.Oneof = new ParametersItem_ParameterжisParametersItem_Oneof(Ꮡ(new ParametersItem_Parameter(Parameter: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewJsonReference(m, compiler.NewContext("jsonReference", m, context));
            if (matchingError == nil) {
                x.Oneof = new ParametersItem_JsonReferenceжisParametersItem_Oneof(Ꮡ(new ParametersItem_JsonReference(JsonReference: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    if (matched) {
        errors = new slice<error>(0);
    } else {
        @string message = "contains an invalid ParametersItem";
        var err = compiler.NewError(context, message);
        errors = [new compiler.Errorжerror(err)];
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
        var allowedKeys = slice<@string>(["$ref", "delete", "get", "head", "options", "parameters", "patch", "post", "put"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
        var v2 = compiler.MapValueForKey(m, "get");
        if (v2 != nil) {
            error err = default;
            (x.Get, err) = NewOperation(v2, compiler.NewContext("get", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v3 = compiler.MapValueForKey(m, "put");
        if (v3 != nil) {
            error err = default;
            (x.Put, err) = NewOperation(v3, compiler.NewContext("put", v3, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v4 = compiler.MapValueForKey(m, "post");
        if (v4 != nil) {
            error err = default;
            (x.Post, err) = NewOperation(v4, compiler.NewContext("post", v4, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v5 = compiler.MapValueForKey(m, "delete");
        if (v5 != nil) {
            error err = default;
            (x.Delete, err) = NewOperation(v5, compiler.NewContext("delete", v5, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v6 = compiler.MapValueForKey(m, "options");
        if (v6 != nil) {
            error err = default;
            (x.Options, err) = NewOperation(v6, compiler.NewContext("options", v6, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v7 = compiler.MapValueForKey(m, "head");
        if (v7 != nil) {
            error err = default;
            (x.Head, err) = NewOperation(v7, compiler.NewContext("head", v7, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v8 = compiler.MapValueForKey(m, "patch");
        if (v8 != nil) {
            error err = default;
            (x.Patch, err) = NewOperation(v8, compiler.NewContext("patch", v8, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v9 = compiler.MapValueForKey(m, "parameters");
        if (v9 != nil) {
            x.Parameters = new slice<ж<ParametersItem>>(0);
            var (a, okΔ1) = compiler.SequenceNodeForNode(v9);
            if (okΔ1) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewParametersItem(item, compiler.NewContext("parameters", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Parameters = append(x.Parameters, y);
                }
            }
        }
        x.VendorExtension = new slice<ж<NamedAny>>(0);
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<PathParameterSubSchema>, error) NewPathParameterSubSchema(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new PathParameterSubSchema());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var requiredKeys = slice<@string>(["required"]);
        var missingKeys = compiler.MissingKeysInMap(m, requiredKeys);
        if (len(missingKeys) > 0) {
            @string message = fmt.Sprintf("is missing required %s: %+v"u8, compiler.PluralProperties(len(missingKeys)), strings.Join(missingKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var allowedKeys = slice<@string>(["collectionFormat", "default", "description", "enum", "exclusiveMaximum", "exclusiveMinimum", "format", "in", "items", "maxItems", "maxLength", "maximum", "minItems", "minLength", "minimum", "multipleOf", "name", "pattern", "required", "type", "uniqueItems"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "required");
        if (v1 != nil) {
            (x.Required, ok) = compiler.BoolForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for required: %s"u8, compiler.Display(v1));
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
            if (ok && !compiler.StringArrayContainsValue(["path"], x.In)) {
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
        var v4 = compiler.MapValueForKey(m, "name");
        if (v4 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v5 = compiler.MapValueForKey(m, "type");
        if (v5 != nil) {
            (x.Type, ok) = compiler.StringForScalarNode(v5);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v5));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (ok && !compiler.StringArrayContainsValue(["string", "number", "boolean", "integer", "array"], x.Type)) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v5));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v6 = compiler.MapValueForKey(m, "format");
        if (v6 != nil) {
            (x.Format, ok) = compiler.StringForScalarNode(v6);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for format: %s"u8, compiler.Display(v6));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v7 = compiler.MapValueForKey(m, "items");
        if (v7 != nil) {
            error err = default;
            (x.Items, err) = NewPrimitivesItems(v7, compiler.NewContext("items", v7, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v8 = compiler.MapValueForKey(m, "collectionFormat");
        if (v8 != nil) {
            (x.CollectionFormat, ok) = compiler.StringForScalarNode(v8);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for collectionFormat: %s"u8, compiler.Display(v8));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (ok && !compiler.StringArrayContainsValue(["csv", "ssv", "tsv", "pipes"], x.CollectionFormat)) {
                @string message = fmt.Sprintf("has unexpected value for collectionFormat: %s"u8, compiler.Display(v8));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v9 = compiler.MapValueForKey(m, "default");
        if (v9 != nil) {
            error err = default;
            (x.Default, err) = NewAny(v9, compiler.NewContext("default", v9, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v10 = compiler.MapValueForKey(m, "maximum");
        if (v10 != nil) {
            var (v, okΔ1) = compiler.FloatForScalarNode(v10);
            if (okΔ1) {
                x.Maximum = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maximum: %s"u8, compiler.Display(v10));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v11 = compiler.MapValueForKey(m, "exclusiveMaximum");
        if (v11 != nil) {
            (x.ExclusiveMaximum, ok) = compiler.BoolForScalarNode(v11);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for exclusiveMaximum: %s"u8, compiler.Display(v11));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v12 = compiler.MapValueForKey(m, "minimum");
        if (v12 != nil) {
            var (v, okΔ2) = compiler.FloatForScalarNode(v12);
            if (okΔ2) {
                x.Minimum = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minimum: %s"u8, compiler.Display(v12));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v13 = compiler.MapValueForKey(m, "exclusiveMinimum");
        if (v13 != nil) {
            (x.ExclusiveMinimum, ok) = compiler.BoolForScalarNode(v13);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for exclusiveMinimum: %s"u8, compiler.Display(v13));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v14 = compiler.MapValueForKey(m, "maxLength");
        if (v14 != nil) {
            var (t, okΔ3) = compiler.IntForScalarNode(v14);
            if (okΔ3) {
                x.MaxLength = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maxLength: %s"u8, compiler.Display(v14));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v15 = compiler.MapValueForKey(m, "minLength");
        if (v15 != nil) {
            var (t, okΔ4) = compiler.IntForScalarNode(v15);
            if (okΔ4) {
                x.MinLength = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minLength: %s"u8, compiler.Display(v15));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v16 = compiler.MapValueForKey(m, "pattern");
        if (v16 != nil) {
            (x.Pattern, ok) = compiler.StringForScalarNode(v16);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for pattern: %s"u8, compiler.Display(v16));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v17 = compiler.MapValueForKey(m, "maxItems");
        if (v17 != nil) {
            var (t, okΔ5) = compiler.IntForScalarNode(v17);
            if (okΔ5) {
                x.MaxItems = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maxItems: %s"u8, compiler.Display(v17));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v18 = compiler.MapValueForKey(m, "minItems");
        if (v18 != nil) {
            var (t, okΔ6) = compiler.IntForScalarNode(v18);
            if (okΔ6) {
                x.MinItems = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minItems: %s"u8, compiler.Display(v18));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v19 = compiler.MapValueForKey(m, "uniqueItems");
        if (v19 != nil) {
            (x.UniqueItems, ok) = compiler.BoolForScalarNode(v19);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for uniqueItems: %s"u8, compiler.Display(v19));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v20 = compiler.MapValueForKey(m, "enum");
        if (v20 != nil) {
            x.Enum = new slice<ж<Any>>(0);
            var (a, okΔ7) = compiler.SequenceNodeForNode(v20);
            if (okΔ7) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewAny(item, compiler.NewContext("enum", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Enum = append(x.Enum, y);
                }
            }
        }
        var v21 = compiler.MapValueForKey(m, "multipleOf");
        if (v21 != nil) {
            var (v, okΔ8) = compiler.FloatForScalarNode(v21);
            if (okΔ8) {
                x.MultipleOf = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for multipleOf: %s"u8, compiler.Display(v21));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.VendorExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ9) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ9) {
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
                    x.VendorExtension = append(x.VendorExtension, pair);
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
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0, pattern1]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        x.VendorExtension = new slice<ж<NamedAny>>(0);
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
        x.Path = new slice<ж<NamedPathItem>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ2) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ2) {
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
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<PrimitivesItems>, error) NewPrimitivesItems(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new PrimitivesItems());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["collectionFormat", "default", "enum", "exclusiveMaximum", "exclusiveMinimum", "format", "items", "maxItems", "maxLength", "maximum", "minItems", "minLength", "minimum", "multipleOf", "pattern", "type", "uniqueItems"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
            if (ok && !compiler.StringArrayContainsValue(["string", "number", "integer", "boolean", "array"], x.Type)) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v1));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v2 = compiler.MapValueForKey(m, "format");
        if (v2 != nil) {
            (x.Format, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for format: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "items");
        if (v3 != nil) {
            error err = default;
            (x.Items, err) = NewPrimitivesItems(v3, compiler.NewContext("items", v3, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v4 = compiler.MapValueForKey(m, "collectionFormat");
        if (v4 != nil) {
            (x.CollectionFormat, ok) = compiler.StringForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for collectionFormat: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (ok && !compiler.StringArrayContainsValue(["csv", "ssv", "tsv", "pipes"], x.CollectionFormat)) {
                @string message = fmt.Sprintf("has unexpected value for collectionFormat: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v5 = compiler.MapValueForKey(m, "default");
        if (v5 != nil) {
            error err = default;
            (x.Default, err) = NewAny(v5, compiler.NewContext("default", v5, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v6 = compiler.MapValueForKey(m, "maximum");
        if (v6 != nil) {
            var (v, okΔ1) = compiler.FloatForScalarNode(v6);
            if (okΔ1) {
                x.Maximum = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maximum: %s"u8, compiler.Display(v6));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v7 = compiler.MapValueForKey(m, "exclusiveMaximum");
        if (v7 != nil) {
            (x.ExclusiveMaximum, ok) = compiler.BoolForScalarNode(v7);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for exclusiveMaximum: %s"u8, compiler.Display(v7));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v8 = compiler.MapValueForKey(m, "minimum");
        if (v8 != nil) {
            var (v, okΔ2) = compiler.FloatForScalarNode(v8);
            if (okΔ2) {
                x.Minimum = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minimum: %s"u8, compiler.Display(v8));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v9 = compiler.MapValueForKey(m, "exclusiveMinimum");
        if (v9 != nil) {
            (x.ExclusiveMinimum, ok) = compiler.BoolForScalarNode(v9);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for exclusiveMinimum: %s"u8, compiler.Display(v9));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v10 = compiler.MapValueForKey(m, "maxLength");
        if (v10 != nil) {
            var (t, okΔ3) = compiler.IntForScalarNode(v10);
            if (okΔ3) {
                x.MaxLength = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maxLength: %s"u8, compiler.Display(v10));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v11 = compiler.MapValueForKey(m, "minLength");
        if (v11 != nil) {
            var (t, okΔ4) = compiler.IntForScalarNode(v11);
            if (okΔ4) {
                x.MinLength = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minLength: %s"u8, compiler.Display(v11));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v12 = compiler.MapValueForKey(m, "pattern");
        if (v12 != nil) {
            (x.Pattern, ok) = compiler.StringForScalarNode(v12);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for pattern: %s"u8, compiler.Display(v12));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v13 = compiler.MapValueForKey(m, "maxItems");
        if (v13 != nil) {
            var (t, okΔ5) = compiler.IntForScalarNode(v13);
            if (okΔ5) {
                x.MaxItems = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maxItems: %s"u8, compiler.Display(v13));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v14 = compiler.MapValueForKey(m, "minItems");
        if (v14 != nil) {
            var (t, okΔ6) = compiler.IntForScalarNode(v14);
            if (okΔ6) {
                x.MinItems = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minItems: %s"u8, compiler.Display(v14));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v15 = compiler.MapValueForKey(m, "uniqueItems");
        if (v15 != nil) {
            (x.UniqueItems, ok) = compiler.BoolForScalarNode(v15);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for uniqueItems: %s"u8, compiler.Display(v15));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v16 = compiler.MapValueForKey(m, "enum");
        if (v16 != nil) {
            x.Enum = new slice<ж<Any>>(0);
            var (a, okΔ7) = compiler.SequenceNodeForNode(v16);
            if (okΔ7) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewAny(item, compiler.NewContext("enum", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Enum = append(x.Enum, y);
                }
            }
        }
        var v17 = compiler.MapValueForKey(m, "multipleOf");
        if (v17 != nil) {
            var (v, okΔ8) = compiler.FloatForScalarNode(v17);
            if (okΔ8) {
                x.MultipleOf = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for multipleOf: %s"u8, compiler.Display(v17));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.VendorExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ9) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ9) {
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
                    x.VendorExtension = append(x.VendorExtension, pair);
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
        x.AdditionalProperties = new slice<ж<NamedSchema>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedSchema());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewSchema(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<QueryParameterSubSchema>, error) NewQueryParameterSubSchema(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new QueryParameterSubSchema());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["allowEmptyValue", "collectionFormat", "default", "description", "enum", "exclusiveMaximum", "exclusiveMinimum", "format", "in", "items", "maxItems", "maxLength", "maximum", "minItems", "minLength", "minimum", "multipleOf", "name", "pattern", "required", "type", "uniqueItems"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        var v1 = compiler.MapValueForKey(m, "required");
        if (v1 != nil) {
            (x.Required, ok) = compiler.BoolForScalarNode(v1);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for required: %s"u8, compiler.Display(v1));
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
            if (ok && !compiler.StringArrayContainsValue(["query"], x.In)) {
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
        var v4 = compiler.MapValueForKey(m, "name");
        if (v4 != nil) {
            (x.Name, ok) = compiler.StringForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for name: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v5 = compiler.MapValueForKey(m, "allowEmptyValue");
        if (v5 != nil) {
            (x.AllowEmptyValue, ok) = compiler.BoolForScalarNode(v5);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for allowEmptyValue: %s"u8, compiler.Display(v5));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v6 = compiler.MapValueForKey(m, "type");
        if (v6 != nil) {
            (x.Type, ok) = compiler.StringForScalarNode(v6);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v6));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (ok && !compiler.StringArrayContainsValue(["string", "number", "boolean", "integer", "array"], x.Type)) {
                @string message = fmt.Sprintf("has unexpected value for type: %s"u8, compiler.Display(v6));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v7 = compiler.MapValueForKey(m, "format");
        if (v7 != nil) {
            (x.Format, ok) = compiler.StringForScalarNode(v7);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for format: %s"u8, compiler.Display(v7));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v8 = compiler.MapValueForKey(m, "items");
        if (v8 != nil) {
            error err = default;
            (x.Items, err) = NewPrimitivesItems(v8, compiler.NewContext("items", v8, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v9 = compiler.MapValueForKey(m, "collectionFormat");
        if (v9 != nil) {
            (x.CollectionFormat, ok) = compiler.StringForScalarNode(v9);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for collectionFormat: %s"u8, compiler.Display(v9));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
            if (ok && !compiler.StringArrayContainsValue(["csv", "ssv", "tsv", "pipes", "multi"], x.CollectionFormat)) {
                @string message = fmt.Sprintf("has unexpected value for collectionFormat: %s"u8, compiler.Display(v9));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v10 = compiler.MapValueForKey(m, "default");
        if (v10 != nil) {
            error err = default;
            (x.Default, err) = NewAny(v10, compiler.NewContext("default", v10, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v11 = compiler.MapValueForKey(m, "maximum");
        if (v11 != nil) {
            var (v, okΔ1) = compiler.FloatForScalarNode(v11);
            if (okΔ1) {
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
            var (v, okΔ2) = compiler.FloatForScalarNode(v13);
            if (okΔ2) {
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
            var (t, okΔ3) = compiler.IntForScalarNode(v15);
            if (okΔ3) {
                x.MaxLength = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maxLength: %s"u8, compiler.Display(v15));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v16 = compiler.MapValueForKey(m, "minLength");
        if (v16 != nil) {
            var (t, okΔ4) = compiler.IntForScalarNode(v16);
            if (okΔ4) {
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
            var (t, okΔ5) = compiler.IntForScalarNode(v18);
            if (okΔ5) {
                x.MaxItems = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maxItems: %s"u8, compiler.Display(v18));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v19 = compiler.MapValueForKey(m, "minItems");
        if (v19 != nil) {
            var (t, okΔ6) = compiler.IntForScalarNode(v19);
            if (okΔ6) {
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
        var v21 = compiler.MapValueForKey(m, "enum");
        if (v21 != nil) {
            x.Enum = new slice<ж<Any>>(0);
            var (a, okΔ7) = compiler.SequenceNodeForNode(v21);
            if (okΔ7) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewAny(item, compiler.NewContext("enum", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.Enum = append(x.Enum, y);
                }
            }
        }
        var v22 = compiler.MapValueForKey(m, "multipleOf");
        if (v22 != nil) {
            var (v, okΔ8) = compiler.FloatForScalarNode(v22);
            if (okΔ8) {
                x.MultipleOf = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for multipleOf: %s"u8, compiler.Display(v22));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        x.VendorExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ9) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ9) {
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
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
        var allowedKeys = slice<@string>(["description", "examples", "headers", "schema"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
        var v2 = compiler.MapValueForKey(m, "schema");
        if (v2 != nil) {
            error err = default;
            (x.Schema, err) = NewSchemaItem(v2, compiler.NewContext("schema", v2, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v3 = compiler.MapValueForKey(m, "headers");
        if (v3 != nil) {
            error err = default;
            (x.Headers, err) = NewHeaders(v3, compiler.NewContext("headers", v3, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v4 = compiler.MapValueForKey(m, "examples");
        if (v4 != nil) {
            error err = default;
            (x.Examples, err) = NewExamples(v4, compiler.NewContext("examples", v4, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.VendorExtension = new slice<ж<NamedAny>>(0);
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<ResponseDefinitions>, error) NewResponseDefinitions(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new ResponseDefinitions());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedResponse>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedResponse());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewResponse(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<ResponseValue>, error) NewResponseValue(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new ResponseValue());
    var matched = false;
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewResponse(m, compiler.NewContext("response", m, context));
            if (matchingError == nil) {
                x.Oneof = new ResponseValue_ResponseжisResponseValue_Oneof(Ꮡ(new ResponseValue_Response(Response: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewJsonReference(m, compiler.NewContext("jsonReference", m, context));
            if (matchingError == nil) {
                x.Oneof = new ResponseValue_JsonReferenceжisResponseValue_Oneof(Ꮡ(new ResponseValue_JsonReference(JsonReference: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    if (matched) {
        errors = new slice<error>(0);
    } else {
        @string message = "contains an invalid ResponseValue";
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
        var allowedKeys = slice<@string>([]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern2, pattern0]);
        var invalidKeys = compiler.InvalidKeysInMap(m, allowedKeys, allowedPatterns);
        if (len(invalidKeys) > 0) {
            @string message = fmt.Sprintf("has invalid %s: %+v"u8, compiler.PluralProperties(len(invalidKeys)), strings.Join(invalidKeys, ", "));
            errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        }
        x.ResponseCode = new slice<ж<NamedResponseValue>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                if (pattern2.MatchString(k)) {
                    var pair = Ꮡ(new NamedResponseValue());
                    pair.Name = k;
                    error err = default;
                    (pair.Value.Value, err) = NewResponseValue(v, compiler.NewContext(k, v, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.ResponseCode = append(x.ResponseCode, pair);
                }
            }
        }
        x.VendorExtension = new slice<ж<NamedAny>>(0);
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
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
        var allowedKeys = slice<@string>(["$ref", "additionalProperties", "allOf", "default", "description", "discriminator", "enum", "example", "exclusiveMaximum", "exclusiveMinimum", "externalDocs", "format", "items", "maxItems", "maxLength", "maxProperties", "maximum", "minItems", "minLength", "minProperties", "minimum", "multipleOf", "pattern", "properties", "readOnly", "required", "title", "type", "uniqueItems", "xml"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
        var v2 = compiler.MapValueForKey(m, "format");
        if (v2 != nil) {
            (x.Format, ok) = compiler.StringForScalarNode(v2);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for format: %s"u8, compiler.Display(v2));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v3 = compiler.MapValueForKey(m, "title");
        if (v3 != nil) {
            (x.Title, ok) = compiler.StringForScalarNode(v3);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for title: %s"u8, compiler.Display(v3));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v4 = compiler.MapValueForKey(m, "description");
        if (v4 != nil) {
            (x.Description, ok) = compiler.StringForScalarNode(v4);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for description: %s"u8, compiler.Display(v4));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v5 = compiler.MapValueForKey(m, "default");
        if (v5 != nil) {
            error err = default;
            (x.Default, err) = NewAny(v5, compiler.NewContext("default", v5, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v6 = compiler.MapValueForKey(m, "multipleOf");
        if (v6 != nil) {
            var (v, okΔ1) = compiler.FloatForScalarNode(v6);
            if (okΔ1) {
                x.MultipleOf = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for multipleOf: %s"u8, compiler.Display(v6));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v7 = compiler.MapValueForKey(m, "maximum");
        if (v7 != nil) {
            var (v, okΔ2) = compiler.FloatForScalarNode(v7);
            if (okΔ2) {
                x.Maximum = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maximum: %s"u8, compiler.Display(v7));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v8 = compiler.MapValueForKey(m, "exclusiveMaximum");
        if (v8 != nil) {
            (x.ExclusiveMaximum, ok) = compiler.BoolForScalarNode(v8);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for exclusiveMaximum: %s"u8, compiler.Display(v8));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v9 = compiler.MapValueForKey(m, "minimum");
        if (v9 != nil) {
            var (v, okΔ3) = compiler.FloatForScalarNode(v9);
            if (okΔ3) {
                x.Minimum = v;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minimum: %s"u8, compiler.Display(v9));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v10 = compiler.MapValueForKey(m, "exclusiveMinimum");
        if (v10 != nil) {
            (x.ExclusiveMinimum, ok) = compiler.BoolForScalarNode(v10);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for exclusiveMinimum: %s"u8, compiler.Display(v10));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v11 = compiler.MapValueForKey(m, "maxLength");
        if (v11 != nil) {
            var (t, okΔ4) = compiler.IntForScalarNode(v11);
            if (okΔ4) {
                x.MaxLength = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maxLength: %s"u8, compiler.Display(v11));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v12 = compiler.MapValueForKey(m, "minLength");
        if (v12 != nil) {
            var (t, okΔ5) = compiler.IntForScalarNode(v12);
            if (okΔ5) {
                x.MinLength = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minLength: %s"u8, compiler.Display(v12));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v13 = compiler.MapValueForKey(m, "pattern");
        if (v13 != nil) {
            (x.Pattern, ok) = compiler.StringForScalarNode(v13);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for pattern: %s"u8, compiler.Display(v13));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v14 = compiler.MapValueForKey(m, "maxItems");
        if (v14 != nil) {
            var (t, okΔ6) = compiler.IntForScalarNode(v14);
            if (okΔ6) {
                x.MaxItems = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maxItems: %s"u8, compiler.Display(v14));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v15 = compiler.MapValueForKey(m, "minItems");
        if (v15 != nil) {
            var (t, okΔ7) = compiler.IntForScalarNode(v15);
            if (okΔ7) {
                x.MinItems = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minItems: %s"u8, compiler.Display(v15));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v16 = compiler.MapValueForKey(m, "uniqueItems");
        if (v16 != nil) {
            (x.UniqueItems, ok) = compiler.BoolForScalarNode(v16);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for uniqueItems: %s"u8, compiler.Display(v16));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v17 = compiler.MapValueForKey(m, "maxProperties");
        if (v17 != nil) {
            var (t, okΔ8) = compiler.IntForScalarNode(v17);
            if (okΔ8) {
                x.MaxProperties = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for maxProperties: %s"u8, compiler.Display(v17));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v18 = compiler.MapValueForKey(m, "minProperties");
        if (v18 != nil) {
            var (t, okΔ9) = compiler.IntForScalarNode(v18);
            if (okΔ9) {
                x.MinProperties = (int64)t;
            } else {
                @string message = fmt.Sprintf("has unexpected value for minProperties: %s"u8, compiler.Display(v18));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v19 = compiler.MapValueForKey(m, "required");
        if (v19 != nil) {
            var (v, okΔ10) = compiler.SequenceNodeForNode(v19);
            if (okΔ10) {
                x.Required = compiler.StringArrayForSequenceNode(v);
            } else {
                @string message = fmt.Sprintf("has unexpected value for required: %s"u8, compiler.Display(v19));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v20 = compiler.MapValueForKey(m, "enum");
        if (v20 != nil) {
            x.Enum = new slice<ж<Any>>(0);
            var (a, okΔ11) = compiler.SequenceNodeForNode(v20);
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
        var v21 = compiler.MapValueForKey(m, "additionalProperties");
        if (v21 != nil) {
            error err = default;
            (x.AdditionalProperties, err) = NewAdditionalPropertiesItem(v21, compiler.NewContext("additionalProperties", v21, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v22 = compiler.MapValueForKey(m, "type");
        if (v22 != nil) {
            error err = default;
            (x.Type, err) = NewTypeItem(v22, compiler.NewContext("type", v22, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v23 = compiler.MapValueForKey(m, "items");
        if (v23 != nil) {
            error err = default;
            (x.Items, err) = NewItemsItem(v23, compiler.NewContext("items", v23, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v24 = compiler.MapValueForKey(m, "allOf");
        if (v24 != nil) {
            x.AllOf = new slice<ж<Schema>>(0);
            var (a, okΔ12) = compiler.SequenceNodeForNode(v24);
            if (okΔ12) {
                foreach (var (_, item) in range(a.Content)) {
                    var (y, err) = NewSchema(item, compiler.NewContext("allOf", item, context));
                    if (err != nil) {
                        errors = append(errors, err);
                    }
                    x.AllOf = append(x.AllOf, y);
                }
            }
        }
        var v25 = compiler.MapValueForKey(m, "properties");
        if (v25 != nil) {
            error err = default;
            (x.Properties, err) = NewProperties(v25, compiler.NewContext("properties", v25, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v26 = compiler.MapValueForKey(m, "discriminator");
        if (v26 != nil) {
            (x.Discriminator, ok) = compiler.StringForScalarNode(v26);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for discriminator: %s"u8, compiler.Display(v26));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v27 = compiler.MapValueForKey(m, "readOnly");
        if (v27 != nil) {
            (x.ReadOnly, ok) = compiler.BoolForScalarNode(v27);
            if (!ok) {
                @string message = fmt.Sprintf("has unexpected value for readOnly: %s"u8, compiler.Display(v27));
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        var v28 = compiler.MapValueForKey(m, "xml");
        if (v28 != nil) {
            error err = default;
            (x.Xml, err) = NewXml(v28, compiler.NewContext("xml", v28, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v29 = compiler.MapValueForKey(m, "externalDocs");
        if (v29 != nil) {
            error err = default;
            (x.ExternalDocs, err) = NewExternalDocs(v29, compiler.NewContext("externalDocs", v29, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        var v30 = compiler.MapValueForKey(m, "example");
        if (v30 != nil) {
            error err = default;
            (x.Example, err) = NewAny(v30, compiler.NewContext("example", v30, context));
            if (err != nil) {
                errors = append(errors, err);
            }
        }
        x.VendorExtension = new slice<ж<NamedAny>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ13) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ13) {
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<SchemaItem>, error) NewSchemaItem(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new SchemaItem());
    var matched = false;
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewSchema(m, compiler.NewContext("schema", m, context));
            if (matchingError == nil) {
                x.Oneof = new SchemaItem_SchemaжisSchemaItem_Oneof(Ꮡ(new SchemaItem_Schema(Schema: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewFileSchema(m, compiler.NewContext("fileSchema", m, context));
            if (matchingError == nil) {
                x.Oneof = new SchemaItem_FileSchemaжisSchemaItem_Oneof(Ꮡ(new SchemaItem_FileSchema(FileSchema: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    if (matched) {
        errors = new slice<error>(0);
    } else {
        @string message = "contains an invalid SchemaItem";
        var err = compiler.NewError(context, message);
        errors = [new compiler.Errorжerror(err)];
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<SecurityDefinitions>, error) NewSecurityDefinitions(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new SecurityDefinitions());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        x.AdditionalProperties = new slice<ж<NamedSecurityDefinitionsItem>>(0);
        for (nint i = 0; i < len(m.Content); i += 2) {
            var (k, okΔ1) = compiler.StringForScalarNode(m.Content[i]);
            if (okΔ1) {
                var v = m.Content[i + 1];
                var pair = Ꮡ(new NamedSecurityDefinitionsItem());
                pair.Name = k;
                error err = default;
                (pair.Value.Value, err) = NewSecurityDefinitionsItem(v, compiler.NewContext(k, v, context));
                if (err != nil) {
                    errors = append(errors, err);
                }
                x.AdditionalProperties = append(x.AdditionalProperties, pair);
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<SecurityDefinitionsItem>, error) NewSecurityDefinitionsItem(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new SecurityDefinitionsItem());
    var matched = false;
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewBasicAuthenticationSecurity(m, compiler.NewContext("basicAuthenticationSecurity", m, context));
            if (matchingError == nil) {
                x.Oneof = new SecurityDefinitionsItem_BasicAuthenticationSecurityжisSecurityDefinitionsItem_Oneof(Ꮡ(new SecurityDefinitionsItem_BasicAuthenticationSecurity(BasicAuthenticationSecurity: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewApiKeySecurity(m, compiler.NewContext("apiKeySecurity", m, context));
            if (matchingError == nil) {
                x.Oneof = new SecurityDefinitionsItem_ApiKeySecurityжisSecurityDefinitionsItem_Oneof(Ꮡ(new SecurityDefinitionsItem_ApiKeySecurity(ApiKeySecurity: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewOauth2ImplicitSecurity(m, compiler.NewContext("oauth2ImplicitSecurity", m, context));
            if (matchingError == nil) {
                x.Oneof = new SecurityDefinitionsItem_Oauth2ImplicitSecurityжisSecurityDefinitionsItem_Oneof(Ꮡ(new SecurityDefinitionsItem_Oauth2ImplicitSecurity(Oauth2ImplicitSecurity: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewOauth2PasswordSecurity(m, compiler.NewContext("oauth2PasswordSecurity", m, context));
            if (matchingError == nil) {
                x.Oneof = new SecurityDefinitionsItem_Oauth2PasswordSecurityжisSecurityDefinitionsItem_Oneof(Ꮡ(new SecurityDefinitionsItem_Oauth2PasswordSecurity(Oauth2PasswordSecurity: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewOauth2ApplicationSecurity(m, compiler.NewContext("oauth2ApplicationSecurity", m, context));
            if (matchingError == nil) {
                x.Oneof = new SecurityDefinitionsItem_Oauth2ApplicationSecurityжisSecurityDefinitionsItem_Oneof(Ꮡ(new SecurityDefinitionsItem_Oauth2ApplicationSecurity(Oauth2ApplicationSecurity: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    {
        var (m, ok) = compiler.UnpackMap(@in);
        if (ok) {
            var (t, matchingError) = NewOauth2AccessCodeSecurity(m, compiler.NewContext("oauth2AccessCodeSecurity", m, context));
            if (matchingError == nil) {
                x.Oneof = new SecurityDefinitionsItem_Oauth2AccessCodeSecurityжisSecurityDefinitionsItem_Oneof(Ꮡ(new SecurityDefinitionsItem_Oauth2AccessCodeSecurity(Oauth2AccessCodeSecurity: t)));
                matched = true;
            } else {
                errors = append(errors, matchingError);
            }
        }
    }
    if (matched) {
        errors = new slice<error>(0);
    } else {
        @string message = "contains an invalid SecurityDefinitionsItem";
        var err = compiler.NewError(context, message);
        errors = [new compiler.Errorжerror(err)];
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
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
        x.VendorExtension = new slice<ж<NamedAny>>(0);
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<TypeItem>, error) NewTypeItem(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new TypeItem());
    var v1 = @in;
    switch (v1.Kind) {
    case var ᴛ when ᴛ == yaml.ScalarNode: {
        x.Value.Value = new slice<@string>(0);
        x.Value.Value = append((~x).Value, (~v1).Value);
        break;
    }
    case var ᴛ when ᴛ == yaml.SequenceNode: {
        x.Value.Value = new slice<@string>(0);
        foreach (var (_, v) in range(v1.Content)) {
            @string value = v.Value.Value;
            var ok = v.Kind == yaml.ScalarNode;
            if (ok) {
                x.Value.Value = append((~x).Value, value);
            } else {
                @string message = fmt.Sprintf("has unexpected value for string array element: %+v (%T)"u8, value, value);
                errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
            }
        }
        break;
    }
    default: {
        @string message = fmt.Sprintf("has unexpected value for string array: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
        break;
    }}

    return (x, compiler.NewErrorGroupOrNil(errors));
}

public static (ж<VendorExtension>, error) NewVendorExtension(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new VendorExtension());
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

public static (ж<Xml>, error) NewXml(ж<yaml.Node> @in, ж<compiler.Context> context) {
    var errors = new slice<error>(0);
    var x = Ꮡ(new Xml());
    var (m, ok) = compiler.UnpackMap(@in);
    if (!ok) {
        @string message = fmt.Sprintf("has unexpected value: %+v (%T)"u8, @in.OrTypedNil(), @in.OrTypedNil());
        errors = append(errors, (error)(new compiler.Errorжerror(compiler.NewError(context, message))));
    } else {
        var allowedKeys = slice<@string>(["attribute", "name", "namespace", "prefix", "wrapped"]);
        var allowedPatterns = slice<ж<regexp.Regexp>>([pattern0]);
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
        x.VendorExtension = new slice<ж<NamedAny>>(0);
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
                    x.VendorExtension = append(x.VendorExtension, pair);
                }
            }
        }
    }
    return (x, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref AdditionalPropertiesItem m, @string root) {
    var errors = new slice<error>(0);
    {
        var (p, ok) = m.Oneof._<ж<AdditionalPropertiesItem_Schema>>(ᐧ);
        if (ok) {
            var (_, err) = p.Schema.ResolveReferences(root);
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

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref ApiKeySecurity m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.VendorExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref BasicAuthenticationSecurity m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.VendorExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref BodyParameter m, @string root) {
    var errors = new slice<error>(0);
    if (m.Schema != nil) {
        var (_, err) = m.Schema.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.VendorExtension)) {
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
    foreach (var (_, item) in range(m.VendorExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Default m, @string root) {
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

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Definitions m, @string root) {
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

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Document m, @string root) {
    var errors = new slice<error>(0);
    if (m.Info != nil) {
        var (_, err) = m.Info.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Paths != nil) {
        var (_, err) = m.Paths.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Definitions != nil) {
        var (_, err) = m.Definitions.ResolveReferences(root);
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
    if (m.Responses != nil) {
        var (_, err) = m.Responses.ResolveReferences(root);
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
    if (m.SecurityDefinitions != nil) {
        var (_, err) = m.SecurityDefinitions.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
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
    foreach (var (_, item) in range(m.VendorExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Examples m, @string root) {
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
    foreach (var (_, item) in range(m.VendorExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref FileSchema m, @string root) {
    var errors = new slice<error>(0);
    if (m.Default != nil) {
        var (_, err) = m.Default.ResolveReferences(root);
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
    foreach (var (_, item) in range(m.VendorExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref FormDataParameterSubSchema m, @string root) {
    var errors = new slice<error>(0);
    if (m.Items != nil) {
        var (_, err) = m.Items.ResolveReferences(root);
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
    foreach (var (_, item) in range(m.Enum)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.VendorExtension)) {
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
    if (m.Items != nil) {
        var (_, err) = m.Items.ResolveReferences(root);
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
    foreach (var (_, item) in range(m.Enum)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.VendorExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref HeaderParameterSubSchema m, @string root) {
    var errors = new slice<error>(0);
    if (m.Items != nil) {
        var (_, err) = m.Items.ResolveReferences(root);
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
    foreach (var (_, item) in range(m.Enum)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.VendorExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Headers m, @string root) {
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
    foreach (var (_, item) in range(m.VendorExtension)) {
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
    foreach (var (_, item) in range(m.Schema)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref JsonReference m, @string root) {
    var errors = new slice<error>(0);
    if (m.XRef != ""u8) {
        var (info, err) = compiler.ReadInfoForRef(root, m.XRef);
        if (err != nil) {
            return (default, err);
        }
        if (info != nil) {
            var (replacement, errΔ1) = NewJsonReference(info, nil);
            if (errΔ1 == nil) {
                m = replacement.Value;
                return m.ResolveReferences(root);
            }
        }
        return (info, default);
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref License m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.VendorExtension)) {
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

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedHeader m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedParameter m, @string root) {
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

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedResponse m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedResponseValue m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedSchema m, @string root) {
    var errors = new slice<error>(0);
    if (m.Value != nil) {
        var (_, err) = m.Value.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NamedSecurityDefinitionsItem m, @string root) {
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

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref NonBodyParameter m, @string root) {
    var errors = new slice<error>(0);
    {
        var (p, ok) = m.Oneof._<ж<NonBodyParameter_HeaderParameterSubSchema>>(ᐧ);
        if (ok) {
            var (_, err) = p.HeaderParameterSubSchema.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<NonBodyParameter_FormDataParameterSubSchema>>(ᐧ);
        if (ok) {
            var (_, err) = p.FormDataParameterSubSchema.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<NonBodyParameter_QueryParameterSubSchema>>(ᐧ);
        if (ok) {
            var (_, err) = p.QueryParameterSubSchema.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<NonBodyParameter_PathParameterSubSchema>>(ᐧ);
        if (ok) {
            var (_, err) = p.PathParameterSubSchema.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Oauth2AccessCodeSecurity m, @string root) {
    var errors = new slice<error>(0);
    if (m.Scopes != nil) {
        var (_, err) = m.Scopes.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.VendorExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Oauth2ApplicationSecurity m, @string root) {
    var errors = new slice<error>(0);
    if (m.Scopes != nil) {
        var (_, err) = m.Scopes.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.VendorExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Oauth2ImplicitSecurity m, @string root) {
    var errors = new slice<error>(0);
    if (m.Scopes != nil) {
        var (_, err) = m.Scopes.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.VendorExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Oauth2PasswordSecurity m, @string root) {
    var errors = new slice<error>(0);
    if (m.Scopes != nil) {
        var (_, err) = m.Scopes.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.VendorExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Oauth2Scopes m, @string root) {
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
    if (m.Responses != nil) {
        var (_, err) = m.Responses.ResolveReferences(root);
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
    foreach (var (_, item) in range(m.VendorExtension)) {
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
    {
        var (p, ok) = m.Oneof._<ж<Parameter_BodyParameter>>(ᐧ);
        if (ok) {
            var (_, err) = p.BodyParameter.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<Parameter_NonBodyParameter>>(ᐧ);
        if (ok) {
            var (_, err) = p.NonBodyParameter.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref ParameterDefinitions m, @string root) {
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

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref ParametersItem m, @string root) {
    var errors = new slice<error>(0);
    {
        var (p, ok) = m.Oneof._<ж<ParametersItem_Parameter>>(ᐧ);
        if (ok) {
            var (_, err) = p.Parameter.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<ParametersItem_JsonReference>>(ᐧ);
        if (ok) {
            var (info, err) = p.JsonReference.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            } else if (info != nil) {
                var (n, errΔ1) = NewParametersItem(info, nil);
                if (errΔ1 != nil) {
                    return (default, errΔ1);
                } else if (n != nil) {
                    m = n.Value;
                    return (default, default);
                }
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
    foreach (var (_, item) in range(m.Parameters)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.VendorExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref PathParameterSubSchema m, @string root) {
    var errors = new slice<error>(0);
    if (m.Items != nil) {
        var (_, err) = m.Items.ResolveReferences(root);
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
    foreach (var (_, item) in range(m.Enum)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.VendorExtension)) {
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
    foreach (var (_, item) in range(m.VendorExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.Path)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref PrimitivesItems m, @string root) {
    var errors = new slice<error>(0);
    if (m.Items != nil) {
        var (_, err) = m.Items.ResolveReferences(root);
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
    foreach (var (_, item) in range(m.Enum)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.VendorExtension)) {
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

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref QueryParameterSubSchema m, @string root) {
    var errors = new slice<error>(0);
    if (m.Items != nil) {
        var (_, err) = m.Items.ResolveReferences(root);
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
    foreach (var (_, item) in range(m.Enum)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.VendorExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Response m, @string root) {
    var errors = new slice<error>(0);
    if (m.Schema != nil) {
        var (_, err) = m.Schema.ResolveReferences(root);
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
    if (m.Examples != nil) {
        var (_, err) = m.Examples.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    foreach (var (_, item) in range(m.VendorExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref ResponseDefinitions m, @string root) {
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

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref ResponseValue m, @string root) {
    var errors = new slice<error>(0);
    {
        var (p, ok) = m.Oneof._<ж<ResponseValue_Response>>(ᐧ);
        if (ok) {
            var (_, err) = p.Response.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<ResponseValue_JsonReference>>(ᐧ);
        if (ok) {
            var (info, err) = p.JsonReference.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            } else if (info != nil) {
                var (n, errΔ1) = NewResponseValue(info, nil);
                if (errΔ1 != nil) {
                    return (default, errΔ1);
                } else if (n != nil) {
                    m = n.Value;
                    return (default, default);
                }
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Responses m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.ResponseCode)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    foreach (var (_, item) in range(m.VendorExtension)) {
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
    if (m.XRef != ""u8) {
        var (info, err) = compiler.ReadInfoForRef(root, m.XRef);
        if (err != nil) {
            return (default, err);
        }
        if (info != nil) {
            var (replacement, errΔ1) = NewSchema(info, nil);
            if (errΔ1 == nil) {
                m = replacement.Value;
                return m.ResolveReferences(root);
            }
        }
        return (info, default);
    }
    if (m.Default != nil) {
        var (_, err) = m.Default.ResolveReferences(root);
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
    if (m.AdditionalProperties != nil) {
        var (_, err) = m.AdditionalProperties.ResolveReferences(root);
        if (err != nil) {
            errors = append(errors, err);
        }
    }
    if (m.Type != nil) {
        var (_, err) = m.Type.ResolveReferences(root);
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
    foreach (var (_, item) in range(m.AllOf)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    if (m.Properties != nil) {
        var (_, err) = m.Properties.ResolveReferences(root);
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
    foreach (var (_, item) in range(m.VendorExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref SchemaItem m, @string root) {
    var errors = new slice<error>(0);
    {
        var (p, ok) = m.Oneof._<ж<SchemaItem_Schema>>(ᐧ);
        if (ok) {
            var (_, err) = p.Schema.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<SchemaItem_FileSchema>>(ᐧ);
        if (ok) {
            var (_, err) = p.FileSchema.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref SecurityDefinitions m, @string root) {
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

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref SecurityDefinitionsItem m, @string root) {
    var errors = new slice<error>(0);
    {
        var (p, ok) = m.Oneof._<ж<SecurityDefinitionsItem_BasicAuthenticationSecurity>>(ᐧ);
        if (ok) {
            var (_, err) = p.BasicAuthenticationSecurity.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<SecurityDefinitionsItem_ApiKeySecurity>>(ᐧ);
        if (ok) {
            var (_, err) = p.ApiKeySecurity.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<SecurityDefinitionsItem_Oauth2ImplicitSecurity>>(ᐧ);
        if (ok) {
            var (_, err) = p.Oauth2ImplicitSecurity.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<SecurityDefinitionsItem_Oauth2PasswordSecurity>>(ᐧ);
        if (ok) {
            var (_, err) = p.Oauth2PasswordSecurity.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<SecurityDefinitionsItem_Oauth2ApplicationSecurity>>(ᐧ);
        if (ok) {
            var (_, err) = p.Oauth2ApplicationSecurity.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
            }
        }
    }
    {
        var (p, ok) = m.Oneof._<ж<SecurityDefinitionsItem_Oauth2AccessCodeSecurity>>(ᐧ);
        if (ok) {
            var (_, err) = p.Oauth2AccessCodeSecurity.ResolveReferences(root);
            if (err != nil) {
                return (default, err);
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

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref StringArray m, @string root) {
    var errors = new slice<error>(0);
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
    foreach (var (_, item) in range(m.VendorExtension)) {
        if (item != nil) {
            var (_, err) = item.ResolveReferences(root);
            if (err != nil) {
                errors = append(errors, err);
            }
        }
    }
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref TypeItem m, @string root) {
    var errors = new slice<error>(0);
    return (default, compiler.NewErrorGroupOrNil(errors));
}

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref VendorExtension m, @string root) {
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

internal static (ж<yaml.Node>, error) ResolveReferences⁔(/*this*/ ref Xml m, @string root) {
    var errors = new slice<error>(0);
    foreach (var (_, item) in range(m.VendorExtension)) {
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
    var v0 = Ꮡm.GetSchema();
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

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<ApiKeySecurity> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    var evalᴛ1 = compiler.NewScalarNodeForString("type");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForString(m.Type);
    info.Content = append(info.Content, evalᴛ2);
    var evalᴛ3 = compiler.NewScalarNodeForString("name");
    info.Content = append(info.Content, evalᴛ3);
    var evalᴛ4 = compiler.NewScalarNodeForString(m.Name);
    info.Content = append(info.Content, evalᴛ4);
    var evalᴛ5 = compiler.NewScalarNodeForString("in");
    info.Content = append(info.Content, evalᴛ5);
    var evalᴛ6 = compiler.NewScalarNodeForString(m.In);
    info.Content = append(info.Content, evalᴛ6);
    if (m.Description != ""u8) {
        var evalᴛ7 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ9 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ9);
            var evalᴛ10 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ10);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<BasicAuthenticationSecurity> Ꮡm) {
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
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ5 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ5);
            var evalᴛ6 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ6);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<BodyParameter> Ꮡm) {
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
    var evalᴛ3 = compiler.NewScalarNodeForString("name");
    info.Content = append(info.Content, evalᴛ3);
    var evalᴛ4 = compiler.NewScalarNodeForString(m.Name);
    info.Content = append(info.Content, evalᴛ4);
    var evalᴛ5 = compiler.NewScalarNodeForString("in");
    info.Content = append(info.Content, evalᴛ5);
    var evalᴛ6 = compiler.NewScalarNodeForString(m.In);
    info.Content = append(info.Content, evalᴛ6);
    if (m.Required) {
        var evalᴛ7 = compiler.NewScalarNodeForString("required");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForBool(m.Required);
        info.Content = append(info.Content, evalᴛ8);
    }
    var evalᴛ9 = compiler.NewScalarNodeForString("schema");
    info.Content = append(info.Content, evalᴛ9);
    var evalᴛ10 = m.Schema.ToRawInfo();
    info.Content = append(info.Content, evalᴛ10);
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ11 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ11);
            var evalᴛ12 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ12);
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
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ7 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ7);
            var evalᴛ8 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ8);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Default> Ꮡm) {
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

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Definitions> Ꮡm) {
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

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Document> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    var evalᴛ1 = compiler.NewScalarNodeForString("swagger");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForString(m.Swagger);
    info.Content = append(info.Content, evalᴛ2);
    var evalᴛ3 = compiler.NewScalarNodeForString("info");
    info.Content = append(info.Content, evalᴛ3);
    var evalᴛ4 = m.Info.ToRawInfo();
    info.Content = append(info.Content, evalᴛ4);
    if (m.Host != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("host");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.Host);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.BasePath != ""u8) {
        var evalᴛ7 = compiler.NewScalarNodeForString("basePath");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForString(m.BasePath);
        info.Content = append(info.Content, evalᴛ8);
    }
    if (len(m.Schemes) != 0) {
        var evalᴛ9 = compiler.NewScalarNodeForString("schemes");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = compiler.NewSequenceNodeForStringArray(m.Schemes);
        info.Content = append(info.Content, evalᴛ10);
    }
    if (len(m.Consumes) != 0) {
        var evalᴛ11 = compiler.NewScalarNodeForString("consumes");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = compiler.NewSequenceNodeForStringArray(m.Consumes);
        info.Content = append(info.Content, evalᴛ12);
    }
    if (len(m.Produces) != 0) {
        var evalᴛ13 = compiler.NewScalarNodeForString("produces");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = compiler.NewSequenceNodeForStringArray(m.Produces);
        info.Content = append(info.Content, evalᴛ14);
    }
    var evalᴛ15 = compiler.NewScalarNodeForString("paths");
    info.Content = append(info.Content, evalᴛ15);
    var evalᴛ16 = m.Paths.ToRawInfo();
    info.Content = append(info.Content, evalᴛ16);
    if (m.Definitions != nil) {
        var evalᴛ17 = compiler.NewScalarNodeForString("definitions");
        info.Content = append(info.Content, evalᴛ17);
        var evalᴛ18 = m.Definitions.ToRawInfo();
        info.Content = append(info.Content, evalᴛ18);
    }
    if (m.Parameters != nil) {
        var evalᴛ19 = compiler.NewScalarNodeForString("parameters");
        info.Content = append(info.Content, evalᴛ19);
        var evalᴛ20 = m.Parameters.ToRawInfo();
        info.Content = append(info.Content, evalᴛ20);
    }
    if (m.Responses != nil) {
        var evalᴛ21 = compiler.NewScalarNodeForString("responses");
        info.Content = append(info.Content, evalᴛ21);
        var evalᴛ22 = m.Responses.ToRawInfo();
        info.Content = append(info.Content, evalᴛ22);
    }
    if (len(m.Security) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Security)) {
            var evalᴛ23 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ23);
        }
        var evalᴛ24 = compiler.NewScalarNodeForString("security");
        info.Content = append(info.Content, evalᴛ24);
        info.Content = append(info.Content, items);
    }
    if (m.SecurityDefinitions != nil) {
        var evalᴛ25 = compiler.NewScalarNodeForString("securityDefinitions");
        info.Content = append(info.Content, evalᴛ25);
        var evalᴛ26 = m.SecurityDefinitions.ToRawInfo();
        info.Content = append(info.Content, evalᴛ26);
    }
    if (len(m.Tags) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Tags)) {
            var evalᴛ27 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ27);
        }
        var evalᴛ28 = compiler.NewScalarNodeForString("tags");
        info.Content = append(info.Content, evalᴛ28);
        info.Content = append(info.Content, items);
    }
    if (m.ExternalDocs != nil) {
        var evalᴛ29 = compiler.NewScalarNodeForString("externalDocs");
        info.Content = append(info.Content, evalᴛ29);
        var evalᴛ30 = m.ExternalDocs.ToRawInfo();
        info.Content = append(info.Content, evalᴛ30);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ31 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ31);
            var evalᴛ32 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ32);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Examples> Ꮡm) {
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
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ5 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ5);
            var evalᴛ6 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ6);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<FileSchema> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Format != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("format");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Format);
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.Title != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("title");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.Title);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Description != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.Default != nil) {
        var evalᴛ7 = compiler.NewScalarNodeForString("default");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = m.Default.ToRawInfo();
        info.Content = append(info.Content, evalᴛ8);
    }
    if (len(m.Required) != 0) {
        var evalᴛ9 = compiler.NewScalarNodeForString("required");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = compiler.NewSequenceNodeForStringArray(m.Required);
        info.Content = append(info.Content, evalᴛ10);
    }
    var evalᴛ11 = compiler.NewScalarNodeForString("type");
    info.Content = append(info.Content, evalᴛ11);
    var evalᴛ12 = compiler.NewScalarNodeForString(m.Type);
    info.Content = append(info.Content, evalᴛ12);
    if (m.ReadOnly) {
        var evalᴛ13 = compiler.NewScalarNodeForString("readOnly");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = compiler.NewScalarNodeForBool(m.ReadOnly);
        info.Content = append(info.Content, evalᴛ14);
    }
    if (m.ExternalDocs != nil) {
        var evalᴛ15 = compiler.NewScalarNodeForString("externalDocs");
        info.Content = append(info.Content, evalᴛ15);
        var evalᴛ16 = m.ExternalDocs.ToRawInfo();
        info.Content = append(info.Content, evalᴛ16);
    }
    if (m.Example != nil) {
        var evalᴛ17 = compiler.NewScalarNodeForString("example");
        info.Content = append(info.Content, evalᴛ17);
        var evalᴛ18 = m.Example.ToRawInfo();
        info.Content = append(info.Content, evalᴛ18);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ19 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ19);
            var evalᴛ20 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ20);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<FormDataParameterSubSchema> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Required) {
        var evalᴛ1 = compiler.NewScalarNodeForString("required");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForBool(m.Required);
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.In != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("in");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.In);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Description != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.Name != ""u8) {
        var evalᴛ7 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.AllowEmptyValue) {
        var evalᴛ9 = compiler.NewScalarNodeForString("allowEmptyValue");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = compiler.NewScalarNodeForBool(m.AllowEmptyValue);
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.Type != ""u8) {
        var evalᴛ11 = compiler.NewScalarNodeForString("type");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = compiler.NewScalarNodeForString(m.Type);
        info.Content = append(info.Content, evalᴛ12);
    }
    if (m.Format != ""u8) {
        var evalᴛ13 = compiler.NewScalarNodeForString("format");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = compiler.NewScalarNodeForString(m.Format);
        info.Content = append(info.Content, evalᴛ14);
    }
    if (m.Items != nil) {
        var evalᴛ15 = compiler.NewScalarNodeForString("items");
        info.Content = append(info.Content, evalᴛ15);
        var evalᴛ16 = m.Items.ToRawInfo();
        info.Content = append(info.Content, evalᴛ16);
    }
    if (m.CollectionFormat != ""u8) {
        var evalᴛ17 = compiler.NewScalarNodeForString("collectionFormat");
        info.Content = append(info.Content, evalᴛ17);
        var evalᴛ18 = compiler.NewScalarNodeForString(m.CollectionFormat);
        info.Content = append(info.Content, evalᴛ18);
    }
    if (m.Default != nil) {
        var evalᴛ19 = compiler.NewScalarNodeForString("default");
        info.Content = append(info.Content, evalᴛ19);
        var evalᴛ20 = m.Default.ToRawInfo();
        info.Content = append(info.Content, evalᴛ20);
    }
    if (m.Maximum != 0.0D) {
        var evalᴛ21 = compiler.NewScalarNodeForString("maximum");
        info.Content = append(info.Content, evalᴛ21);
        var evalᴛ22 = compiler.NewScalarNodeForFloat(m.Maximum);
        info.Content = append(info.Content, evalᴛ22);
    }
    if (m.ExclusiveMaximum) {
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
    if (m.ExclusiveMinimum) {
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
    if (m.UniqueItems) {
        var evalᴛ39 = compiler.NewScalarNodeForString("uniqueItems");
        info.Content = append(info.Content, evalᴛ39);
        var evalᴛ40 = compiler.NewScalarNodeForBool(m.UniqueItems);
        info.Content = append(info.Content, evalᴛ40);
    }
    if (len(m.Enum) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Enum)) {
            var evalᴛ41 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ41);
        }
        var evalᴛ42 = compiler.NewScalarNodeForString("enum");
        info.Content = append(info.Content, evalᴛ42);
        info.Content = append(info.Content, items);
    }
    if (m.MultipleOf != 0.0D) {
        var evalᴛ43 = compiler.NewScalarNodeForString("multipleOf");
        info.Content = append(info.Content, evalᴛ43);
        var evalᴛ44 = compiler.NewScalarNodeForFloat(m.MultipleOf);
        info.Content = append(info.Content, evalᴛ44);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ45 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ45);
            var evalᴛ46 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ46);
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
    var evalᴛ1 = compiler.NewScalarNodeForString("type");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForString(m.Type);
    info.Content = append(info.Content, evalᴛ2);
    if (m.Format != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("format");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.Format);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Items != nil) {
        var evalᴛ5 = compiler.NewScalarNodeForString("items");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = m.Items.ToRawInfo();
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.CollectionFormat != ""u8) {
        var evalᴛ7 = compiler.NewScalarNodeForString("collectionFormat");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForString(m.CollectionFormat);
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.Default != nil) {
        var evalᴛ9 = compiler.NewScalarNodeForString("default");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = m.Default.ToRawInfo();
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.Maximum != 0.0D) {
        var evalᴛ11 = compiler.NewScalarNodeForString("maximum");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = compiler.NewScalarNodeForFloat(m.Maximum);
        info.Content = append(info.Content, evalᴛ12);
    }
    if (m.ExclusiveMaximum) {
        var evalᴛ13 = compiler.NewScalarNodeForString("exclusiveMaximum");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = compiler.NewScalarNodeForBool(m.ExclusiveMaximum);
        info.Content = append(info.Content, evalᴛ14);
    }
    if (m.Minimum != 0.0D) {
        var evalᴛ15 = compiler.NewScalarNodeForString("minimum");
        info.Content = append(info.Content, evalᴛ15);
        var evalᴛ16 = compiler.NewScalarNodeForFloat(m.Minimum);
        info.Content = append(info.Content, evalᴛ16);
    }
    if (m.ExclusiveMinimum) {
        var evalᴛ17 = compiler.NewScalarNodeForString("exclusiveMinimum");
        info.Content = append(info.Content, evalᴛ17);
        var evalᴛ18 = compiler.NewScalarNodeForBool(m.ExclusiveMinimum);
        info.Content = append(info.Content, evalᴛ18);
    }
    if (m.MaxLength != 0) {
        var evalᴛ19 = compiler.NewScalarNodeForString("maxLength");
        info.Content = append(info.Content, evalᴛ19);
        var evalᴛ20 = compiler.NewScalarNodeForInt(m.MaxLength);
        info.Content = append(info.Content, evalᴛ20);
    }
    if (m.MinLength != 0) {
        var evalᴛ21 = compiler.NewScalarNodeForString("minLength");
        info.Content = append(info.Content, evalᴛ21);
        var evalᴛ22 = compiler.NewScalarNodeForInt(m.MinLength);
        info.Content = append(info.Content, evalᴛ22);
    }
    if (m.Pattern != ""u8) {
        var evalᴛ23 = compiler.NewScalarNodeForString("pattern");
        info.Content = append(info.Content, evalᴛ23);
        var evalᴛ24 = compiler.NewScalarNodeForString(m.Pattern);
        info.Content = append(info.Content, evalᴛ24);
    }
    if (m.MaxItems != 0) {
        var evalᴛ25 = compiler.NewScalarNodeForString("maxItems");
        info.Content = append(info.Content, evalᴛ25);
        var evalᴛ26 = compiler.NewScalarNodeForInt(m.MaxItems);
        info.Content = append(info.Content, evalᴛ26);
    }
    if (m.MinItems != 0) {
        var evalᴛ27 = compiler.NewScalarNodeForString("minItems");
        info.Content = append(info.Content, evalᴛ27);
        var evalᴛ28 = compiler.NewScalarNodeForInt(m.MinItems);
        info.Content = append(info.Content, evalᴛ28);
    }
    if (m.UniqueItems) {
        var evalᴛ29 = compiler.NewScalarNodeForString("uniqueItems");
        info.Content = append(info.Content, evalᴛ29);
        var evalᴛ30 = compiler.NewScalarNodeForBool(m.UniqueItems);
        info.Content = append(info.Content, evalᴛ30);
    }
    if (len(m.Enum) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Enum)) {
            var evalᴛ31 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ31);
        }
        var evalᴛ32 = compiler.NewScalarNodeForString("enum");
        info.Content = append(info.Content, evalᴛ32);
        info.Content = append(info.Content, items);
    }
    if (m.MultipleOf != 0.0D) {
        var evalᴛ33 = compiler.NewScalarNodeForString("multipleOf");
        info.Content = append(info.Content, evalᴛ33);
        var evalᴛ34 = compiler.NewScalarNodeForFloat(m.MultipleOf);
        info.Content = append(info.Content, evalᴛ34);
    }
    if (m.Description != ""u8) {
        var evalᴛ35 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ35);
        var evalᴛ36 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ36);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ37 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ37);
            var evalᴛ38 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ38);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<HeaderParameterSubSchema> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Required) {
        var evalᴛ1 = compiler.NewScalarNodeForString("required");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForBool(m.Required);
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.In != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("in");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.In);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Description != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.Name != ""u8) {
        var evalᴛ7 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.Type != ""u8) {
        var evalᴛ9 = compiler.NewScalarNodeForString("type");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = compiler.NewScalarNodeForString(m.Type);
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.Format != ""u8) {
        var evalᴛ11 = compiler.NewScalarNodeForString("format");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = compiler.NewScalarNodeForString(m.Format);
        info.Content = append(info.Content, evalᴛ12);
    }
    if (m.Items != nil) {
        var evalᴛ13 = compiler.NewScalarNodeForString("items");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = m.Items.ToRawInfo();
        info.Content = append(info.Content, evalᴛ14);
    }
    if (m.CollectionFormat != ""u8) {
        var evalᴛ15 = compiler.NewScalarNodeForString("collectionFormat");
        info.Content = append(info.Content, evalᴛ15);
        var evalᴛ16 = compiler.NewScalarNodeForString(m.CollectionFormat);
        info.Content = append(info.Content, evalᴛ16);
    }
    if (m.Default != nil) {
        var evalᴛ17 = compiler.NewScalarNodeForString("default");
        info.Content = append(info.Content, evalᴛ17);
        var evalᴛ18 = m.Default.ToRawInfo();
        info.Content = append(info.Content, evalᴛ18);
    }
    if (m.Maximum != 0.0D) {
        var evalᴛ19 = compiler.NewScalarNodeForString("maximum");
        info.Content = append(info.Content, evalᴛ19);
        var evalᴛ20 = compiler.NewScalarNodeForFloat(m.Maximum);
        info.Content = append(info.Content, evalᴛ20);
    }
    if (m.ExclusiveMaximum) {
        var evalᴛ21 = compiler.NewScalarNodeForString("exclusiveMaximum");
        info.Content = append(info.Content, evalᴛ21);
        var evalᴛ22 = compiler.NewScalarNodeForBool(m.ExclusiveMaximum);
        info.Content = append(info.Content, evalᴛ22);
    }
    if (m.Minimum != 0.0D) {
        var evalᴛ23 = compiler.NewScalarNodeForString("minimum");
        info.Content = append(info.Content, evalᴛ23);
        var evalᴛ24 = compiler.NewScalarNodeForFloat(m.Minimum);
        info.Content = append(info.Content, evalᴛ24);
    }
    if (m.ExclusiveMinimum) {
        var evalᴛ25 = compiler.NewScalarNodeForString("exclusiveMinimum");
        info.Content = append(info.Content, evalᴛ25);
        var evalᴛ26 = compiler.NewScalarNodeForBool(m.ExclusiveMinimum);
        info.Content = append(info.Content, evalᴛ26);
    }
    if (m.MaxLength != 0) {
        var evalᴛ27 = compiler.NewScalarNodeForString("maxLength");
        info.Content = append(info.Content, evalᴛ27);
        var evalᴛ28 = compiler.NewScalarNodeForInt(m.MaxLength);
        info.Content = append(info.Content, evalᴛ28);
    }
    if (m.MinLength != 0) {
        var evalᴛ29 = compiler.NewScalarNodeForString("minLength");
        info.Content = append(info.Content, evalᴛ29);
        var evalᴛ30 = compiler.NewScalarNodeForInt(m.MinLength);
        info.Content = append(info.Content, evalᴛ30);
    }
    if (m.Pattern != ""u8) {
        var evalᴛ31 = compiler.NewScalarNodeForString("pattern");
        info.Content = append(info.Content, evalᴛ31);
        var evalᴛ32 = compiler.NewScalarNodeForString(m.Pattern);
        info.Content = append(info.Content, evalᴛ32);
    }
    if (m.MaxItems != 0) {
        var evalᴛ33 = compiler.NewScalarNodeForString("maxItems");
        info.Content = append(info.Content, evalᴛ33);
        var evalᴛ34 = compiler.NewScalarNodeForInt(m.MaxItems);
        info.Content = append(info.Content, evalᴛ34);
    }
    if (m.MinItems != 0) {
        var evalᴛ35 = compiler.NewScalarNodeForString("minItems");
        info.Content = append(info.Content, evalᴛ35);
        var evalᴛ36 = compiler.NewScalarNodeForInt(m.MinItems);
        info.Content = append(info.Content, evalᴛ36);
    }
    if (m.UniqueItems) {
        var evalᴛ37 = compiler.NewScalarNodeForString("uniqueItems");
        info.Content = append(info.Content, evalᴛ37);
        var evalᴛ38 = compiler.NewScalarNodeForBool(m.UniqueItems);
        info.Content = append(info.Content, evalᴛ38);
    }
    if (len(m.Enum) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Enum)) {
            var evalᴛ39 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ39);
        }
        var evalᴛ40 = compiler.NewScalarNodeForString("enum");
        info.Content = append(info.Content, evalᴛ40);
        info.Content = append(info.Content, items);
    }
    if (m.MultipleOf != 0.0D) {
        var evalᴛ41 = compiler.NewScalarNodeForString("multipleOf");
        info.Content = append(info.Content, evalᴛ41);
        var evalᴛ42 = compiler.NewScalarNodeForFloat(m.MultipleOf);
        info.Content = append(info.Content, evalᴛ42);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ43 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ43);
            var evalᴛ44 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ44);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Headers> Ꮡm) {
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
    var evalᴛ3 = compiler.NewScalarNodeForString("version");
    info.Content = append(info.Content, evalᴛ3);
    var evalᴛ4 = compiler.NewScalarNodeForString(m.Version);
    info.Content = append(info.Content, evalᴛ4);
    if (m.Description != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.TermsOfService != ""u8) {
        var evalᴛ7 = compiler.NewScalarNodeForString("termsOfService");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForString(m.TermsOfService);
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.Contact != nil) {
        var evalᴛ9 = compiler.NewScalarNodeForString("contact");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = m.Contact.ToRawInfo();
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.License != nil) {
        var evalᴛ11 = compiler.NewScalarNodeForString("license");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = m.License.ToRawInfo();
        info.Content = append(info.Content, evalᴛ12);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ13 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ13);
            var evalᴛ14 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ14);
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
    if (len(m.Schema) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Schema)) {
            var evalᴛ1 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ1);
        }
        var evalᴛ2 = compiler.NewScalarNodeForString("schema");
        info.Content = append(info.Content, evalᴛ2);
        info.Content = append(info.Content, items);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<JsonReference> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    var evalᴛ1 = compiler.NewScalarNodeForString("$ref");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForString(m.XRef);
    info.Content = append(info.Content, evalᴛ2);
    if (m.Description != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ4);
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
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ5 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ5);
            var evalᴛ6 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ6);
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

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedHeader> Ꮡm) {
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

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedParameter> Ꮡm) {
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

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedResponse> Ꮡm) {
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

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedResponseValue> Ꮡm) {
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

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedSchema> Ꮡm) {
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

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NamedSecurityDefinitionsItem> Ꮡm) {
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

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<NonBodyParameter> Ꮡm) {
    var v0 = Ꮡm.GetHeaderParameterSubSchema();
    if (v0 != nil) {
        return v0.ToRawInfo();
    }
    var v1 = Ꮡm.GetFormDataParameterSubSchema();
    if (v1 != nil) {
        return v1.ToRawInfo();
    }
    var v2 = Ꮡm.GetQueryParameterSubSchema();
    if (v2 != nil) {
        return v2.ToRawInfo();
    }
    var v3 = Ꮡm.GetPathParameterSubSchema();
    if (v3 != nil) {
        return v3.ToRawInfo();
    }
    return compiler.NewNullNode();
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Oauth2AccessCodeSecurity> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    var evalᴛ1 = compiler.NewScalarNodeForString("type");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForString(m.Type);
    info.Content = append(info.Content, evalᴛ2);
    var evalᴛ3 = compiler.NewScalarNodeForString("flow");
    info.Content = append(info.Content, evalᴛ3);
    var evalᴛ4 = compiler.NewScalarNodeForString(m.Flow);
    info.Content = append(info.Content, evalᴛ4);
    if (m.Scopes != nil) {
        var evalᴛ5 = compiler.NewScalarNodeForString("scopes");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = m.Scopes.ToRawInfo();
        info.Content = append(info.Content, evalᴛ6);
    }
    var evalᴛ7 = compiler.NewScalarNodeForString("authorizationUrl");
    info.Content = append(info.Content, evalᴛ7);
    var evalᴛ8 = compiler.NewScalarNodeForString(m.AuthorizationUrl);
    info.Content = append(info.Content, evalᴛ8);
    var evalᴛ9 = compiler.NewScalarNodeForString("tokenUrl");
    info.Content = append(info.Content, evalᴛ9);
    var evalᴛ10 = compiler.NewScalarNodeForString(m.TokenUrl);
    info.Content = append(info.Content, evalᴛ10);
    if (m.Description != ""u8) {
        var evalᴛ11 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ12);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ13 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ13);
            var evalᴛ14 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ14);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Oauth2ApplicationSecurity> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    var evalᴛ1 = compiler.NewScalarNodeForString("type");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForString(m.Type);
    info.Content = append(info.Content, evalᴛ2);
    var evalᴛ3 = compiler.NewScalarNodeForString("flow");
    info.Content = append(info.Content, evalᴛ3);
    var evalᴛ4 = compiler.NewScalarNodeForString(m.Flow);
    info.Content = append(info.Content, evalᴛ4);
    if (m.Scopes != nil) {
        var evalᴛ5 = compiler.NewScalarNodeForString("scopes");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = m.Scopes.ToRawInfo();
        info.Content = append(info.Content, evalᴛ6);
    }
    var evalᴛ7 = compiler.NewScalarNodeForString("tokenUrl");
    info.Content = append(info.Content, evalᴛ7);
    var evalᴛ8 = compiler.NewScalarNodeForString(m.TokenUrl);
    info.Content = append(info.Content, evalᴛ8);
    if (m.Description != ""u8) {
        var evalᴛ9 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ11 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ11);
            var evalᴛ12 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ12);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Oauth2ImplicitSecurity> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    var evalᴛ1 = compiler.NewScalarNodeForString("type");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForString(m.Type);
    info.Content = append(info.Content, evalᴛ2);
    var evalᴛ3 = compiler.NewScalarNodeForString("flow");
    info.Content = append(info.Content, evalᴛ3);
    var evalᴛ4 = compiler.NewScalarNodeForString(m.Flow);
    info.Content = append(info.Content, evalᴛ4);
    if (m.Scopes != nil) {
        var evalᴛ5 = compiler.NewScalarNodeForString("scopes");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = m.Scopes.ToRawInfo();
        info.Content = append(info.Content, evalᴛ6);
    }
    var evalᴛ7 = compiler.NewScalarNodeForString("authorizationUrl");
    info.Content = append(info.Content, evalᴛ7);
    var evalᴛ8 = compiler.NewScalarNodeForString(m.AuthorizationUrl);
    info.Content = append(info.Content, evalᴛ8);
    if (m.Description != ""u8) {
        var evalᴛ9 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ11 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ11);
            var evalᴛ12 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ12);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Oauth2PasswordSecurity> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    var evalᴛ1 = compiler.NewScalarNodeForString("type");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForString(m.Type);
    info.Content = append(info.Content, evalᴛ2);
    var evalᴛ3 = compiler.NewScalarNodeForString("flow");
    info.Content = append(info.Content, evalᴛ3);
    var evalᴛ4 = compiler.NewScalarNodeForString(m.Flow);
    info.Content = append(info.Content, evalᴛ4);
    if (m.Scopes != nil) {
        var evalᴛ5 = compiler.NewScalarNodeForString("scopes");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = m.Scopes.ToRawInfo();
        info.Content = append(info.Content, evalᴛ6);
    }
    var evalᴛ7 = compiler.NewScalarNodeForString("tokenUrl");
    info.Content = append(info.Content, evalᴛ7);
    var evalᴛ8 = compiler.NewScalarNodeForString(m.TokenUrl);
    info.Content = append(info.Content, evalᴛ8);
    if (m.Description != ""u8) {
        var evalᴛ9 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ11 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ11);
            var evalᴛ12 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ12);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Oauth2Scopes> Ꮡm) {
    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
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
    if (len(m.Produces) != 0) {
        var evalᴛ11 = compiler.NewScalarNodeForString("produces");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = compiler.NewSequenceNodeForStringArray(m.Produces);
        info.Content = append(info.Content, evalᴛ12);
    }
    if (len(m.Consumes) != 0) {
        var evalᴛ13 = compiler.NewScalarNodeForString("consumes");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = compiler.NewSequenceNodeForStringArray(m.Consumes);
        info.Content = append(info.Content, evalᴛ14);
    }
    if (len(m.Parameters) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Parameters)) {
            var evalᴛ15 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ15);
        }
        var evalᴛ16 = compiler.NewScalarNodeForString("parameters");
        info.Content = append(info.Content, evalᴛ16);
        info.Content = append(info.Content, items);
    }
    var evalᴛ17 = compiler.NewScalarNodeForString("responses");
    info.Content = append(info.Content, evalᴛ17);
    var evalᴛ18 = m.Responses.ToRawInfo();
    info.Content = append(info.Content, evalᴛ18);
    if (len(m.Schemes) != 0) {
        var evalᴛ19 = compiler.NewScalarNodeForString("schemes");
        info.Content = append(info.Content, evalᴛ19);
        var evalᴛ20 = compiler.NewSequenceNodeForStringArray(m.Schemes);
        info.Content = append(info.Content, evalᴛ20);
    }
    if (m.Deprecated) {
        var evalᴛ21 = compiler.NewScalarNodeForString("deprecated");
        info.Content = append(info.Content, evalᴛ21);
        var evalᴛ22 = compiler.NewScalarNodeForBool(m.Deprecated);
        info.Content = append(info.Content, evalᴛ22);
    }
    if (len(m.Security) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Security)) {
            var evalᴛ23 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ23);
        }
        var evalᴛ24 = compiler.NewScalarNodeForString("security");
        info.Content = append(info.Content, evalᴛ24);
        info.Content = append(info.Content, items);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ25 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ25);
            var evalᴛ26 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ26);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<Parameter> Ꮡm) {
    var v0 = Ꮡm.GetBodyParameter();
    if (v0 != nil) {
        return v0.ToRawInfo();
    }
    var v1 = Ꮡm.GetNonBodyParameter();
    if (v1 != nil) {
        return v1.ToRawInfo();
    }
    return compiler.NewNullNode();
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<ParameterDefinitions> Ꮡm) {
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

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<ParametersItem> Ꮡm) {
    var v0 = Ꮡm.GetParameter();
    if (v0 != nil) {
        return v0.ToRawInfo();
    }
    var v1 = Ꮡm.GetJsonReference();
    if (v1 != nil) {
        return v1.ToRawInfo();
    }
    return compiler.NewNullNode();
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
    if (m.Get != nil) {
        var evalᴛ3 = compiler.NewScalarNodeForString("get");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = m.Get.ToRawInfo();
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Put != nil) {
        var evalᴛ5 = compiler.NewScalarNodeForString("put");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = m.Put.ToRawInfo();
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.Post != nil) {
        var evalᴛ7 = compiler.NewScalarNodeForString("post");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = m.Post.ToRawInfo();
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.Delete != nil) {
        var evalᴛ9 = compiler.NewScalarNodeForString("delete");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = m.Delete.ToRawInfo();
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.Options != nil) {
        var evalᴛ11 = compiler.NewScalarNodeForString("options");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = m.Options.ToRawInfo();
        info.Content = append(info.Content, evalᴛ12);
    }
    if (m.Head != nil) {
        var evalᴛ13 = compiler.NewScalarNodeForString("head");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = m.Head.ToRawInfo();
        info.Content = append(info.Content, evalᴛ14);
    }
    if (m.Patch != nil) {
        var evalᴛ15 = compiler.NewScalarNodeForString("patch");
        info.Content = append(info.Content, evalᴛ15);
        var evalᴛ16 = m.Patch.ToRawInfo();
        info.Content = append(info.Content, evalᴛ16);
    }
    if (len(m.Parameters) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Parameters)) {
            var evalᴛ17 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ17);
        }
        var evalᴛ18 = compiler.NewScalarNodeForString("parameters");
        info.Content = append(info.Content, evalᴛ18);
        info.Content = append(info.Content, items);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ19 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ19);
            var evalᴛ20 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ20);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<PathParameterSubSchema> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    var evalᴛ1 = compiler.NewScalarNodeForString("required");
    info.Content = append(info.Content, evalᴛ1);
    var evalᴛ2 = compiler.NewScalarNodeForBool(m.Required);
    info.Content = append(info.Content, evalᴛ2);
    if (m.In != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("in");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.In);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Description != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.Name != ""u8) {
        var evalᴛ7 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.Type != ""u8) {
        var evalᴛ9 = compiler.NewScalarNodeForString("type");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = compiler.NewScalarNodeForString(m.Type);
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.Format != ""u8) {
        var evalᴛ11 = compiler.NewScalarNodeForString("format");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = compiler.NewScalarNodeForString(m.Format);
        info.Content = append(info.Content, evalᴛ12);
    }
    if (m.Items != nil) {
        var evalᴛ13 = compiler.NewScalarNodeForString("items");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = m.Items.ToRawInfo();
        info.Content = append(info.Content, evalᴛ14);
    }
    if (m.CollectionFormat != ""u8) {
        var evalᴛ15 = compiler.NewScalarNodeForString("collectionFormat");
        info.Content = append(info.Content, evalᴛ15);
        var evalᴛ16 = compiler.NewScalarNodeForString(m.CollectionFormat);
        info.Content = append(info.Content, evalᴛ16);
    }
    if (m.Default != nil) {
        var evalᴛ17 = compiler.NewScalarNodeForString("default");
        info.Content = append(info.Content, evalᴛ17);
        var evalᴛ18 = m.Default.ToRawInfo();
        info.Content = append(info.Content, evalᴛ18);
    }
    if (m.Maximum != 0.0D) {
        var evalᴛ19 = compiler.NewScalarNodeForString("maximum");
        info.Content = append(info.Content, evalᴛ19);
        var evalᴛ20 = compiler.NewScalarNodeForFloat(m.Maximum);
        info.Content = append(info.Content, evalᴛ20);
    }
    if (m.ExclusiveMaximum) {
        var evalᴛ21 = compiler.NewScalarNodeForString("exclusiveMaximum");
        info.Content = append(info.Content, evalᴛ21);
        var evalᴛ22 = compiler.NewScalarNodeForBool(m.ExclusiveMaximum);
        info.Content = append(info.Content, evalᴛ22);
    }
    if (m.Minimum != 0.0D) {
        var evalᴛ23 = compiler.NewScalarNodeForString("minimum");
        info.Content = append(info.Content, evalᴛ23);
        var evalᴛ24 = compiler.NewScalarNodeForFloat(m.Minimum);
        info.Content = append(info.Content, evalᴛ24);
    }
    if (m.ExclusiveMinimum) {
        var evalᴛ25 = compiler.NewScalarNodeForString("exclusiveMinimum");
        info.Content = append(info.Content, evalᴛ25);
        var evalᴛ26 = compiler.NewScalarNodeForBool(m.ExclusiveMinimum);
        info.Content = append(info.Content, evalᴛ26);
    }
    if (m.MaxLength != 0) {
        var evalᴛ27 = compiler.NewScalarNodeForString("maxLength");
        info.Content = append(info.Content, evalᴛ27);
        var evalᴛ28 = compiler.NewScalarNodeForInt(m.MaxLength);
        info.Content = append(info.Content, evalᴛ28);
    }
    if (m.MinLength != 0) {
        var evalᴛ29 = compiler.NewScalarNodeForString("minLength");
        info.Content = append(info.Content, evalᴛ29);
        var evalᴛ30 = compiler.NewScalarNodeForInt(m.MinLength);
        info.Content = append(info.Content, evalᴛ30);
    }
    if (m.Pattern != ""u8) {
        var evalᴛ31 = compiler.NewScalarNodeForString("pattern");
        info.Content = append(info.Content, evalᴛ31);
        var evalᴛ32 = compiler.NewScalarNodeForString(m.Pattern);
        info.Content = append(info.Content, evalᴛ32);
    }
    if (m.MaxItems != 0) {
        var evalᴛ33 = compiler.NewScalarNodeForString("maxItems");
        info.Content = append(info.Content, evalᴛ33);
        var evalᴛ34 = compiler.NewScalarNodeForInt(m.MaxItems);
        info.Content = append(info.Content, evalᴛ34);
    }
    if (m.MinItems != 0) {
        var evalᴛ35 = compiler.NewScalarNodeForString("minItems");
        info.Content = append(info.Content, evalᴛ35);
        var evalᴛ36 = compiler.NewScalarNodeForInt(m.MinItems);
        info.Content = append(info.Content, evalᴛ36);
    }
    if (m.UniqueItems) {
        var evalᴛ37 = compiler.NewScalarNodeForString("uniqueItems");
        info.Content = append(info.Content, evalᴛ37);
        var evalᴛ38 = compiler.NewScalarNodeForBool(m.UniqueItems);
        info.Content = append(info.Content, evalᴛ38);
    }
    if (len(m.Enum) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Enum)) {
            var evalᴛ39 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ39);
        }
        var evalᴛ40 = compiler.NewScalarNodeForString("enum");
        info.Content = append(info.Content, evalᴛ40);
        info.Content = append(info.Content, items);
    }
    if (m.MultipleOf != 0.0D) {
        var evalᴛ41 = compiler.NewScalarNodeForString("multipleOf");
        info.Content = append(info.Content, evalᴛ41);
        var evalᴛ42 = compiler.NewScalarNodeForFloat(m.MultipleOf);
        info.Content = append(info.Content, evalᴛ42);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ43 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ43);
            var evalᴛ44 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ44);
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
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    if (m.Path != nil) {
        foreach (var (_, item) in range(m.Path)) {
            var evalᴛ3 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ3);
            var evalᴛ4 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ4);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<PrimitivesItems> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Type != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("type");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.Type);
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.Format != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("format");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.Format);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Items != nil) {
        var evalᴛ5 = compiler.NewScalarNodeForString("items");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = m.Items.ToRawInfo();
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.CollectionFormat != ""u8) {
        var evalᴛ7 = compiler.NewScalarNodeForString("collectionFormat");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForString(m.CollectionFormat);
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.Default != nil) {
        var evalᴛ9 = compiler.NewScalarNodeForString("default");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = m.Default.ToRawInfo();
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.Maximum != 0.0D) {
        var evalᴛ11 = compiler.NewScalarNodeForString("maximum");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = compiler.NewScalarNodeForFloat(m.Maximum);
        info.Content = append(info.Content, evalᴛ12);
    }
    if (m.ExclusiveMaximum) {
        var evalᴛ13 = compiler.NewScalarNodeForString("exclusiveMaximum");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = compiler.NewScalarNodeForBool(m.ExclusiveMaximum);
        info.Content = append(info.Content, evalᴛ14);
    }
    if (m.Minimum != 0.0D) {
        var evalᴛ15 = compiler.NewScalarNodeForString("minimum");
        info.Content = append(info.Content, evalᴛ15);
        var evalᴛ16 = compiler.NewScalarNodeForFloat(m.Minimum);
        info.Content = append(info.Content, evalᴛ16);
    }
    if (m.ExclusiveMinimum) {
        var evalᴛ17 = compiler.NewScalarNodeForString("exclusiveMinimum");
        info.Content = append(info.Content, evalᴛ17);
        var evalᴛ18 = compiler.NewScalarNodeForBool(m.ExclusiveMinimum);
        info.Content = append(info.Content, evalᴛ18);
    }
    if (m.MaxLength != 0) {
        var evalᴛ19 = compiler.NewScalarNodeForString("maxLength");
        info.Content = append(info.Content, evalᴛ19);
        var evalᴛ20 = compiler.NewScalarNodeForInt(m.MaxLength);
        info.Content = append(info.Content, evalᴛ20);
    }
    if (m.MinLength != 0) {
        var evalᴛ21 = compiler.NewScalarNodeForString("minLength");
        info.Content = append(info.Content, evalᴛ21);
        var evalᴛ22 = compiler.NewScalarNodeForInt(m.MinLength);
        info.Content = append(info.Content, evalᴛ22);
    }
    if (m.Pattern != ""u8) {
        var evalᴛ23 = compiler.NewScalarNodeForString("pattern");
        info.Content = append(info.Content, evalᴛ23);
        var evalᴛ24 = compiler.NewScalarNodeForString(m.Pattern);
        info.Content = append(info.Content, evalᴛ24);
    }
    if (m.MaxItems != 0) {
        var evalᴛ25 = compiler.NewScalarNodeForString("maxItems");
        info.Content = append(info.Content, evalᴛ25);
        var evalᴛ26 = compiler.NewScalarNodeForInt(m.MaxItems);
        info.Content = append(info.Content, evalᴛ26);
    }
    if (m.MinItems != 0) {
        var evalᴛ27 = compiler.NewScalarNodeForString("minItems");
        info.Content = append(info.Content, evalᴛ27);
        var evalᴛ28 = compiler.NewScalarNodeForInt(m.MinItems);
        info.Content = append(info.Content, evalᴛ28);
    }
    if (m.UniqueItems) {
        var evalᴛ29 = compiler.NewScalarNodeForString("uniqueItems");
        info.Content = append(info.Content, evalᴛ29);
        var evalᴛ30 = compiler.NewScalarNodeForBool(m.UniqueItems);
        info.Content = append(info.Content, evalᴛ30);
    }
    if (len(m.Enum) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Enum)) {
            var evalᴛ31 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ31);
        }
        var evalᴛ32 = compiler.NewScalarNodeForString("enum");
        info.Content = append(info.Content, evalᴛ32);
        info.Content = append(info.Content, items);
    }
    if (m.MultipleOf != 0.0D) {
        var evalᴛ33 = compiler.NewScalarNodeForString("multipleOf");
        info.Content = append(info.Content, evalᴛ33);
        var evalᴛ34 = compiler.NewScalarNodeForFloat(m.MultipleOf);
        info.Content = append(info.Content, evalᴛ34);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ35 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ35);
            var evalᴛ36 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ36);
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

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<QueryParameterSubSchema> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (m.Required) {
        var evalᴛ1 = compiler.NewScalarNodeForString("required");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForBool(m.Required);
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.In != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("in");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.In);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Description != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.Name != ""u8) {
        var evalᴛ7 = compiler.NewScalarNodeForString("name");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForString(m.Name);
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.AllowEmptyValue) {
        var evalᴛ9 = compiler.NewScalarNodeForString("allowEmptyValue");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = compiler.NewScalarNodeForBool(m.AllowEmptyValue);
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.Type != ""u8) {
        var evalᴛ11 = compiler.NewScalarNodeForString("type");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = compiler.NewScalarNodeForString(m.Type);
        info.Content = append(info.Content, evalᴛ12);
    }
    if (m.Format != ""u8) {
        var evalᴛ13 = compiler.NewScalarNodeForString("format");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = compiler.NewScalarNodeForString(m.Format);
        info.Content = append(info.Content, evalᴛ14);
    }
    if (m.Items != nil) {
        var evalᴛ15 = compiler.NewScalarNodeForString("items");
        info.Content = append(info.Content, evalᴛ15);
        var evalᴛ16 = m.Items.ToRawInfo();
        info.Content = append(info.Content, evalᴛ16);
    }
    if (m.CollectionFormat != ""u8) {
        var evalᴛ17 = compiler.NewScalarNodeForString("collectionFormat");
        info.Content = append(info.Content, evalᴛ17);
        var evalᴛ18 = compiler.NewScalarNodeForString(m.CollectionFormat);
        info.Content = append(info.Content, evalᴛ18);
    }
    if (m.Default != nil) {
        var evalᴛ19 = compiler.NewScalarNodeForString("default");
        info.Content = append(info.Content, evalᴛ19);
        var evalᴛ20 = m.Default.ToRawInfo();
        info.Content = append(info.Content, evalᴛ20);
    }
    if (m.Maximum != 0.0D) {
        var evalᴛ21 = compiler.NewScalarNodeForString("maximum");
        info.Content = append(info.Content, evalᴛ21);
        var evalᴛ22 = compiler.NewScalarNodeForFloat(m.Maximum);
        info.Content = append(info.Content, evalᴛ22);
    }
    if (m.ExclusiveMaximum) {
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
    if (m.ExclusiveMinimum) {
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
    if (m.UniqueItems) {
        var evalᴛ39 = compiler.NewScalarNodeForString("uniqueItems");
        info.Content = append(info.Content, evalᴛ39);
        var evalᴛ40 = compiler.NewScalarNodeForBool(m.UniqueItems);
        info.Content = append(info.Content, evalᴛ40);
    }
    if (len(m.Enum) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Enum)) {
            var evalᴛ41 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ41);
        }
        var evalᴛ42 = compiler.NewScalarNodeForString("enum");
        info.Content = append(info.Content, evalᴛ42);
        info.Content = append(info.Content, items);
    }
    if (m.MultipleOf != 0.0D) {
        var evalᴛ43 = compiler.NewScalarNodeForString("multipleOf");
        info.Content = append(info.Content, evalᴛ43);
        var evalᴛ44 = compiler.NewScalarNodeForFloat(m.MultipleOf);
        info.Content = append(info.Content, evalᴛ44);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ45 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ45);
            var evalᴛ46 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ46);
        }
    }
    return info;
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
    if (m.Schema != nil) {
        var evalᴛ3 = compiler.NewScalarNodeForString("schema");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = m.Schema.ToRawInfo();
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Headers != nil) {
        var evalᴛ5 = compiler.NewScalarNodeForString("headers");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = m.Headers.ToRawInfo();
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.Examples != nil) {
        var evalᴛ7 = compiler.NewScalarNodeForString("examples");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = m.Examples.ToRawInfo();
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ9 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ9);
            var evalᴛ10 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ10);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<ResponseDefinitions> Ꮡm) {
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

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<ResponseValue> Ꮡm) {
    var v0 = Ꮡm.GetResponse();
    if (v0 != nil) {
        return v0.ToRawInfo();
    }
    var v1 = Ꮡm.GetJsonReference();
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
    if (m.ResponseCode != nil) {
        foreach (var (_, item) in range(m.ResponseCode)) {
            var evalᴛ1 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ1);
            var evalᴛ2 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ2);
        }
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ3 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ3);
            var evalᴛ4 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ4);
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
    if (m.XRef != ""u8) {
        var evalᴛ1 = compiler.NewScalarNodeForString("$ref");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewScalarNodeForString(m.XRef);
        info.Content = append(info.Content, evalᴛ2);
    }
    if (m.Format != ""u8) {
        var evalᴛ3 = compiler.NewScalarNodeForString("format");
        info.Content = append(info.Content, evalᴛ3);
        var evalᴛ4 = compiler.NewScalarNodeForString(m.Format);
        info.Content = append(info.Content, evalᴛ4);
    }
    if (m.Title != ""u8) {
        var evalᴛ5 = compiler.NewScalarNodeForString("title");
        info.Content = append(info.Content, evalᴛ5);
        var evalᴛ6 = compiler.NewScalarNodeForString(m.Title);
        info.Content = append(info.Content, evalᴛ6);
    }
    if (m.Description != ""u8) {
        var evalᴛ7 = compiler.NewScalarNodeForString("description");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForString(m.Description);
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.Default != nil) {
        var evalᴛ9 = compiler.NewScalarNodeForString("default");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = m.Default.ToRawInfo();
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.MultipleOf != 0.0D) {
        var evalᴛ11 = compiler.NewScalarNodeForString("multipleOf");
        info.Content = append(info.Content, evalᴛ11);
        var evalᴛ12 = compiler.NewScalarNodeForFloat(m.MultipleOf);
        info.Content = append(info.Content, evalᴛ12);
    }
    if (m.Maximum != 0.0D) {
        var evalᴛ13 = compiler.NewScalarNodeForString("maximum");
        info.Content = append(info.Content, evalᴛ13);
        var evalᴛ14 = compiler.NewScalarNodeForFloat(m.Maximum);
        info.Content = append(info.Content, evalᴛ14);
    }
    if (m.ExclusiveMaximum) {
        var evalᴛ15 = compiler.NewScalarNodeForString("exclusiveMaximum");
        info.Content = append(info.Content, evalᴛ15);
        var evalᴛ16 = compiler.NewScalarNodeForBool(m.ExclusiveMaximum);
        info.Content = append(info.Content, evalᴛ16);
    }
    if (m.Minimum != 0.0D) {
        var evalᴛ17 = compiler.NewScalarNodeForString("minimum");
        info.Content = append(info.Content, evalᴛ17);
        var evalᴛ18 = compiler.NewScalarNodeForFloat(m.Minimum);
        info.Content = append(info.Content, evalᴛ18);
    }
    if (m.ExclusiveMinimum) {
        var evalᴛ19 = compiler.NewScalarNodeForString("exclusiveMinimum");
        info.Content = append(info.Content, evalᴛ19);
        var evalᴛ20 = compiler.NewScalarNodeForBool(m.ExclusiveMinimum);
        info.Content = append(info.Content, evalᴛ20);
    }
    if (m.MaxLength != 0) {
        var evalᴛ21 = compiler.NewScalarNodeForString("maxLength");
        info.Content = append(info.Content, evalᴛ21);
        var evalᴛ22 = compiler.NewScalarNodeForInt(m.MaxLength);
        info.Content = append(info.Content, evalᴛ22);
    }
    if (m.MinLength != 0) {
        var evalᴛ23 = compiler.NewScalarNodeForString("minLength");
        info.Content = append(info.Content, evalᴛ23);
        var evalᴛ24 = compiler.NewScalarNodeForInt(m.MinLength);
        info.Content = append(info.Content, evalᴛ24);
    }
    if (m.Pattern != ""u8) {
        var evalᴛ25 = compiler.NewScalarNodeForString("pattern");
        info.Content = append(info.Content, evalᴛ25);
        var evalᴛ26 = compiler.NewScalarNodeForString(m.Pattern);
        info.Content = append(info.Content, evalᴛ26);
    }
    if (m.MaxItems != 0) {
        var evalᴛ27 = compiler.NewScalarNodeForString("maxItems");
        info.Content = append(info.Content, evalᴛ27);
        var evalᴛ28 = compiler.NewScalarNodeForInt(m.MaxItems);
        info.Content = append(info.Content, evalᴛ28);
    }
    if (m.MinItems != 0) {
        var evalᴛ29 = compiler.NewScalarNodeForString("minItems");
        info.Content = append(info.Content, evalᴛ29);
        var evalᴛ30 = compiler.NewScalarNodeForInt(m.MinItems);
        info.Content = append(info.Content, evalᴛ30);
    }
    if (m.UniqueItems) {
        var evalᴛ31 = compiler.NewScalarNodeForString("uniqueItems");
        info.Content = append(info.Content, evalᴛ31);
        var evalᴛ32 = compiler.NewScalarNodeForBool(m.UniqueItems);
        info.Content = append(info.Content, evalᴛ32);
    }
    if (m.MaxProperties != 0) {
        var evalᴛ33 = compiler.NewScalarNodeForString("maxProperties");
        info.Content = append(info.Content, evalᴛ33);
        var evalᴛ34 = compiler.NewScalarNodeForInt(m.MaxProperties);
        info.Content = append(info.Content, evalᴛ34);
    }
    if (m.MinProperties != 0) {
        var evalᴛ35 = compiler.NewScalarNodeForString("minProperties");
        info.Content = append(info.Content, evalᴛ35);
        var evalᴛ36 = compiler.NewScalarNodeForInt(m.MinProperties);
        info.Content = append(info.Content, evalᴛ36);
    }
    if (len(m.Required) != 0) {
        var evalᴛ37 = compiler.NewScalarNodeForString("required");
        info.Content = append(info.Content, evalᴛ37);
        var evalᴛ38 = compiler.NewSequenceNodeForStringArray(m.Required);
        info.Content = append(info.Content, evalᴛ38);
    }
    if (len(m.Enum) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Enum)) {
            var evalᴛ39 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ39);
        }
        var evalᴛ40 = compiler.NewScalarNodeForString("enum");
        info.Content = append(info.Content, evalᴛ40);
        info.Content = append(info.Content, items);
    }
    if (m.AdditionalProperties != nil) {
        var evalᴛ41 = compiler.NewScalarNodeForString("additionalProperties");
        info.Content = append(info.Content, evalᴛ41);
        var evalᴛ42 = m.AdditionalProperties.ToRawInfo();
        info.Content = append(info.Content, evalᴛ42);
    }
    if (m.Type != nil) {
        if (len((~m.Type).Value) == 1) {
            var evalᴛ43 = compiler.NewScalarNodeForString("type");
            info.Content = append(info.Content, evalᴛ43);
            var evalᴛ44 = compiler.NewScalarNodeForString((~m.Type).Value[0]);
            info.Content = append(info.Content, evalᴛ44);
        } else {
            var evalᴛ45 = compiler.NewScalarNodeForString("type");
            info.Content = append(info.Content, evalᴛ45);
            var evalᴛ46 = compiler.NewSequenceNodeForStringArray((~m.Type).Value);
            info.Content = append(info.Content, evalᴛ46);
        }
    }
    if (m.Items != nil) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.Items.Schema)) {
            var evalᴛ47 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ47);
        }
        if (len(items.Content) == 1) {
            items = items.Content[0];
        }
        var evalᴛ48 = compiler.NewScalarNodeForString("items");
        info.Content = append(info.Content, evalᴛ48);
        info.Content = append(info.Content, items);
    }
    if (len(m.AllOf) != 0) {
        var items = compiler.NewSequenceNode();
        foreach (var (_, item) in range(m.AllOf)) {
            var evalᴛ49 = item.ToRawInfo();
            items.Content = append(items.Content, evalᴛ49);
        }
        var evalᴛ50 = compiler.NewScalarNodeForString("allOf");
        info.Content = append(info.Content, evalᴛ50);
        info.Content = append(info.Content, items);
    }
    if (m.Properties != nil) {
        var evalᴛ51 = compiler.NewScalarNodeForString("properties");
        info.Content = append(info.Content, evalᴛ51);
        var evalᴛ52 = m.Properties.ToRawInfo();
        info.Content = append(info.Content, evalᴛ52);
    }
    if (m.Discriminator != ""u8) {
        var evalᴛ53 = compiler.NewScalarNodeForString("discriminator");
        info.Content = append(info.Content, evalᴛ53);
        var evalᴛ54 = compiler.NewScalarNodeForString(m.Discriminator);
        info.Content = append(info.Content, evalᴛ54);
    }
    if (m.ReadOnly) {
        var evalᴛ55 = compiler.NewScalarNodeForString("readOnly");
        info.Content = append(info.Content, evalᴛ55);
        var evalᴛ56 = compiler.NewScalarNodeForBool(m.ReadOnly);
        info.Content = append(info.Content, evalᴛ56);
    }
    if (m.Xml != nil) {
        var evalᴛ57 = compiler.NewScalarNodeForString("xml");
        info.Content = append(info.Content, evalᴛ57);
        var evalᴛ58 = m.Xml.ToRawInfo();
        info.Content = append(info.Content, evalᴛ58);
    }
    if (m.ExternalDocs != nil) {
        var evalᴛ59 = compiler.NewScalarNodeForString("externalDocs");
        info.Content = append(info.Content, evalᴛ59);
        var evalᴛ60 = m.ExternalDocs.ToRawInfo();
        info.Content = append(info.Content, evalᴛ60);
    }
    if (m.Example != nil) {
        var evalᴛ61 = compiler.NewScalarNodeForString("example");
        info.Content = append(info.Content, evalᴛ61);
        var evalᴛ62 = m.Example.ToRawInfo();
        info.Content = append(info.Content, evalᴛ62);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ63 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ63);
            var evalᴛ64 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ64);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<SchemaItem> Ꮡm) {
    var v0 = Ꮡm.GetSchema();
    if (v0 != nil) {
        return v0.ToRawInfo();
    }
    var v1 = Ꮡm.GetFileSchema();
    if (v1 != nil) {
        return v1.ToRawInfo();
    }
    return compiler.NewNullNode();
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<SecurityDefinitions> Ꮡm) {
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

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<SecurityDefinitionsItem> Ꮡm) {
    var v0 = Ꮡm.GetBasicAuthenticationSecurity();
    if (v0 != nil) {
        return v0.ToRawInfo();
    }
    var v1 = Ꮡm.GetApiKeySecurity();
    if (v1 != nil) {
        return v1.ToRawInfo();
    }
    var v2 = Ꮡm.GetOauth2ImplicitSecurity();
    if (v2 != nil) {
        return v2.ToRawInfo();
    }
    var v3 = Ꮡm.GetOauth2PasswordSecurity();
    if (v3 != nil) {
        return v3.ToRawInfo();
    }
    var v4 = Ꮡm.GetOauth2ApplicationSecurity();
    if (v4 != nil) {
        return v4.ToRawInfo();
    }
    var v5 = Ꮡm.GetOauth2AccessCodeSecurity();
    if (v5 != nil) {
        return v5.ToRawInfo();
    }
    return compiler.NewNullNode();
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

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ref StringArray m) {
    return compiler.NewSequenceNodeForStringArray(m.Value);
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
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ7 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ7);
            var evalᴛ8 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ8);
        }
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<TypeItem> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var info = compiler.NewMappingNode();
    if (Ꮡm == nil) {
        return info;
    }
    if (len(m.Value) != 0) {
        var evalᴛ1 = compiler.NewScalarNodeForString("value");
        info.Content = append(info.Content, evalᴛ1);
        var evalᴛ2 = compiler.NewSequenceNodeForStringArray(m.Value);
        info.Content = append(info.Content, evalᴛ2);
    }
    return info;
}

internal static ж<yaml.Node> ToRawInfo⁔(/*this*/ ж<VendorExtension> Ꮡm) {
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
    if (m.Attribute) {
        var evalᴛ7 = compiler.NewScalarNodeForString("attribute");
        info.Content = append(info.Content, evalᴛ7);
        var evalᴛ8 = compiler.NewScalarNodeForBool(m.Attribute);
        info.Content = append(info.Content, evalᴛ8);
    }
    if (m.Wrapped) {
        var evalᴛ9 = compiler.NewScalarNodeForString("wrapped");
        info.Content = append(info.Content, evalᴛ9);
        var evalᴛ10 = compiler.NewScalarNodeForBool(m.Wrapped);
        info.Content = append(info.Content, evalᴛ10);
    }
    if (m.VendorExtension != nil) {
        foreach (var (_, item) in range(m.VendorExtension)) {
            var evalᴛ11 = compiler.NewScalarNodeForString(item.Name);
            info.Content = append(info.Content, evalᴛ11);
            var evalᴛ12 = (~item).Value.ToRawInfo();
            info.Content = append(info.Content, evalᴛ12);
        }
    }
    return info;
}

internal static ж<regexp.Regexp> pattern0 = regexp.MustCompile("^x-");
internal static ж<regexp.Regexp> pattern1 = regexp.MustCompile("^/");
internal static ж<regexp.Regexp> pattern2 = regexp.MustCompile("^([0-9]{3})$|^(default)$");

} // end openapi_v2_package
